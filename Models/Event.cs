using System.ComponentModel.DataAnnotations;

namespace LAB05_EventManagerApi.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime Date { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        public List<Attendee> Attendees { get; set; } = new();
    }
}