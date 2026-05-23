namespace StellarEventTrackerAPI.Models
{
    public class CelestialEvent
    {
        public int id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public string VisibilityLevel { get; set; } = string.Empty;
        public User User { get; set; }
        public int UserId { get; set; }

    }
}
