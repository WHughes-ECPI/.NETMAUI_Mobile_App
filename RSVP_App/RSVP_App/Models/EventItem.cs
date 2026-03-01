using SQLite;

namespace RSVP_App.Models;

public class EventItem
{
    [PrimaryKey, AutoIncrement]
    public int EventId { get; set; }

    public int HostUserId { get; set; } //AuthAPI userId

    public string HostName { get; set; } = string.Empty; // from AppSession.Name at time of event creation, stored for display purposes even if user later changes their name

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTime StartUtc { get; set; }

    public DateTime EndUtc { get; set; }

    public string CreatedUtc { get; set; } = DateTime.UtcNow.ToString("o");
    public DateTime RsvpDeadlineDate { get; set; }
    public DateTime RsvpDeadlineTime { get; set; }
    public int MaxGuests { get; set; }
    public int AcceptCount { get; set; }
}
