using Gympro.Application.Contract.Persistence;
using Microsoft.EntityFrameworkCore;
using GymPro.Domain;
using GymPro.Domain.Enum;
namespace Gympro.Persistence.Repositories;

public class MembershipsRepository : IMembershipsRepository
{
    private readonly GymProDbContext _db;

    public MembershipsRepository(GymProDbContext db)
    {
        _db = db;
    }

    public async Task<bool> AddMemberships(Membership member)
    {
        await _db.Membership.AddAsync(member);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<Membership?> GetMembershipsById(Guid id)
    {
        return await _db.Membership
            .Include(m => m.Plan)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<bool> DeleteMembership(Membership member)
    {
        _db.Membership.Remove(member);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<List<Membership>> GetMembershipList()
    {
        return await _db.Membership
            .AsNoTracking()
            .Include(m => m.Plan)
            .ToListAsync();
    }

    public async Task<bool> UpdateMembership(Membership member)
    {
        var existing = await _db.Membership.FindAsync(member.Id);
        if (existing == null) return false;

        _db.Entry(existing).CurrentValues.SetValues(member);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> HasActiveMembership(Guid userId)
    {
        return await _db.Membership.AnyAsync(m =>
            m.UserId == userId &&
            m.Status == MembershipStatus.Active &&
            m.EndDate > DateTime.UtcNow);
    }

 
}