using Microsoft.EntityFrameworkCore;
using NoLemon.Api.Modules.Auth;
using NoLemon.Api.Modules.Vehicles;
using NoLemon.Api.Modules.Workshops;

namespace NoLemon.Api.Shared.Persistence;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<RepairJob> RepairJobs => Set<RepairJob>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

}
