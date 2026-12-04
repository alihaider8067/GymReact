

using GymPro.Domain;
using GymPro.Domain.Enum;

namespace Gympro.Application.Features.Payment.Commands.CreatePayment;

public class CreatePaymentDto
{
    public Guid MembershipId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionId { get; set; } = default!; 
}
