

using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Plan.Commands.Updatelan;

public class UpdatePlanCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
    public UpdatePlanDto? Updatedto { get; set; }
}
