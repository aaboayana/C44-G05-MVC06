using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class PlanService:IPlanService
{
    private readonly IUnitOfWork _unitOfWork;


    public PlanService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public IEnumerable<PlanViewModel> GetAllPlan()
    {
       var Plans= _unitOfWork.GetRepository<Plan>().GetAll();
       if (Plans is null || !Plans.Any()) return [];

       var allplan = Plans.Select(x => new PlanViewModel()
       {
           Id = x.Id,
           Name = x.Name,
           Description = x.Description,
           DurationDays = x.DurationDays,
           IsActive = x.IsActive,
           Price = x.Price
       });
       return allplan;
    }

    public PlanViewModel? GetPlanDetails(int PlanId)
    {
        var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
        if (plan is null) return null;

        return new PlanViewModel()
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            IsActive = plan.IsActive,
            Price = plan.Price
        };
    }

    public PlanToUpdateViewModel GetPlanToUpdate(int PlanId)
    {
        var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
        if (plan is null||plan.IsActive==false ||HasActiveMemberShip(PlanId)) return null;

        return new PlanToUpdateViewModel()
        {
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };
    }

    public bool UpdatePlan(int PlanId, PlanToUpdateViewModel planToUpdate)
    { 
        try
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan is null || HasActiveMemberShip(PlanId)) return false;


            (plan.Description, plan.Price, plan.DurationDays, plan.UpdatedAt) =
                (planToUpdate.Description, planToUpdate.Price, planToUpdate.DurationDays, DateTime.Now);

                _unitOfWork.GetRepository<Plan>().Update(plan);
                return _unitOfWork.SaveChange()>0;
        }
        catch (Exception e)
        {
            return false;
        }
    }
        //soft delete
    public bool ToggleStatus(int PlanId)
    {
        var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
        if (plan is null || HasActiveMemberShip(PlanId)) return false;

        plan.IsActive = plan.IsActive == true ? false : true;
        plan.UpdatedAt = DateTime.Now;
        try
        {
            _unitOfWork.GetRepository<Plan>().Update(plan);
            return _unitOfWork.SaveChange() > 0;
        }
        catch (Exception e)
        {
            return false;
        }
        
    }


    #region Helper Methood

    private bool HasActiveMemberShip(int planId)
    {
        var ActiveMemberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.PlanId == planId && x.Status=="Active").Any();
        return ActiveMemberShip;
    }

    #endregion
}