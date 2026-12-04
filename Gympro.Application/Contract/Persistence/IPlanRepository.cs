

using GymPro.Domain;

namespace Gympro.Application.Contract.Persistence;
public interface IPlanRepository
{
    Task<bool> AddPlan(Plan plan, CancellationToken cancellationToken);
    Task<List<Plan>> GetListsAsync();

    Task<Plan?> GetPlanById(Guid Id);

    Task<bool> DeletePlan(Plan plan);

    Task<bool> UpdatePlan(Plan plan);
    Task SaveChangesAsync();
}
