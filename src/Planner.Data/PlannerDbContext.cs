using Planner.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Planner.Data;

/// <summary>
/// Planner's database. For now it holds only the usage counts (docs/usage.md); each feature adds its tables here, with a
/// migration (docs/development.md).
/// </summary>
public sealed class PlannerDbContext(DbContextOptions<PlannerDbContext> options) : DbContext(options)
{
    public DbSet<AndroidUsage> AndroidUsage => Set<AndroidUsage>();
    public DbSet<WebUsage> WebUsage => Set<WebUsage>();
    public DbSet<UsageSalt> UsageSalts => Set<UsageSalt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // The usage counts (docs/usage.md), apart from the rest: their own role writes them.
        modelBuilder.Entity<AndroidUsage>(e =>
        {
            e.ToTable("usage_android");
            e.HasKey(x => new { x.Day, x.Install, x.VersionCode });
        });

        modelBuilder.Entity<WebUsage>(e =>
        {
            e.ToTable("usage_web");
            e.HasKey(x => new { x.Day, x.Visitor });
        });

        modelBuilder.Entity<UsageSalt>(e =>
        {
            e.ToTable("usage_salts");
            e.HasKey(x => x.Day);
        });
    }
}
