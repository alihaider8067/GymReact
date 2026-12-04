

using GymPro.Domain.Enum;

namespace Gympro.Application.Features.Membership.Queries.GetMembershipById;

public class GetMembershipByIdDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
}
