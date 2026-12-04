using GymPro.Domain.Enum;
namespace GymPro.Domain;
public class Membership
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public Plan? Plan { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public List<Payment> Payments { get; set; } = [];


}
