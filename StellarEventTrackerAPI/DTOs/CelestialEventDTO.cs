namespace StellarEventTrackerAPI.DTOs
{
    public class CelestialEventDTO
    {
        public string Title { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}
