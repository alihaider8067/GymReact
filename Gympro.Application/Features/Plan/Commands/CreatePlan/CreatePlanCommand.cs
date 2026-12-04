
using MediatR;
using GymPro.Application.Responses;
using System.Net;

namespace Gympro.Application.Features.Plan.Commands.CreatePlan;

public class CreatePlanCommand : IRequest< BaseCommandResponse>
{
    public CreatePlanDto? createDto { get; set; }
}
