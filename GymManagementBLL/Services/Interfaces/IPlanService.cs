using GymManagementBLL.ViewModels.PlanViewModels;

namespace GymManagementBLL.Services.Interfaces;

public interface IPlanService
{
    IEnumerable<PlanViewModel> GetAllPlan();
    PlanViewModel? GetPlanDetails(int PlanId);
    
    PlanToUpdateViewModel GetPlanToUpdate(int PlanId);

    bool UpdatePlan(int PlanId, PlanToUpdateViewModel planToUpdate);
    bool ToggleStatus(int PlanId);
}