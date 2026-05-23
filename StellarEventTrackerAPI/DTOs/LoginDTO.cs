using System.ComponentModel.DataAnnotations;

namespace StellarEventTrackerAPI.DTOs
{
    public class LoginDTO
    {
        [Required]
        public string Username { get; set; }=string.Empty;
        [Required]
        public string password { get; set; }= string.Empty;
    }
}
