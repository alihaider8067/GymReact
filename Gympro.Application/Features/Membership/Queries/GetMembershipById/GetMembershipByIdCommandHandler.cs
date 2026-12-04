

using Gympro.Application.Contract.Persistence;
using MediatR;

namespace Gympro.Application.Features.Membership.Queries.GetMembershipById;

public class GetMembershipByIdCommandHandler : IRequestHandler<GetMembershipByIdCommand, GetMembershipByIdDto>
{
    private readonly IMembershipsRepository _membershipsRepository;

    public GetMembershipByIdCommandHandler(IMembershipsRepository membershipsRepository)
    {
        _membershipsRepository = membershipsRepository;
    }
    public async Task<GetMembershipByIdDto> Handle(GetMembershipByIdCommand request, CancellationToken cancellationToken)
    {
        var response = await _membershipsRepository.GetMembershipsById(request.Id);
        var dto = new GetMembershipByIdDto
        {
            Id = response.Id,
            UserId = response.UserId,
            PlanId = response.PlanId,
            StartDate = response.StartDate,
            EndDate = response.EndDate,
            Status = response.Status,
        };
        return dto;
    }
}
