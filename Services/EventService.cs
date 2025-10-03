using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private List<Event> _events = new()
        {
            new Event { Id = 1, Title = "Tech Conference 2024", Description = "Annual technology conference", Date = DateTime.Now.AddDays(30), Location = "Convention Center", Capacity = 500 },
            new Event { Id = 2, Title = "Music Festival", Description = "Summer music festival", Date = DateTime.Now.AddDays(45), Location = "Central Park", Capacity = 1000 },
            new Event { Id = 3, Title = "Business Workshop", Description = "Entrepreneurship workshop", Date = DateTime.Now.AddDays(15), Location = "Business Hub", Capacity = 100 }
        };

        public List<Event> GetEvents() => _events;
        
        public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);
        
        public void AddEvent(Event eventItem)
        {
            eventItem.Id = _events.Count + 1;
            _events.Add(eventItem);
        }
    }
}