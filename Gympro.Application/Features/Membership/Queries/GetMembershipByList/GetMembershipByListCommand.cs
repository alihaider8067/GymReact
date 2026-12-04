using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Features.Membership.Queries.GetMembershipByList;

public class GetMembershipByListCommand : IRequest<List<GetMembershipByListDto>>
{
    public Guid Id { get; set; }
}
