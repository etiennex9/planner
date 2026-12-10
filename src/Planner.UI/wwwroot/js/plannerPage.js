// The page's shell (MainLayout.razor): tells .NET when the page goes out of sight and comes back, which the check for a new
// release follows (UpdateCheck.cs), and names the page's language for screen readers.

export function attach(dotnet, language) {
    document.documentElement.lang = language;

    function report() {
        dotnet.invokeMethodAsync("OnVisibilityChanged", document.visibilityState === "visible").catch(e => console.error(e));
    }

    document.addEventListener("visibilitychange", report);
    report();

    return {
        dispose() {
            document.removeEventListener("visibilitychange", report);
        },
    };
}
