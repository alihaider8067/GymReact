

using Gympro.Application.Contract.Persistence;
using Gympro.Application.Features.Membership.Queries.GetMembershipById;
using MediatR;

namespace Gympro.Application.Features.Membership.Queries.GetMembershipByList;

public class GetMembershipByListCommandHandler : IRequestHandler<GetMembershipByListCommand, List<GetMembershipByListDto>>
{
    private readonly IMembershipsRepository _membershipsRepository;

    public GetMembershipByListCommandHandler(IMembershipsRepository membershipsRepository)
    {
        _membershipsRepository = membershipsRepository;
    }
    public async Task<List<GetMembershipByListDto>> Handle(GetMembershipByListCommand request, CancellationToken cancellationToken)
    {
        var response = await _membershipsRepository.GetMembershipList();
        var dto = response.Select(s => new GetMembershipByListDto
        {
            Id = s.Id,
            UserId = s.UserId,
            PlanId = s.PlanId,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            Status = s.Status,
        }).ToList();
        return dto;
    }
}

