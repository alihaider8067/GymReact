using GymPro.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Features.Membership.Queries.GetMembershipByList;

public class GetMembershipByListDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
}
