namespace EventEase.Models;

public static class EventRepository
{
    public static List<Event> GetEvents()
    {
        var events = new List<Event>();

        for (int i = 1; i <= 1000; i++)
        {
            events.Add(new Event
            {
                Id = i,
                Name = $"Event {i}",
                Date = DateTime.Today.AddDays(i),
                Location = "Brazil"
            });
        }

        return events;
    }
}