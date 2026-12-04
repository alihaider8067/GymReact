

using GymPro.Domain.Enum;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentByTransactionId;

public class GetPaymentByTransactionDto
{
    public Guid Id { get; set; }
    public Guid MembershipId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus? Status { get; set; } = default!;      
    public string TransactionId { get; set; } = default!; 
    public DateTime CreatedAt { get; set; }
    public Guid UserId { get; set; }
}
