using MediatR;


namespace Gympro.Application.Features.Plan.Queries.GetPlanById;
public class GetPlanByIdCommand : IRequest<GetPlanByIdDto>
{
    public Guid Id { get; set; }

    //public GetPlanByIdDto? getPlanByIdDto { get; set; }
}
