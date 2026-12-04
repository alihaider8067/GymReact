

using GymPro.Domain.Enum;

namespace Gympro.Application.Features.Membership.Commands.CreateMembership;

public class CreateMembershipDto
{
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
}
