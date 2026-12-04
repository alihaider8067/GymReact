

using GymPro.Domain;
using GymPro.Domain.Enum;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentById;

public class GetPaymentByIdDto
{
    public Guid Id { get; set; }
    public Guid MembershipId { get; set; }
    //public MembershipStatus? Membership { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string TransactionId { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid UserId { get; set; }
}
