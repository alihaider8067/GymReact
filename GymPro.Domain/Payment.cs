using GymPro.Domain.Enum;
namespace GymPro.Domain;

public class Payment
{
    public Guid Id { get; set; }
    public Guid MembershipId { get; set; }
    public Membership? Membership { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;   
    public string TransactionId { get; set; } = default!;              
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}