
using GymPro.Application.Responses;
using MediatR;

namespace Gympro.Application.Features.Membership.Commands.DeleteMembership;

public class DeleteMembershipCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
