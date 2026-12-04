using Gympro.Application.Contract.Persistence;
using GymPro.Domain;
using Microsoft.EntityFrameworkCore;


namespace Gympro.Persistence.Repositories;

public class WebHookRepository : IWebHookRepository
{
    private readonly GymProDbContext _db;

    public WebHookRepository(GymProDbContext db)
    {
        _db = db;
    }
    public async Task MarkProcessedAsync(Guid id)
    {
        var evt = await _db.WebhookEvents.FindAsync(id);
        if (evt == null) return;
        evt.IsProcessed = true;
        await _db.SaveChangesAsync();
    }

    public async Task<bool> TryAddAsync(WebhookEvent evt)
    {
        try
        {
            await _db.WebhookEvents.AddAsync(evt);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            _db.Entry(evt).State = EntityState.Detached;

            var exists = await _db.WebhookEvents
                .AsNoTracking()
                .AnyAsync(w => w.EventId == evt.EventId);

            if (exists) return false;   
            throw;                     
        }
    }

    public async Task<WebhookEvent?> GetByEventIdAsync(string eventId)
    {
        return await _db.WebhookEvents
        .AsNoTracking()
        .FirstOrDefaultAsync(w => w.EventId == eventId);
    }
}
