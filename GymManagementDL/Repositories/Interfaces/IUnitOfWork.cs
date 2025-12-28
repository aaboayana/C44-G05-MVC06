using GymManagementDL.Entities;

namespace GymManagementDL.Repositories.Interfaces;

public interface IUnitOfWork
{
    public ISessionRepository SessionRepository { get; }
    IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();
    int SaveChange();
}