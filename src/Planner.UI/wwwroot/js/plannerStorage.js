// Storage for BrowserStorage.cs: localStorage and sessionStorage.

// Storage can be blocked (private windows, site data turned off). Preferences are a convenience, so failures are ignored.
export function getItem(key) {
    try {
        return localStorage.getItem(key);
    } catch {
        return null;
    }
}

export function setItem(key, value) {
    try {
        localStorage.setItem(key, value);
    } catch {
        // Not saved; the default applies next time.
    }
}

// The tab's own storage, which outlives a reload and the browser discarding the tab in the background. Blocked storage
// loses it, like the preferences.
export function getSessionItem(key) {
    try {
        return sessionStorage.getItem(key);
    } catch {
        return null;
    }
}

export function setSessionItem(key, value) {
    try {
        sessionStorage.setItem(key, value);
    } catch {
        // Not kept; a restored tab opens without it.
    }
}

export function removeSessionItem(key) {
    try {
        sessionStorage.removeItem(key);
    } catch {
        // Nothing was kept.
    }
}
