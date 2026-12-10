using Android.App;
using Android.Content;
using AndroidX.Core.App;
using Planner.Mobile.Services;

namespace Planner.Mobile.Background;

/// <summary>
/// What a feature needs to post notifications: a channel, whether they're allowed, and a tap that opens one of the app's
/// pages. Nothing posts any yet, so the manifest doesn't ask for POST_NOTIFICATIONS: the first feature that posts adds it
/// (Android 13+ asks for it), and asks for it after saying what it's for.
/// </summary>
public static class Notifications
{
    /// <summary>The general channel, named by <c>notifications_general_channel</c>.</summary>
    public const string GeneralChannel = "planner.general";

    public static bool Allowed(Context context) => NotificationManagerCompat.From(context)!.AreNotificationsEnabled();

    /// <summary>Android's notification settings for the app.</summary>
    public static void OpenSettings(Activity activity) =>
        activity.StartActivity(new Intent(Android.Provider.Settings.ActionAppNotificationSettings)
            .PutExtra(Android.Provider.Settings.ExtraAppPackage, activity.PackageName)!);

    /// <summary>
    /// Creates <paramref name="id"/>, named in Android's language now: created again, a channel only takes its new name.
    /// </summary>
    public static void EnsureChannel(Context context, string id, int nameResource, NotificationImportance importance = NotificationImportance.Default)
    {
        if (context.GetSystemService(Context.NotificationService) is NotificationManager manager)
        {
            manager.CreateNotificationChannel(new NotificationChannel(id, context.GetString(nameResource), importance));
        }
    }

    /// <summary>A notification on <paramref name="channel"/>, with the app's small icon, that opens <paramref name="path"/>.</summary>
    public static NotificationCompat.Builder Builder(Context context, string channel, string path) =>
        new NotificationCompat.Builder(context, channel)
            .SetSmallIcon(Resource.Drawable.notification_icon)!
            .SetContentIntent(Open(context, path))!
            .SetAutoCancel(true)!;

    /// <summary>Opens the app on one of its pages (<see cref="DeepLinks"/>): each path is its own intent.</summary>
    public static PendingIntent Open(Context context, string path)
    {
        var intent = new Intent(context, typeof(MainActivity))
            .SetAction(Intent.ActionView)!
            .SetData(Android.Net.Uri.Parse($"{DeepLinks.Scheme}://{DeepLinks.Host}/{path.TrimStart('/')}"))!
            .AddFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop | ActivityFlags.SingleTop)!;
        return PendingIntent.GetActivity(context, 0, intent, PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent)!;
    }
}
