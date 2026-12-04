

using Gympro.Application.Contract.Persistence;
using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Plan.Commands.CreatePlan;

public class CreatePlanCommandHandler : IRequestHandler<CreatePlanCommand, BaseCommandResponse>
{
    private readonly IPlanRepository _planrepository;

    public CreatePlanCommandHandler(IPlanRepository planRepository)
    {
        _planrepository = planRepository;
    }
    public async Task<BaseCommandResponse> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.createDto;

        if (dto is null)
        {
            response.Success = false;
            response.Message = "Cannot Find Any Plan";
            return response;
        }

        var insert = new GymPro.Domain.Plan
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Price = dto.Price,
            DurationDays = dto.DurationDays
        };

      await _planrepository.AddPlan(insert,cancellationToken);
        await _planrepository.SaveChangesAsync();

        response.Success = true;
        response.Id = insert.Id;
        response.Message = "Plan create Successful.";
        return response;

    }
}
