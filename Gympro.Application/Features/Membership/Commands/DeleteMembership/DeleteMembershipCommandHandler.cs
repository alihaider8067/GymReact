

using Gympro.Application.Contract.Persistence;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Membership.Commands.DeleteMembership;

public class DeleteMembershipCommandHandler : IRequestHander<DeleteMembershipCommand, BaseCommandResponse>
{
    private readonly IMembershipsRepository _membershipsRepository;

    public DeleteMembershipCommandHandler(IMembershipsRepository membershipsRepository)
    {
        _membershipsRepository = membershipsRepository;
    }

    public async Task<BaseCommandResponse> Handle(DeleteMembershipCommand request, CancellationToken cancellationToken)
    {
        var response = await _membershipsRepository.GetMembershipsById(request.Id);
        if (response == null)
            return new BaseCommandResponse { Success = false, Message = "Member not found." };
       await _membershipsRepository.DeleteMembership(response);
        return new BaseCommandResponse { Success = true, Message = "Member Successfully Delete." };
    }

}
