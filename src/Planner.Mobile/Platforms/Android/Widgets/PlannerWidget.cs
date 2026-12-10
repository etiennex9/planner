using Android.Appwidget;
using Android.Content;
using Android.Widget;
using Planner.Mobile.Background;

namespace Planner.Mobile.Widgets;

/// <summary>
/// The base of a home-screen widget. None is in the launcher's picker yet: a feature's widget derives from this and adds
/// <c>[BroadcastReceiver(Name = "io.github.etiennex9.planner.widgets.…", Label = "@string/…", Exported = true)]</c>,
/// <c>[IntentFilter([AppWidgetManager.ActionAppwidgetUpdate])]</c> and
/// <c>[MetaData(AppWidgetManager.MetaDataAppwidgetProvider, Resource = "@xml/…")]</c>, with its layout under Resources/layout
/// and its info under Resources/xml. Android keeps a widget by its Java name: once released, it never changes.
/// <para>
/// Work that takes a moment (asking the server) goes through a background job (<see cref="BackgroundJobs"/>), not the
/// broadcast, which Android cuts short; the job then calls <see cref="Refresh"/>. A tap opens one of the app's pages
/// (<see cref="Notifications.Open"/>).
/// </para>
/// </summary>
public abstract class PlannerWidget : AppWidgetProvider
{
    /// <summary>Draws the widget with id <paramref name="widgetId"/>.</summary>
    protected abstract RemoteViews Draw(Context context, int widgetId);

    public override void OnUpdate(Context? context, AppWidgetManager? manager, int[]? widgetIds)
    {
        if (context is null || manager is null || widgetIds is null)
        {
            return;
        }

        foreach (var id in widgetIds)
        {
            manager.UpdateAppWidget(id, Draw(context, id));
        }
    }

    /// <summary>Draws every widget of type <typeparamref name="T"/> again, from what the app has now.</summary>
    public static void Refresh<T>(Context context)
        where T : PlannerWidget, new()
    {
        var manager = AppWidgetManager.GetInstance(context)!;
        var ids = manager.GetAppWidgetIds(new ComponentName(context, Java.Lang.Class.FromType(typeof(T))));
        if (ids is { Length: > 0 })
        {
            new T().OnUpdate(context, manager, ids);
        }
    }
}
