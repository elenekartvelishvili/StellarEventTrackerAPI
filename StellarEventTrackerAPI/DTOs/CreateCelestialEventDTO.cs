using System.ComponentModel.DataAnnotations;

namespace StellarEventTrackerAPI.DTOs
{
    public class CreateCelestialEventDTO
    {
        [Required]
        public string Title { get; set; }=string.Empty;
        public string Description { get; set; }=string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public string Type { get; set; }= string.Empty;
       
        [Required]
        public string VisibilityLevel { get; set; }= string.Empty;
    }
}
