using SQLite;
using System.Linq;
using RSVP_App.Models;

namespace RSVP_App.Services;

public partial class DatabaseService
{
    private SQLiteAsyncConnection? _db;
    public SQLiteAsyncConnection Db
    {
        get
        {
            if (_db == null)
            {
                throw new InvalidOperationException("Database connection has not been initialized. Call InitAsync() first.");
            }
            return _db;
        }
    }
    public async Task InitAsync()
    {
       var databasePath = Path.Combine(FileSystem.AppDataDirectory, "rsvp_v2.db3");
        _db = new SQLiteAsyncConnection(databasePath);

        await _db.CreateTableAsync<EventItem>();
        await _db.CreateTableAsync<RsvpItem>();
    }

    public async Task<int> AddEventAsync(EventItem ev)
    {
        await InitAsync();
        return await _db!.InsertAsync(ev);
    }

    public async Task<List<EventItem>> GetAllEventsAsync()
    {
        await InitAsync();
        return await _db.Table<EventItem>().OrderBy(e => e.StartUtc).ToListAsync();
    }

    //Recalculate AcceptCount for an event by counting all RSVPs with Status = 1 (Accepted) and summing their PartySize, then update the Event record with the new count. This can be called after any RSVP change to ensure the count stays accurate.
    public async Task RecalculateAcceptCountForEventAsync(int eventId)
    {
        await InitAsync();

        var accepted = await _db!.Table<RsvpItem>()
            .Where(r => r.EventId == eventId && r.Status == 1)
            .ToListAsync();

        int newCount = accepted.Sum(r => Math.Max(1, r.PartySize));

        var ev = await _db.Table<EventItem>()
            .Where(e => e.EventId == eventId)
            .FirstOrDefaultAsync();

        if (ev == null)
        {
            return;
        }

        ev.AcceptCount = newCount;
        await _db.UpdateAsync(ev);
        
    }

    public async Task<List<RsvpItem>> GetRsvpsForEventAsync(int eventId)
    {
        await InitAsync();
        return await _db!.Table<RsvpItem>()
            .Where(r => r.EventId == eventId && r.Status == 1)
            .OrderBy(r => r.AttendeeName)
            .ToListAsync();
    }

    //Capacity check method 
    private async Task<(EventItem ev, int acceptedTotal)> GetEventAndAcceptedTotalAsync(int eventId)
    {
        await InitAsync();

        var ev = await _db!.Table<EventItem>()
            .Where(e => e.EventId == eventId)
            .FirstOrDefaultAsync();
        
        if (ev == null)
        {
            throw new Exception("Event not found");
        }

        // Accepted = 1
        var accepted = await _db.Table<RsvpItem>()
            .Where(r => r.EventId == eventId && r.Status == 1)
            .ToListAsync();

        int acceptedTotal = accepted.Sum(r => Math.Max(1, r.PartySize));

        return (ev, acceptedTotal);
    }

    public async Task<List<EventItem>> GetAttendingEventByUserAsync(int userId)
    {
        await InitAsync();

        var acceptedRows = await _db.Table<RsvpItem>()
            .Where(r => r.UserId == userId && r.Status == 1) //1 = Accepted
            .ToListAsync();

        var acceptedEventIds = acceptedRows.Select(r => r.EventId).ToList();

        if (acceptedEventIds.Count == 0)
            return new List<EventItem>();

        return await _db.Table<EventItem>()
            .Where(e => acceptedEventIds.Contains(e.EventId))
            .OrderBy(e => e.StartUtc)
            .ToListAsync();
    }

    public async Task<List<EventItem>> GetHostingEventByUserAsync(int userId)
    {
        await InitAsync();
        return await _db!.Table<EventItem>()
            .Where(e => e.HostUserId == userId)
            .OrderBy(e => e.StartUtc)
            .ToListAsync();
    }

    public async Task<EventItem?> GetEventByIdAsync(int eventId)
    {
        await InitAsync();
        return await _db!.Table<EventItem>().Where(e => e.EventId == eventId).FirstOrDefaultAsync();
    }

    public async Task UpdateRsvpAsync(RsvpItem rsvp)
    {
        await InitAsync();

        RsvpItem? existing = null;

        //If logged in user already RSVP'd for this event, update existing record
        if (rsvp.UserId > 0)
        {
            existing = await _db!.Table<RsvpItem>()
           .Where(r => r.UserId == rsvp.UserId && r.EventId == rsvp.EventId)
           .FirstOrDefaultAsync();
        }
        else
        {
            existing = await _db.Table<RsvpItem>()
                .Where(r => r.EventId == rsvp.EventId && r.UserId == 0 && r.AttendeeName == rsvp.AttendeeName)
                .FirstOrDefaultAsync();
        }

        //--------------Capactiy check: If changing to Accepted, ensure it doesn't exceed max guests--------------//
        var (ev, acceptedTotal) = await GetEventAndAcceptedTotalAsync(rsvp.EventId);

        //Current RSVP contributes to acceptedTotal if it's already accepted, so subtract it out before capacity check
        int existingAcceptedParty = 0;
        if (existing != null && existing.Status == 1) //1 = Accepted
        {
            existingAcceptedParty = Math.Max(1, existing.PartySize);
        }

        int newAcceptedParty = (rsvp.Status == 1) ? Math.Max(1, rsvp.PartySize) : 0; // If new status is Accepted, count the party size, otherwise 0

        if (ev.MaxGuests > 0)
        {
            int projected = acceptedTotal - existingAcceptedParty + newAcceptedParty;

            if(projected > ev.MaxGuests)
            {
                int remaining = ev.MaxGuests - (acceptedTotal - existingAcceptedParty);
                if(remaining < 0) remaining = 0;

                throw new InvalidOperationException("Guest limit exceeded. Only {remaining} spot(s) remaining.");
            }
        }
        //-----------------End capacity check-----------------//

        //Save insert/update
        if(existing == null)
        {
            rsvp.CreatedUtc = DateTime.UtcNow.ToString("o");
            await _db!.InsertAsync(rsvp);
        }
        else 
        {
            //Update existing record with new values
            existing.Status = rsvp.Status;
            existing.PartySize = rsvp.PartySize;
            existing.Notes = rsvp.Notes;
            existing.AttendeeName = rsvp.AttendeeName;

            await _db.UpdateAsync(existing);
        }

        //Recalculate accepted count for the event after RSVP change
        await RecalculateAcceptCountForEventAsync(rsvp.EventId);
    }

    public async Task<int> DeleteEventAsync(int eventId)
    {
        await InitAsync();

        var rsvps = await _db!.Table<RsvpItem>().Where(r => r.EventId == eventId).ToListAsync();

        foreach (var rsvp in rsvps)
        {
            await _db.DeleteAsync(rsvp);
        }

        return await _db!.DeleteAsync<EventItem>(eventId);
    }

}
