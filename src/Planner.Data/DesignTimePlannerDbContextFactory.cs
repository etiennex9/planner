using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Planner.Data;

/// <summary>Used by <c>dotnet ef</c> only. Adding a migration doesn't connect, so the default is a placeholder.</summary>
public sealed class DesignTimePlannerDbContextFactory : IDesignTimeDbContextFactory<PlannerDbContext>
{
    public PlannerDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("PLANNER_DESIGN_CONNECTION")
            ?? "Host=localhost;Database=planner;Username=postgres;Password=postgres";
        var options = new DbContextOptionsBuilder<PlannerDbContext>();
        options.UsePlanner(connectionString);
        return new PlannerDbContext(options.Options);
    }
}
