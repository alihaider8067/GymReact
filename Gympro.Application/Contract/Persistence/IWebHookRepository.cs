
using GymPro.Domain;

namespace Gympro.Application.Contract.Persistence;

public interface IWebHookRepository
{
    Task<bool> TryAddAsync(WebhookEvent evt);  
    Task MarkProcessedAsync(Guid id);
    Task<WebhookEvent?> GetByEventIdAsync(string eventId);
}
