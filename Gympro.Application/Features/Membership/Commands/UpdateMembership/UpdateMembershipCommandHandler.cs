using Gympro.Application.Contract.Persistence;
using Gympro.Application.Features.Membership.Commands.UpdateMembership;
using GymPro.Application.Responses;
using MediatR;

namespace Gympro.Application.Features.Memberships.Commands.UpdateMembership;

public class UpdateMembershipCommandHandler : IRequestHandler<UpdateMembershipCommand, BaseCommandResponse>
{
    private readonly IMembershipsRepository _membershipsRepository;
    private readonly IPlanRepository _planRepository;

    public UpdateMembershipCommandHandler(
        IMembershipsRepository membershipsRepository,
        IPlanRepository planRepository)
    {
        _membershipsRepository = membershipsRepository;
        _planRepository = planRepository;
    }

    public async Task<BaseCommandResponse> Handle(
        UpdateMembershipCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.Updatedto;

        if (dto == null)
        {
            response.Success = false;
            response.Message = "Invalid request data.";
            return response;
        }

        var membership = await _membershipsRepository.GetMembershipsById(request.Id);
        if (membership == null)
        {
            response.Success = false;
            response.Message = $"Membership with ID {request.Id} not found.";
            return response;
        }

        var plan = await _planRepository.GetPlanById(dto.PlanId);
        if (plan == null)
        {
            response.Success = false;
            response.Message = "Plan not found.";
            return response;
        }

        membership.PlanId = plan.Id;
        membership.StartDate = dto.StartDate;
        membership.EndDate = dto.StartDate.AddDays(plan.DurationDays);
        membership.Status = dto.Status;

        var result = await _membershipsRepository.UpdateMembership(membership);
        response.Success = result;
        response.Message = result ? "Membership updated successfully." : "Failed to update membership.";
        return response;
    }
}