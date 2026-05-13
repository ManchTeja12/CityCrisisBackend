using Microsoft.AspNetCore.SignalR;
using SmartCityBackend.Models;
using System.Threading.Tasks;

using SmartCityBackend.Dtos;
using SmartCityBackend.Services;

namespace SmartCityBackend.Hubs
{
    public class CityDashboardHub : Hub<ICityClient>
    {
        // Clients will automatically receive updates via IHubContext in the BackgroundService
    }
}
