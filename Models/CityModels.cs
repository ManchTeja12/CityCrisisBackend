using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using CsvHelper.Configuration.Attributes;

namespace SmartCityBackend.Models
{
    [Owned]
    public class WaterLevel
    {
        public double Poondi { get; set; }
        public double Cholavaram { get; set; }
        public double Redhills { get; set; }
        public double Chembarambakkam { get; set; }
    }

    [Owned]
    public class PowerGrid
    {
        public double Zone1 { get; set; }
        public double Zone2 { get; set; }
        public double Zone3 { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
    }

    [Owned]
    public class TrafficStatus
    {
        public string LocationId { get; set; } = string.Empty;
        public int TrafficVolume { get; set; }
        public double AvgSpeed { get; set; }
        public bool AccidentReported { get; set; }
        public string SignalStatus { get; set; } = string.Empty;
    }

    [Owned]
    public class Weather
    {
        public string Condition { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double Humidity { get; set; }
    }

    public class CityState
    {
        [Key]
        public int Id { get; set; }
        public WaterLevel WaterLevel { get; set; } = new();
        public PowerGrid PowerGrid { get; set; } = new();
        public TrafficStatus TrafficStatus { get; set; } = new();
        public Weather Weather { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }



    // --- CSV Helper Model ---
    public class CsvCityData
    {
        [Name("POONDI")]
        public double? Poondi { get; set; }
        [Name("CHOLAVARAM")]
        public double? Cholavaram { get; set; }
        [Name("REDHILLS")]
        public double? Redhills { get; set; }
        [Name("CHEMBARAMBAKKAM")]
        public double? Chembarambakkam { get; set; }
        
        [Name("PowerConsumption_Zone1")]
        public double? Zone1 { get; set; }
        [Name("PowerConsumption_Zone2")]
        public double? Zone2 { get; set; }
        [Name("PowerConsumption_Zone3")]
        public double? Zone3 { get; set; }
        
        [Name("location_id")]
        public string? LocationId { get; set; }
        [Name("traffic_volume")]
        public int? TrafficVolume { get; set; }
        [Name("avg_vehicle_speed")]
        public double? AvgSpeed { get; set; }
        [Name("accident_reported")]
        public string? AccidentReported { get; set; }
        [Name("signal_status")]
        public string? SignalStatus { get; set; }
        
        [Name("weather_condition")]
        public string? Condition { get; set; }
        [Name("temperature", "Temperature")]
        public double? Temperature { get; set; }
        [Name("humidity", "Humidity")]
        public double? Humidity { get; set; }
    }
}
