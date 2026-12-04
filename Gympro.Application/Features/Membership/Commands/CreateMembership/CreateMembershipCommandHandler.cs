using Gympro.Application.Contract.Persistence;
using Gympro.Application.Features.Membership.Commands.CreateMembership;
using GymPro.Application.Responses;
using GymPro.Domain;
using GymPro.Domain.Enum;
using MediatR;

namespace Gympro.Application.Features.Memberships.Commands.CreateMembership;

public class CreateMembershipCommandHandler : IRequestHandler<CreateMembershipCommand, BaseCommandResponse>
{
    private readonly IMembershipsRepository _membershipsRepository;
    private readonly IPlanRepository _planRepository;

    public CreateMembershipCommandHandler(
        IMembershipsRepository membershipsRepository,
        IPlanRepository planRepository)
    {
        _membershipsRepository = membershipsRepository;
        _planRepository = planRepository;
    }

    public async Task<BaseCommandResponse> Handle(
        CreateMembershipCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.Memberdto;

        if (dto == null || dto.PlanId == Guid.Empty)
        {
            response.Success = false;
            response.Message = "Invalid request data.";
            return response;
        }

        var plan = await _planRepository.GetPlanById(dto.PlanId);
        if (plan == null)
        {
            response.Success = false;
            response.Message = "Plan not found.";
            return response;
        }

        var hasActive = await _membershipsRepository.HasActiveMembership(request.UserId);
        if (hasActive)
        {
            response.Success = false;
            response.Message = "You already have an active membership.";
            return response;
        }

        
        var membership = new GymPro.Domain.Membership
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            PlanId = plan.Id,
            Status = MembershipStatus.Pending
        };

        var saved = await _membershipsRepository.AddMemberships(membership);

        response.Success = saved;
        response.Message = saved ? "Membership created." : "Failed to create membership.";
        response.Id = membership.Id;   
        return response;
    }
}