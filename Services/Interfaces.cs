using System.Threading.Tasks;
using SmartCityBackend.Dtos;

namespace SmartCityBackend.Services
{
    public interface ICityClient
    {
        Task ReceiveCityUpdate(CityUpdateDTO update);
        Task ReceiveCrisisAlert(string message);
    }
}
