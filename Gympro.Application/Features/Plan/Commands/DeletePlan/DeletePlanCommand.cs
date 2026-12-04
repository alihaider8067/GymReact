
using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Plan.Commands.DeletePlan;

public class DeletePlanCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
