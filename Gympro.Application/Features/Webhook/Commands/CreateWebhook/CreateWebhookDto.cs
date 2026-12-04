namespace Gympro.Application.Features.Webhook.Commands.CreateWebhook;

public class CreateWebhookDto
{
    public string EventId { get; set; } = default!;
    public string EventType { get; set; } = default!;
    public string Payload { get; set; } = default!;
    public string? TransactionId { get;  set; }
    public decimal Amount { get; set; }
    public Guid MembershipId { get; set; }
}
