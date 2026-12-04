using Gympro.Application.Contract.Persistence;
using MediatR;

namespace Gympro.Application.Features.Plan.Queries.GetPlanByList;

public class GetPlanByLIstCommandHandler : IRequestHandler<GetPlanByListCommand, List<GetPlanByListDto>>
{
    private readonly IPlanRepository _planRepository;

    public GetPlanByLIstCommandHandler(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }
    public async Task<List<GetPlanByListDto>> Handle(GetPlanByListCommand request, CancellationToken cancellationToken)
    {
        var response = await _planRepository.GetListsAsync();
        var dto = response.Select(s => new GetPlanByListDto
        {
            Id = s.Id,
            Name = s.Name,
            Price = s.Price,
            DurationDays = s.DurationDays
        }).ToList();
        return dto;

    }
}
