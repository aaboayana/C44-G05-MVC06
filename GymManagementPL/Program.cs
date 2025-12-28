using AutoMapper;
using GymManagementBLL;
using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementDL.Data.Contexts;
using GymManagementDL.Data.DataSeed;
using GymManagementDL.Repositories.Classes;
using GymManagementDL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem;

public class Program{

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<ISessionRepository, SessionRepository>();
        builder.Services.AddAutoMapper(z=>z.AddProfile(new MappingProfiles()));
        builder.Services.AddScoped<IAnalyticsService,AnalyticsService>();
        var app = builder.Build();

        #region Migrate DtaBase - DataSeeding

        using var Scope = app.Services.CreateScope();

        var dbContext = Scope.ServiceProvider.GetRequiredService<GymDbContext>();
        var PendingMigration = dbContext.Database.GetPendingMigrations();
        if (PendingMigration?.Any() ?? false)
        {
            dbContext.Database.Migrate();
        }
        GymDbContextSeeding.SeedData(dbContext);

        #endregion

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }
        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();


        app.Run();
    }
    
}