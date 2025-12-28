using GymManagementDL.Data.Contexts;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementDL.Repositories.Classes;

public class GenericRepository<TEntity>:IGenericRepository<TEntity> where TEntity:BaseEntity,new()
{
    private readonly GymDbContext _dbContext;

    public GenericRepository(GymDbContext dbContext)
    {
       _dbContext = dbContext;
    }

    public IEnumerable<TEntity> GetAll() => _dbContext.Set<TEntity>().AsNoTracking().ToList();


    public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null)
    {
        if (condition is null) 
            return _dbContext.Set<TEntity>().AsNoTracking().ToList();
        else
            return _dbContext.Set<TEntity>().AsNoTracking().Where(condition).ToList();
    }

    public TEntity? GetById(int Id)=>_dbContext.Set<TEntity>().Find(Id);
    

    public void Add(TEntity entity)
    {
        _dbContext.Add(entity);
       
    }

    public void Update(TEntity entity)
    {
        _dbContext.Update(entity);
       
    }

    public void Delete(TEntity entity)
    {
        _dbContext.Remove(entity);
       
    }
}