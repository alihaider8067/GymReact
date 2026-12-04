

using GymPro.Domain.Enum;

namespace Gympro.Application.Features.Membership.Commands.UpdateMembership;

public class UpdateMembershipDto
{

    public Guid PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
}
