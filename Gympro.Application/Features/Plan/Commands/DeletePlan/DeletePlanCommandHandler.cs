

using Gympro.Application.Contract.Persistence;
using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Plan.Commands.DeletePlan;

public class DeletePlanCommandHandler : IRequestHandler<DeletePlanCommand, BaseCommandResponse>
{
    private readonly IPlanRepository _Planrepository;
    public DeletePlanCommandHandler(IPlanRepository planRepository)
    {

        _Planrepository = planRepository;
    }
    public async Task<BaseCommandResponse> Handle(DeletePlanCommand request, CancellationToken cancellationToken)
    {
        var Plan = await _Planrepository.GetPlanById(request.Id);
        if(Plan == null)
            return new BaseCommandResponse { Success = false, Message = "Plan not found." };
        await _Planrepository.DeletePlan(Plan);
        return new BaseCommandResponse { Success = true, Message = "Successful Delete Plan." };

    }
}
