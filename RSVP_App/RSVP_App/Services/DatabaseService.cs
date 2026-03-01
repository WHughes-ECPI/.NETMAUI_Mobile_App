using SQLite;
using System.Linq;
using RSVP_App.Models;

namespace RSVP_App.Services;

public partial class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    public async Task InitAsync()
    {
        if (_db != null)
            return;
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "rsvp_app.db3");
        _db = new SQLiteAsyncConnection(databasePath);

        await _db.CreateTableAsync<EventItem>();
        await _db.CreateTableAsync<RsvpItem>();

    }


    public async Task<List<EventItem>> GetAllEventsAsync()
    {
        await InitAsync();
        return await _db.Table<EventItem>().OrderBy(e => e.StartUtc).ToListAsync();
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

    public async Task<List<EventItem>> GetPendingEventsForUserAsync(int userId)
    {
        await InitAsync();

        //Pull all RSVP rows for this user + any status except accepted (pending or declined)
        var respondedRows = await _db.Table<RsvpItem>()
            .Where(r => r.UserId == userId)
            .ToListAsync();

        //Convert rows to list of EventIds
        var respondedEventIds = respondedRows.Select(r => r.EventId).Distinct().ToList();

        // Pending = events that are not in the responded list
        return await _db.Table<EventItem>()
             .Where(e => !respondedEventIds.Contains(e.EventId))
             .OrderBy(e => e.StartUtc)
             .ToListAsync();
    }

    public async Task<UserAccount?> GetUserByEmailAsync(string email)
    {
        await InitAsync();
        return await _db!.Table<UserAccount>().Where(u => u.Email == email).FirstOrDefaultAsync();
    }

    public async Task<EventItem?> GetEventByIdAsync(int eventId)
    {
        await InitAsync();
        return await _db!.Table<EventItem>().Where(e => e.EventId == eventId).FirstOrDefaultAsync();
    }

    public async Task<UserAccount?> GetUserByIdAsync(int userId)
    {
        await InitAsync();
        return await _db!.Table<UserAccount>().Where(u => u.UserId == userId).FirstOrDefaultAsync();
    }

    public async Task<int> AddEventAsync(EventItem ev)
    {
        await InitAsync();
        return await _db!.InsertAsync(ev);
    }

    public async Task UpdateRsvpAsync(RsvpItem rsvp)
    {
        await InitAsync();

        //If logged in user already RSVP'd for this event, update existing record
        if (rsvp.UserId.HasValue)
        {
            var existing = await _db!.Table<RsvpItem>()
                .Where(r => r.UserId == rsvp.UserId && r.EventId == rsvp.EventId)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                existing.Status = rsvp.Status;
                existing.PartySize = rsvp.PartySize;
                existing.Notes = rsvp.Notes;
                existing.CreatedUtc = DateTime.UtcNow.ToString("o");

                await _db.UpdateAsync(existing);
                return;
            }
        }

        //Guest RSVP or first RSVP for a logged in user
        rsvp.CreatedUtc = DateTime.UtcNow.ToString("o");
        await _db!.InsertAsync(rsvp);
    }

    public async Task<int> AddUserAsync(UserAccount user)
    {
        await InitAsync();
        return await _db!.InsertAsync(user);
    }

    public async Task<List<EventItem>> GetEventHostedByUserAsync(int userId)
    {
        await InitAsync();
        return await _db!.Table<EventItem>()
            .Where(e => e.HostUserId == userId)
            .OrderBy(e => e.StartUtc)
            .ToListAsync();
    }

    public async Task<bool> IsHostAsync(int userId, int eventId)
    {
        await InitAsync();
        var ev = await _db!.Table<EventItem>()
            .Where(e => e.EventId == eventId && e.HostUserId == userId)
            .FirstOrDefaultAsync();

        return ev != null && ev.HostUserId == userId;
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
