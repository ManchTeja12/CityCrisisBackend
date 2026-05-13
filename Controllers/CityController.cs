using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCityBackend.Data;
using SmartCityBackend.Models;
using SmartCityBackend.Dtos;

namespace SmartCityBackend.Controllers
{
    [ApiController]
    [Route("api/city")]
    public class CityController : ControllerBase
    {
        private readonly SmartCityDbContext _context;

        public CityController(SmartCityDbContext context)
        {
            _context = context;
        }

        private async Task<CityState?> GetCurrentStateAsync()
        {
            return await _context.CityStates.FirstOrDefaultAsync();
        }

        [HttpGet("water")]
        public async Task<IActionResult> GetWaterLevel()
        {
            var state = await GetCurrentStateAsync();
            if (state == null) return NotFound("City state not initialized.");

            // Apply Data Refinement Logic
            var dto = new WaterResponseDTO
            {
                Poondi = state.WaterLevel.Poondi <= 0 ? "Status Offline" : state.WaterLevel.Poondi,
                Cholavaram = state.WaterLevel.Cholavaram <= 0 ? "Status Offline" : state.WaterLevel.Cholavaram,
                Redhills = state.WaterLevel.Redhills <= 0 ? "Status Offline" : state.WaterLevel.Redhills,
                Chembarambakkam = state.WaterLevel.Chembarambakkam <= 0 ? "Status Offline" : state.WaterLevel.Chembarambakkam
            };

            return Ok(dto);
        }

        [HttpGet("power")]
        public async Task<IActionResult> GetPowerGrid()
        {
            var state = await GetCurrentStateAsync();
            if (state == null) return NotFound("City state not initialized.");

            // Apply Data Refinement Logic
            var dto = new PowerResponseDTO
            {
                Zone1 = state.PowerGrid.Zone1 <= 0 ? "WARNING: Power Offline" : state.PowerGrid.Zone1,
                Zone2 = state.PowerGrid.Zone2 <= 0 ? "WARNING: Power Offline" : state.PowerGrid.Zone2,
                Zone3 = state.PowerGrid.Zone3 <= 0 ? "WARNING: Power Offline" : state.PowerGrid.Zone3,
                Temperature = state.PowerGrid.Temperature,
                Humidity = state.PowerGrid.Humidity
            };

            return Ok(dto);
        }

        [HttpGet("traffic")]
        public async Task<IActionResult> GetTrafficStatus()
        {
            var state = await GetCurrentStateAsync();
            if (state == null) return NotFound("City state not initialized.");

            // Apply Data Refinement Logic
            var dto = new TrafficResponseDTO
            {
                LocationId = string.IsNullOrEmpty(state.TrafficStatus.LocationId) || state.TrafficStatus.LocationId == "0" ? "Unknown/Offline" : state.TrafficStatus.LocationId,
                TrafficVolume = state.TrafficStatus.TrafficVolume <= 0 ? "Sensor Offline" : state.TrafficStatus.TrafficVolume,
                AvgSpeed = state.TrafficStatus.AvgSpeed <= 0 ? "Sensor Offline" : state.TrafficStatus.AvgSpeed,
                AccidentReported = state.TrafficStatus.AccidentReported,
                SignalStatus = string.IsNullOrEmpty(state.TrafficStatus.SignalStatus) || state.TrafficStatus.SignalStatus == "0" ? "Offline" : state.TrafficStatus.SignalStatus
            };

            return Ok(dto);
        }
    }
}
