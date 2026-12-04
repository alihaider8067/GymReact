
using GymPro.Application.Responses;
using MediatR;

namespace Gympro.Application.Features.Membership.Commands.UpdateMembership;

public  class UpdateMembershipCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }

    public UpdateMembershipDto? Updatedto { get; set; }
}

