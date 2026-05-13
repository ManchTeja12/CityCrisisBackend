using System.Collections.Generic;
using SmartCityBackend.Models;

namespace SmartCityBackend.Dtos
{
    public class CityUpdateDTO
    {
        public CityState Data { get; set; } = new();
        public List<string> ActiveCrises { get; set; } = new();
    }
}
