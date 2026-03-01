using RSVP_App.Models;
using System;
using SQLite;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RSVP_App.Data;

public class EventData
{
    private readonly SQLiteAsyncConnection _database;

    public EventData(SQLiteAsyncConnection database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    //Increment Accepted count per event
    public async Task<int> IncrementAcceptCountAsync(int eventId, int status, int partySize)
    {
        if(partySize < 1)
            throw new ArgumentException("Party size must be at least 1", nameof(partySize));

        var statusLocal = status;

        var ev = await GetEventByIdAsync(eventId);
        if (ev == null)
        {
            throw new Exception("Event not found");
        }

        if (status == 1 || status == 2)
        {
            return ev.AcceptCount; // No change to count 
        }

        if(status != 0)
        {
            throw new ArgumentException("Invalid RSVP status value", nameof(status));
        }

        if (ev.MaxGuests > 0 && ev.AcceptCount + partySize > ev.MaxGuests)
        {
            throw new Exception("Cannot accept RSVP: Party size exceeds maximum guest limit for the event.");
        }

        ev.AcceptCount += partySize; 

        await _database.UpdateAsync(ev);

        return ev.AcceptCount;
    }

    public Task<EventItem> GetEventByIdAsync(int eventId)
    {
        return _database.Table<EventItem>()
                        .Where(ev => ev.EventId == eventId)
                        .FirstOrDefaultAsync();
    }
}
