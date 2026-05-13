using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCityBackend.Data;
using SmartCityBackend.Models;
using SmartCityBackend.Dtos;

namespace SmartCityBackend.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly SmartCityDbContext _context;

        public DashboardController(SmartCityDbContext context)
        {
            _context = context;
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetStatus()
        {
            var currentState = await _context.CityStates.FirstOrDefaultAsync();

            if (currentState == null)
            {
                // Return an empty state or 404 if not initialized yet
                return Ok(new CityUpdateDTO()); 
            }

            // Re-evaluate crisis for the initial load (or you could persist the ActiveCrises in DB)
            var activeCrises = new List<string>();

            if (currentState.WaterLevel.Poondi < 10.0 || 
                currentState.WaterLevel.Cholavaram < 10.0 || 
                currentState.WaterLevel.Redhills < 10.0 || 
                currentState.WaterLevel.Chembarambakkam < 10.0)
            {
                activeCrises.Add("Water Crisis: Reservoir level critically low (< 10.0)");
            }

            if (currentState.TrafficStatus.AccidentReported || currentState.TrafficStatus.TrafficVolume > 800)
            {
                activeCrises.Add("Traffic Crisis: Accident reported or heavy traffic volume (> 800)");
            }

            if ((currentState.PowerGrid.Zone1 + currentState.PowerGrid.Zone2 + currentState.PowerGrid.Zone3) > 75000)
            {
                activeCrises.Add("Power Crisis: High load detected (> 75000). Load shedding alert.");
            }

            var updateDto = new CityUpdateDTO
            {
                Data = currentState,
                ActiveCrises = activeCrises
            };

            return Ok(updateDto);
        }
    }
}
