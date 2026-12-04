using MediatR;

namespace Gympro.Application.Features.Plan.Queries.GetPlanByList;
public class GetPlanByListCommand : IRequest<List<GetPlanByListDto>>
{
}
