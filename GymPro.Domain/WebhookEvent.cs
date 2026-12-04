using System;
using System.Collections.Generic;
using System.Text;

namespace GymPro.Domain;

public class WebhookEvent
{
    public Guid Id { get; set; }

    public string EventId { get; set; } = default!;

    public string Payload { get; set; } = default!;

    public bool IsProcessed { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;


}
