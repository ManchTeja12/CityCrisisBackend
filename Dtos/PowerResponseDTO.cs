namespace SmartCityBackend.Dtos
{
    public class PowerResponseDTO
    {
        public object Zone1 { get; set; } = 0;
        public object Zone2 { get; set; } = 0;
        public object Zone3 { get; set; } = 0;
        public double Temperature { get; set; }
        public double Humidity { get; set; }
    }
}
