namespace SmartCityBackend.Dtos
{
    public class TrafficResponseDTO
    {
        public object LocationId { get; set; } = "Unknown";
        public object TrafficVolume { get; set; } = 0;
        public object AvgSpeed { get; set; } = 0;
        public bool AccidentReported { get; set; }
        public object SignalStatus { get; set; } = "Normal";
    }
}
