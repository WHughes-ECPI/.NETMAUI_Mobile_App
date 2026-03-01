using SQLite;

namespace RSVP_App.Models;

public class RsvpItem
{
    [PrimaryKey, AutoIncrement]
    public int RsvpId { get; set; }

    public int EventId { get; set; }

    //Logged in user will have a number
    public int? UserId { get; set; } // Nullable to allow for guests
    public string? GuestName { get; set; } // For guests, store their name here
    public string? GuestEmail { get; set; } // For guests, store their email here
    public string? GuestPhone { get; set; } // For guests, store their phone here
    public int Status { get; set; } // 0 = Pending, 1 = Accepted, 2 = Declined
    public int PartySize { get; set; } = 1;
    public string AttendeeName { get; set; } = string.Empty; // For Attending list display
    public string? Notes { get; set; }
    public string CreatedUtc { get; set; } = DateTime.UtcNow.ToString("o");

}
