

using MediatR;

namespace Gympro.Application.Features.Membership.Queries.GetMembershipById;

public class GetMembershipByIdCommand : IRequest<GetMembershipByIdDto>
{
    public Guid Id { get; set; }
}
