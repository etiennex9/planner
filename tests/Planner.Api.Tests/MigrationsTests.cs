using Planner.Data;
using Microsoft.EntityFrameworkCore;

namespace Planner.Api.Tests;

/// <summary>The database's model and its migrations, read without a database.</summary>
public sealed class MigrationsTests
{
    [Fact]
    public void The_migrations_match_the_model()
    {
        using var db = Context();

        Assert.False(db.Database.HasPendingModelChanges(), "The model changed: add a migration (docs/development.md).");
    }

    [Fact]
    public void For_now_the_database_holds_only_the_usage_counts()
    {
        using var db = Context();

        var tables = db.Model.GetEntityTypes().Select(e => e.GetTableName()).Order().ToList();

        Assert.Equal(["usage_android", "usage_salts", "usage_web"], tables);
    }

    private static PlannerDbContext Context()
    {
        var options = new DbContextOptionsBuilder<PlannerDbContext>();
        options.UsePlanner("Host=localhost;Database=unused");
        return new PlannerDbContext(options.Options);
    }
}
