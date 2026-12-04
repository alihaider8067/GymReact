

using Gympro.Application.Contract.Persistence;

using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Plan.Commands.Updatelan;

public class UpdatePlanCommandHandler : IRequestHandler<UpdatePlanCommand, BaseCommandResponse>
{
    private readonly IPlanRepository _planRepository;
    public UpdatePlanCommandHandler(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }
    public async Task<BaseCommandResponse> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.Updatedto;
        if (dto == null)
        {
            response.Success = false;
            response.Message = "Invalid request data.";
            return response;
        }
        var PlanUpdate = await _planRepository.GetPlanById(request.Id);
        if (PlanUpdate == null)
        {
            response.Success = false;
            response.Message = $"Plan  with ID {request.Id} not found.";
            return response;
        }
        else
        {

            PlanUpdate.Name = dto.Name;
            PlanUpdate.Price = dto.Price;
            PlanUpdate.DurationDays = dto.DurationDays;
   
           
            var result = await _planRepository.UpdatePlan(PlanUpdate);
            response.Success = result;
            response.Message = result ? "Plan updated successfully." : "Failed to update a Plan.";
            return response;
        }
    }
}
