

using Gympro.Application.Features.Payment.Queries.GetPaymentByList;
using GymPro.Application.Responses;
using MediatR;

namespace Gympro.Application.Features.Membership.Commands.CreateMembership;

public class CreateMembershipCommand : IRequest<BaseCommandResponse>
{
    public Guid UserId { get; set; }
    public CreateMembershipDto? Memberdto { get; set; } 
}
