using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.SignalR;
using SmartCityBackend.Data;
using SmartCityBackend.Hubs;
using SmartCityBackend.Models;
using SmartCityBackend.Dtos;
using System.Globalization;

namespace SmartCityBackend.Services
{
    public class CitySimulatorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<CityDashboardHub, ICityClient> _hubContext;
        private readonly ILogger<CitySimulatorService> _logger;

        public CitySimulatorService(
            IServiceProvider serviceProvider,
            IHubContext<CityDashboardHub, ICityClient> hubContext,
            ILogger<CitySimulatorService> logger)
        {
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var csvFilePath = Path.Combine(Directory.GetCurrentDirectory(), "final_values.csv");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (!File.Exists(csvFilePath))
                {
                    _logger.LogWarning($"CSV file not found at {csvFilePath}. Waiting for file...");
                    await Task.Delay(5000, stoppingToken);
                    continue;
                }

                try
                {
                    using var reader = new StreamReader(csvFilePath);
                    var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                    {
                        HasHeaderRecord = true,
                        MissingFieldFound = null,
                        HeaderValidated = null,
                        BadDataFound = null
                    };

                    using var csv = new CsvReader(reader, config);
                    var records = csv.GetRecordsAsync<CsvCityData>(stoppingToken);

                    await foreach (var record in records)
                    {
                        if (stoppingToken.IsCancellationRequested) break;

                        await ProcessRowAndUpdateStateAsync(record, stoppingToken);

                        // Wait for 2 seconds before reading the next row
                        await Task.Delay(2000, stoppingToken);
                    }
                    
                    _logger.LogInformation("Reached end of CSV file. Restarting simulation loop...");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing simulation CSV.");
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }

        private async Task ProcessRowAndUpdateStateAsync(CsvCityData row, CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<SmartCityDbContext>();

            // Map flat CSV to structured models
            var state = new CityState
            {
                Timestamp = DateTime.UtcNow,
                WaterLevel = new WaterLevel
                {
                    Poondi = row.Poondi ?? 0,
                    Cholavaram = row.Cholavaram ?? 0,
                    Redhills = row.Redhills ?? 0,
                    Chembarambakkam = row.Chembarambakkam ?? 0
                },
                PowerGrid = new PowerGrid
                {
                    Zone1 = row.Zone1 ?? 0,
                    Zone2 = row.Zone2 ?? 0,
                    Zone3 = row.Zone3 ?? 0,
                    Temperature = row.Temperature ?? 0,
                    Humidity = row.Humidity ?? 0
                },
                TrafficStatus = new TrafficStatus
                {
                    LocationId = row.LocationId ?? "Unknown",
                    TrafficVolume = row.TrafficVolume ?? 0,
                    AvgSpeed = row.AvgSpeed ?? 0,
                    AccidentReported = (row.AccidentReported == "1" || row.AccidentReported?.ToLower() == "true"),
                    SignalStatus = row.SignalStatus ?? "Normal"
                },
                Weather = new Weather
                {
                    Condition = row.Condition ?? "Clear",
                    Temperature = row.Temperature ?? 0,
                    Humidity = row.Humidity ?? 0
                }
            };

            // Update Database
            var existingState = dbContext.CityStates.FirstOrDefault();
            if (existingState != null)
            {
                dbContext.CityStates.Remove(existingState);
            }
            
            dbContext.CityStates.Add(state);
            await dbContext.SaveChangesAsync(stoppingToken);

            // --- IMMEDIATE HIGHEST PRIORITY ALERTS ---
            
            // Power Alert Logic
            var powerAlertFired = false;
            var zones = new[] { state.PowerGrid.Zone1, state.PowerGrid.Zone2, state.PowerGrid.Zone3 };
            for (int i = 0; i < zones.Length; i++)
            {
                if (zones[i] <= 0)
                {
                    var otherZones = zones.Where((val, index) => index != i).ToList();
                    var avgOthers = otherZones.Any() ? otherZones.Average() : 0;
                    
                    if (avgOthers > 0)
                    {
                        await _hubContext.Clients.All.ReceiveCrisisAlert($"CRITICAL: Power Grid Failure in Zone {i + 1}");
                        powerAlertFired = true;
                    }
                }
            }

            // Accident Alert Logic
            if (state.TrafficStatus.AccidentReported)
            {
                await _hubContext.Clients.All.ReceiveCrisisAlert($"EMERGENCY: Accident detected at Location {state.TrafficStatus.LocationId}");
            }

            // Evaluate standard Crisis Logic
            var activeCrises = new List<string>();

            if (state.WaterLevel.Poondi < 10.0 || 
                state.WaterLevel.Cholavaram < 10.0 || 
                state.WaterLevel.Redhills < 10.0 || 
                state.WaterLevel.Chembarambakkam < 10.0)
            {
                activeCrises.Add("Water Crisis: Reservoir level critically low (< 10.0)");
            }

            if (state.TrafficStatus.AccidentReported || state.TrafficStatus.TrafficVolume > 800)
            {
                activeCrises.Add("Traffic Crisis: Accident reported or heavy traffic volume (> 800)");
            }

            if ((state.PowerGrid.Zone1 + state.PowerGrid.Zone2 + state.PowerGrid.Zone3) > 75000)
            {
                activeCrises.Add("Power Crisis: High load detected (> 75000). Load shedding alert.");
            }

            // Broadcast standard update via SignalR
            var updateDto = new CityUpdateDTO
            {
                Data = state,
                ActiveCrises = activeCrises
            };

            await _hubContext.Clients.All.ReceiveCityUpdate(updateDto);
        }
    }
}
