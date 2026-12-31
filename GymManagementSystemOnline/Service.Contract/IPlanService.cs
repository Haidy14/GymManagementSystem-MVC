using GymManagementSystemOnline.ViewModels.PlanViewModels;

namespace GymManagementSystemOnline.Service.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct=default);
        Task<UpdatePlanViewModel?> GetPlansToUpdateAsync(int id,CancellationToken ct=default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct = default);
        Task<bool>ToggleActivationAsync(int id,CancellationToken ct=default);

    }
}
