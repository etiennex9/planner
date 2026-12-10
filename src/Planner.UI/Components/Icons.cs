namespace Planner.UI.Components;

/// <summary>Path data (24×24 view box) of the icons drawn in more than one component, and of the long ones.</summary>
internal static class Icons
{
    public const string Close = "M6 6l12 12M18 6L6 18";

    /// <summary>Two racked servers (Feather's, MIT): the Android app's server, in Settings.</summary>
    public const string Server =
        "M4 2h16a2 2 0 0 1 2 2v4a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2zM4 14h16a2 2 0 0 1 2 2v4a2 2 0 0 1-2 2H4"
        + "a2 2 0 0 1-2-2v-4a2 2 0 0 1 2-2zM6 6h.01M6 18h.01";

    /// <summary>A globe (Feather's, MIT): the language, in Settings.</summary>
    public const string Globe =
        "M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20zM2 12h20M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10"
        + " 15.3 15.3 0 0 1 4-10z";

    /// <summary>A crescent moon (Feather's, MIT): the theme, in Settings.</summary>
    public const string Moon = "M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z";

    /// <summary>An arrow down to a line: a newer version of the app to install.</summary>
    public const string Download = "M12 3v12M7 10l5 5 5-5M5 21h14";

    public const string ChevronRight = "M9 6l6 6-6 6";

    /// <summary>A calendar (Feather's, MIT): Planner's own mark, on the home page.</summary>
    public const string Calendar = "M5 4h14a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2zM16 2v4M8 2v4M3 10h18";

    /// <summary>A gear (Feather's, MIT): Settings.</summary>
    public const string Settings =
        "M12 9a3 3 0 1 0 0 6 3 3 0 0 0 0-6z"
        + "M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1 0 2.83 2 2 0 0 1-2.83 0l-.06-.06a1.65 1.65 0 0 0-1.82-.33 "
        + "1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-2 2 2 2 0 0 1-2-2v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06"
        + "a2 2 0 0 1-2.83 0 2 2 0 0 1 0-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1-2-2 2 2 0 0 1 "
        + "2-2h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 0-2.83 2 2 0 0 1 2.83 0l.06.06a1.65 1.65 "
        + "0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 2-2 2 2 0 0 1 2 2v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 "
        + "1.82-.33l.06-.06a2 2 0 0 1 2.83 0 2 2 0 0 1 0 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21"
        + "a2 2 0 0 1 2 2 2 2 0 0 1-2 2h-.09a1.65 1.65 0 0 0-1.51 1z";
}
