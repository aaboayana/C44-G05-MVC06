using GymManagementDL.Data.Contexts;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;

namespace GymManagementDL.Repositories.Classes;

public class UnitOfWork:IUnitOfWork
{
    private readonly GymDbContext _dbContext;

    public UnitOfWork(GymDbContext _dbContext ,ISessionRepository sessionRepository)
    {
        this._dbContext = _dbContext;
        sessionRepository = sessionRepository;
    }
    private readonly Dictionary<Type, object> _repositories=new Dictionary<Type, object>();
    public ISessionRepository SessionRepository { get; }

    public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
    {
        var EntityType = typeof(TEntity);
        if (_repositories.TryGetValue(EntityType, out var repo))
            return (IGenericRepository<TEntity>)repo;

        var newRepo = new GenericRepository<TEntity>(_dbContext);
        _repositories[EntityType] = newRepo;
        return newRepo;
    }

    public int SaveChange()
    {
        return _dbContext.SaveChanges();
    }

  
}