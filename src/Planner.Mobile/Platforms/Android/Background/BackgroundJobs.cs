using Android.App;
using Android.App.Job;
using Android.Content;
using AndroidLog = Android.Util.Log;

namespace Planner.Mobile.Background;

/// <summary>
/// Work the app does on its own, the page closed: a feature's job implements this, is registered in MauiProgram
/// (<c>services.AddSingleton&lt;IBackgroundJob, ...&gt;()</c>), and is scheduled with <see cref="BackgroundJobs"/>. None is
/// yet.
/// </summary>
public interface IBackgroundJob
{
    /// <summary>The job's id with Android, at or above <see cref="BackgroundJobs.FirstId"/>, never reused for another job.</summary>
    int Id { get; }

    /// <summary>Does the work. False asks Android to try again after its backoff.</summary>
    Task<bool> RunAsync(Context context, CancellationToken cancellationToken);
}

/// <summary>
/// Schedules the app's background jobs with Android's JobScheduler itself, as the update jobs do (Updates/AppUpdateJob.cs):
/// not WorkManager, which runs a job that's due in the app's own process when that's still there, and from Android 15 a
/// process kept after leaving the screen has no network.
/// </summary>
public sealed class BackgroundJobs
{
    /// <summary>The first id for a feature's job; the update jobs have theirs below it.</summary>
    public const int FirstId = 2_000_000;

    private static readonly TimeSpan Backoff = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Runs the job every <paramref name="every"/> (15 minutes at least), on <paramref name="network"/>, across restarts of
    /// the phone. Kept as it is when already scheduled.
    /// </summary>
    public static void SchedulePeriodic(Context context, int id, TimeSpan every, NetworkType network = NetworkType.Any)
    {
        if (Scheduler(context) is { } scheduler && scheduler.GetPendingJob(id) is null)
        {
            scheduler.Schedule(Job(context, id, network).SetPeriodic((long)every.TotalMilliseconds)!.SetPersisted(true)!.Build()!);
        }
    }

    /// <summary>Runs the job once, as soon as <paramref name="network"/> allows. One waiting, or running, stays.</summary>
    public static void RunSoon(Context context, int id, NetworkType network = NetworkType.Any)
    {
        if (Scheduler(context) is { } scheduler && scheduler.GetPendingJob(id) is null)
        {
            scheduler.Schedule(Job(context, id, network).Build()!);
        }
    }

    public static void Cancel(Context context, int id) => Scheduler(context)?.Cancel(id);

    private static JobScheduler? Scheduler(Context context) => context.GetSystemService(Context.JobSchedulerService) as JobScheduler;

    private static JobInfo.Builder Job(Context context, int id, NetworkType network) =>
        new JobInfo.Builder(id, new ComponentName(context, Java.Lang.Class.FromType(typeof(PlannerJobService))))
            .SetRequiredNetworkType(network)!
            .SetBackoffCriteria((long)Backoff.TotalMilliseconds, BackoffPolicy.Exponential)!;
}

/// <summary>
/// Runs the background job Android asks for by its id (<see cref="IBackgroundJob"/>). Not exported; its Java name is fixed,
/// since Android keeps the jobs by it.
/// </summary>
[Service(Name = "io.github.etiennex9.planner.background.PlannerJobService", Permission = "android.permission.BIND_JOB_SERVICE", Exported = false)]
public sealed class PlannerJobService : JobService
{
    /// <summary>Android stops a job after 10 minutes.</summary>
    private static readonly TimeSpan Budget = TimeSpan.FromMinutes(9);

    private readonly Dictionary<int, CancellationTokenSource> _running = [];

    public override bool OnStartJob(JobParameters? parameters)
    {
        var job = parameters is null
            ? null
            : IPlatformApplication.Current?.Services.GetServices<IBackgroundJob>().FirstOrDefault(j => j.Id == parameters.JobId);
        if (parameters is null || job is null)
        {
            // A job from a version that had it, gone since: dropped.
            if (parameters is not null)
            {
                BackgroundJobs.Cancel(this, parameters.JobId);
            }

            return false;
        }

        var stop = new CancellationTokenSource(Budget);
        lock (_running)
        {
            _running[parameters.JobId] = stop;
        }

        _ = Task.Run(async () =>
        {
            var done = true;
            try
            {
                done = await job.RunAsync(this, stop.Token);
            }
            catch (Exception ex)
            {
                AndroidLog.Warn("Planner.Background", $"Job {parameters.JobId}: {ex.GetType().Name}: {ex.Message}");
                done = false;
            }
            finally
            {
                lock (_running)
                {
                    _running.Remove(parameters.JobId);
                }

                stop.Dispose();
            }

            JobFinished(parameters, wantsReschedule: !done);
        });
        return true;
    }

    /// <summary>Android stops it (its network lost, out of time): the run ends, and Android runs it again later.</summary>
    public override bool OnStopJob(JobParameters? parameters)
    {
        if (parameters is not null)
        {
            lock (_running)
            {
                if (_running.TryGetValue(parameters.JobId, out var stop))
                {
                    stop.Cancel();
                }
            }
        }

        return true;
    }
}
