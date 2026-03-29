using LAB05_EventManagerApi.Data;
using LAB05_EventManagerApi.DTOs;
using LAB05_EventManagerApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB05_EventManagerApi.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventDto>>> GetEvents()
        {
            var events = await _context.Events
                .Include(e => e.Attendees)
                .Select(e => new EventDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    Date = e.Date,
                    Location = e.Location,
                    Attendees = e.Attendees.Select(a => new AttendeeDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Email = a.Email
                    }).ToList()
                })
                .ToListAsync();

            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventDto>> GetEvent(int id)
        {
            var e = await _context.Events
                .Include(x => x.Attendees)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (e == null)
            {
                return NotFound();
            }

            var eventDto = new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Date = e.Date,
                Location = e.Location,
                Attendees = e.Attendees.Select(a => new AttendeeDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email
                }).ToList()
            };

            return Ok(eventDto);
        }

        [HttpPost]
        public async Task<ActionResult<EventDto>> CreateEvent(CreateEventDto dto)
        {
            var e = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                Location = dto.Location
            };

            _context.Events.Add(e);
            await _context.SaveChangesAsync();

            var eventDto = new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Date = e.Date,
                Location = e.Location,
                Attendees = new List<AttendeeDto>()
            };

            return CreatedAtAction(nameof(GetEvent), new { id = e.Id }, eventDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, UpdateEventDto dto)
        {
            var e = await _context.Events.FindAsync(id);

            if (e == null)
            {
                return NotFound();
            }

            e.Title = dto.Title;
            e.Description = dto.Description;
            e.Date = dto.Date;
            e.Location = dto.Location;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var e = await _context.Events.FindAsync(id);

            if (e == null)
            {
                return NotFound();
            }

            _context.Events.Remove(e);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{eventId}/attendees")]
        public async Task<ActionResult<AttendeeDto>> RegisterAttendee(int eventId, RegisterAttendeeDto dto)
        {
            var e = await _context.Events.FindAsync(eventId);

            if (e == null)
            {
                return NotFound();
            }

            var attendee = new Attendee
            {
                Name = dto.Name,
                Email = dto.Email,
                EventId = eventId
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            var attendeeDto = new AttendeeDto
            {
                Id = attendee.Id,
                Name = attendee.Name,
                Email = attendee.Email
            };

            return CreatedAtAction(nameof(GetEvent), new { id = eventId }, attendeeDto);
        }

        [HttpDelete("{eventId}/attendees/{attendeeId}")]
        public async Task<IActionResult> UnregisterAttendee(int eventId, int attendeeId)
        {
            var e = await _context.Events.FindAsync(eventId);

            if (e == null)
            {
                return NotFound();
            }

            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == attendeeId && a.EventId == eventId);

            if (attendee == null)
            {
                return NotFound();
            }

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}