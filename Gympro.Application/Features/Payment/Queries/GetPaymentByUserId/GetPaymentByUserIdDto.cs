

using GymPro.Domain.Enum;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentByUserId;

public class GetPaymentByUserIdDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus? Status { get; set; } = default!;  
    public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
}
