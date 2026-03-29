using LAB05_EventManagerApi.Models;

namespace LAB05_EventManagerApi.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Events.Any())
            {
                return;
            }

            var events = new List<Event>
            {
                new Event
                {
                    Title = "Tech Conference",
                    Description = "Annual technology event",
                    Date = new DateTime(2026, 4, 10, 9, 0, 0),
                    Location = "Ottawa",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Alice", Email = "alice@example.com" },
                        new Attendee { Name = "Bob", Email = "bob@example.com" }
                    }
                },
                new Event
                {
                    Title = "Career Fair",
                    Description = "Meet recruiters and employers",
                    Date = new DateTime(2026, 5, 5, 10, 0, 0),
                    Location = "Toronto",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Charlie", Email = "charlie@example.com" },
                        new Attendee { Name = "Diana", Email = "diana@example.com" }
                    }
                },
                new Event
                {
                    Title = "Hackathon",
                    Description = "24-hour coding competition",
                    Date = new DateTime(2026, 6, 15, 8, 0, 0),
                    Location = "Montreal",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Ethan", Email = "ethan@example.com" },
                        new Attendee { Name = "Fatima", Email = "fatima@example.com" }
                    }
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}