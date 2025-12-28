using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.AnalyticsViewModels;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class AnalyticsService:IAnalyticsService
{
    private readonly IUnitOfWork _unitOfWork;

    public AnalyticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public AnalyticsViewModel GetAnalyticsData()
    {
         var sessions = _unitOfWork.GetRepository<Session>().GetAll();
        return new AnalyticsViewModel()
        {
            ActiveMember = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.Status == "Active").Count(),
            TotalMember = _unitOfWork.GetRepository<Member>().GetAll().Count(),
            TotalTrainer = _unitOfWork.GetRepository<Trainer>().GetAll().Count(),
            UpcomingSession = sessions.Count(s => s.StartDate > DateTime.Now),
            OngoingSession = sessions.Count(s => s.StartDate <= DateTime.Now && s.EndDate >= DateTime.Now),
            CompletedSession = sessions.Count(s => s.EndDate < DateTime.Now)
        };
    }
}