

using GymPro.Domain;

namespace Gympro.Application.Contract.Persistence;
public interface IMembershipsRepository
{
    Task<bool> AddMemberships(Membership member);
    Task<List<Membership>> GetMembershipList();
    Task<Membership?> GetMembershipsById(Guid id);
    Task<bool> DeleteMembership(Membership? member);

    Task<bool> UpdateMembership(Membership member);
    Task<bool> HasActiveMembership(Guid userId);

}
