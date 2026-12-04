using Gympro.Application.Contract.Persistence;
using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Plan.Queries.GetPlanById;

public class GetPlanByIdCommandHandler : IRequestHandler<GetPlanByIdCommand, GetPlanByIdDto>
{
    private readonly IPlanRepository _Planrepository;

    public GetPlanByIdCommandHandler(IPlanRepository planRepository)
    {

        _Planrepository = planRepository;
    }
    public async Task<GetPlanByIdDto> Handle(GetPlanByIdCommand request, CancellationToken cancellationToken)
    {
        var response = await _Planrepository.GetPlanById(request.Id);
        if(response is null)
        {
            return null;
        }
        var getPlanByIdDto = new GetPlanByIdDto
        {
            Name = response.Name,
            Price = response.Price,
            DurationDays = response.DurationDays
        };
        return getPlanByIdDto;
    }
}
