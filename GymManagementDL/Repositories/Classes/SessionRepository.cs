using GymManagementDL.Data.Contexts;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementDL.Repositories.Classes;

public class SessionRepository:GenericRepository<Session>,ISessionRepository
{
    private readonly GymDbContext _dbContext;

    public SessionRepository(GymDbContext _dbContext) : base(_dbContext)
    {
        this._dbContext = _dbContext;
    }

    public IEnumerable<Session> GetAllSessionWithTrainerAndCategory()
    {
        return _dbContext.Sessions.Include(x => x.Trainer)
            .Include(x => x.Category).ToList();

    }

    public int GetCountOfBookedSlots(int sessionId)
    {
        return _dbContext.MemberSessions.Count(x => x.SessionId == sessionId);
    }

    public Session? GetSessionWithTrainerAndCategory(int sessionId)
    {
        return _dbContext.Sessions.Include(x => x.Trainer)
            .Include(x => x.Category)
            .FirstOrDefault(x=>x.Id==sessionId);
    }
}