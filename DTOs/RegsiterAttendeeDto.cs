using System.ComponentModel.DataAnnotations;

namespace LAB05_EventManagerApi.DTOs
{
    public class RegisterAttendeeDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}