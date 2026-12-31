using GymManagementSystemOnline.Entities;

namespace GymManagementSystemOnline.Repositories_Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>>GetAllAsync(CancellationToken ct=default);
        Task<Plan?> GetByIdAsync(int id , CancellationToken ct = default);
        
        Task<int>UpdateAsync( CancellationToken ct );
    }
}
