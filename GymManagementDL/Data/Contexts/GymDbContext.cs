using System.Reflection;
using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementDL.Data.Contexts;

public class GymDbContext:DbContext
{

    public GymDbContext(DbContextOptions<GymDbContext>options):base(options)
    {
        
    }
    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     optionsBuilder.UseSqlServer("Server=localhost;Database=GymManagement;User Id=SA;Password=Mohamed.faisal8114;TrustServerCertificate=True;");
    // }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    #region DBSets

    public DbSet<Member> Members { get; set; }
    public DbSet<HealthRecord> HealthRecords { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<MemberShip> MemberShips { get; set; }
    public DbSet<MemberSession> MemberSessions { get; set; }
    
    #endregion
}