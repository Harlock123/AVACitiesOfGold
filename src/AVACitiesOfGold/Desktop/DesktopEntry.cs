using System.Text;

namespace AVACitiesOfGold.Desktop;

/// <summary>
/// The Linux desktop entry: <c>AVACitiesOfGold install-desktop</c> writes <c>avacitiesofgold.desktop</c> and
/// the icon under the user's data folder (<c>$XDG_DATA_HOME</c>, else <c>~/.local/share</c>), so app launchers
/// (Omarchy's included) list the game with its icon and docks match its window to it; <c>uninstall-desktop</c>
/// takes them away. Nothing needs root. The entry points at the executable it was installed from, so after moving
/// the game, install again.
/// </summary>
public static class DesktopEntry
{
    public const string Id = "avacitiesofgold";
    public const string InstallCommand = "install-desktop", UninstallCommand = "uninstall-desktop";

    /// <summary>The window's class (Avalonia's X11 WM_CLASS is the assembly's name), so the entry and the window are one app.</summary>
    public const string WindowClass = "AVACitiesOfGold";

    /// <summary>True for the desktop entry's own commands (run by <c>Program</c>, before any window).</summary>
    public static bool IsCommand(IReadOnlyList<string> args) =>
        args.Count > 0 && args[0].ToLowerInvariant() is InstallCommand or UninstallCommand;

    /// <summary>Where the user's applications and icons live: <c>$XDG_DATA_HOME</c>, else <c>~/.local/share</c>.</summary>
    public static string DataHome(string? xdgDataHome, string home) =>
        !string.IsNullOrWhiteSpace(xdgDataHome) && Path.IsPathRooted(xdgDataHome) ? xdgDataHome : Path.Combine(home, ".local", "share");

    public static string EntryPath(string dataHome) => Path.Combine(dataHome, "applications", Id + ".desktop");
    public static string IconPath(string dataHome) => Path.Combine(dataHome, "icons", "hicolor", "512x512", "apps", Id + ".png");

    /// <summary>The .desktop file for the game at <paramref name="executable"/>, its icon at <paramref name="icon"/>.</summary>
    public static string Text(string executable, string icon) => $"""
        [Desktop Entry]
        Type=Application
        Name=AVA Cities of Gold
        GenericName=Exploration and trading game
        Comment=Sail west to an unknown continent, chart it, trade with its peoples and seek the seven cities of gold
        Exec={Quote(executable)}
        TryExec={Escape(executable)}
        Icon={Escape(icon)}
        Terminal=false
        Categories=Game;StrategyGame;
        Keywords=exploration;trading;sailing;gold;strategy;retro;
        StartupWMClass={WindowClass}

        """.Replace("\r\n", "\n");

    /// <summary>
    /// An Exec argument as the desktop entry spec wants it: in double quotes, with <c>" ` $ \</c> escaped
    /// (and <c>%</c> doubled, since % starts a field code).
    /// </summary>
    public static string Quote(string path)
    {
        var s = new StringBuilder("\"");
        foreach (var c in path)
        {
            if (c is '"' or '`' or '$' or '\\') s.Append('\\');
            s.Append(c);
            if (c == '%') s.Append('%');
        }
        // A backslash in a desktop file's string value is itself escaped once more.
        return s.Append('"').ToString().Replace("\\", "\\\\");
    }

    /// <summary>A desktop file's string value: a backslash is written twice.</summary>
    private static string Escape(string value) => value.Replace("\\", "\\\\");

    /// <summary>Writes the entry and the icon; gives back what it wrote.</summary>
    public static IReadOnlyList<string> Install(string dataHome, string executable, byte[] iconPng)
    {
        var entry = EntryPath(dataHome);
        var icon = IconPath(dataHome);
        Directory.CreateDirectory(Path.GetDirectoryName(icon)!);
        File.WriteAllBytes(icon, iconPng);
        Directory.CreateDirectory(Path.GetDirectoryName(entry)!);
        File.WriteAllText(entry, Text(executable, icon));
        return [entry, icon];
    }

    /// <summary>Removes the entry and the icon; gives back what was there to remove.</summary>
    public static IReadOnlyList<string> Uninstall(string dataHome)
    {
        var removed = new List<string>();
        foreach (var path in new[] { EntryPath(dataHome), IconPath(dataHome) })
        {
            if (!File.Exists(path)) continue;
            File.Delete(path);
            removed.Add(path);
        }
        return removed;
    }
}
