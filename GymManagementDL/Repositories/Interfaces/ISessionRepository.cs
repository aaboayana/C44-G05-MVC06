using GymManagementDL.Entities;

namespace GymManagementDL.Repositories.Interfaces;

public interface ISessionRepository:IGenericRepository<Session>
{
    IEnumerable<Session> GetAllSessionWithTrainerAndCategory();
    int GetCountOfBookedSlots(int sessionId);
    
    Session? GetSessionWithTrainerAndCategory(int sessionId);
    
}