namespace StellarEventTrackerAPI.DTOs
{
    public class UpdateCelestialEventDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public string VisibilityLevel { get; set; } = string.Empty;

    }
}
