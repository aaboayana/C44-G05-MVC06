using GymManagementDL.Data.Contexts;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;

namespace GymManagementDL.Repositories.Classes;

public class PlanRepository:IPlanRepository
{
    private readonly GymDbContext _dbContext;

    public PlanRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public IEnumerable<Plan> GetAll() => _dbContext.Plans.ToList();
    
    public Plan? GetById(int Id) => _dbContext.Plans.Find(Id);
    
    public int Update(Plan plan)
    {
        _dbContext.Plans.Update(plan);
        return _dbContext.SaveChanges();
    }

   
}