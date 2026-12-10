using Planner.Data;

// Planner's background jobs. There are none yet: each feature that needs one adds a hosted service here
// (builder.Services.AddHostedService<...>()). Until then the worker checks its configuration, then waits.
var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Planner");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("ConnectionStrings:Planner is not configured.");
}

// Connects as the planner_writer role.
builder.Services.AddPlannerDbContext(connectionString);
builder.Services.AddSingleton(TimeProvider.System);

builder.Build().Run();
