using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Planner.Data;

public static class PlannerDbServiceCollectionExtensions
{
    /// <summary>Registers <see cref="PlannerDbContext"/> on PostgreSQL with snake_case naming.</summary>
    public static IServiceCollection AddPlannerDbContext(
        this IServiceCollection services,
        string connectionString,
        Action<DbContextOptionsBuilder>? configure = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        return services.AddDbContext<PlannerDbContext>(options =>
        {
            options.UsePlanner(connectionString);
            configure?.Invoke(options);
        });
    }

    public static DbContextOptionsBuilder UsePlanner(this DbContextOptionsBuilder options, string connectionString) =>
        options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention();
}
