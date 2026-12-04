using Gympro.Application.Contract.Persistence;
using GymPro.Domain;
using Microsoft.EntityFrameworkCore;
namespace Gympro.Persistence.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly GymProDbContext _db;
    public PlanRepository(GymProDbContext db)
    {
        _db = db;
    }
   

    public async Task<bool> AddPlan(Plan plan, CancellationToken cancellationToken)
    {
        await _db.Plans.AddAsync(plan);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeletePlan(Plan plan)
    {
         _db.Plans.Remove(plan);

        return await _db.SaveChangesAsync()>0;

    }

    public async Task<List<Plan>> GetListsAsync()
    {
        return await _db.Plans.ToListAsync();
    }

    public async Task<Plan?> GetPlanById(Guid Id)
    {
        return await _db.Plans.FindAsync(Id);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<bool> UpdatePlan(Plan plan)
    {
        var exisitng = await _db.Plans.FindAsync(plan.Id);
        if (exisitng == null) return false;
        _db.Entry(exisitng).CurrentValues.SetValues(plan);
        return await _db.SaveChangesAsync() > 0;
    }
}
