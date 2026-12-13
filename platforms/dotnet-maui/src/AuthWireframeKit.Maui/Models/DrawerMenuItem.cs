namespace AuthWireframeKit.Maui.Models;

public enum DrawerMenuItemKind
{
    /// <summary>Opens <see cref="DrawerMenuItem.PageType"/> in the dashboard detail area.</summary>
    Page,

    /// <summary>Returns to the built-in dashboard page.</summary>
    Dashboard,

    /// <summary>Clears the session and goes back to the login page.</summary>
    SignOut,
}

/// <summary>An entry of the left drawer (flyout) menu.</summary>
public sealed class DrawerMenuItem
{
    public required string Title { get; init; }

    /// <summary>A short glyph or emoji drawn before the title.</summary>
    public string Glyph { get; init; } = "▢";

    public DrawerMenuItemKind Kind { get; init; } = DrawerMenuItemKind.Page;

    /// <summary>Page to show for <see cref="DrawerMenuItemKind.Page"/>. Resolved from DI.</summary>
    public Type? PageType { get; init; }

    /// <summary>Lower numbers come first. Built-ins: Dashboard 0, Settings 800, About 900, Sign Out 1000.</summary>
    public int Order { get; init; } = 500;

    public static DrawerMenuItem ForPage<TPage>(string title, string glyph = "▢", int order = 500)
        where TPage : Page =>
        new() { Title = title, Glyph = glyph, PageType = typeof(TPage), Kind = DrawerMenuItemKind.Page, Order = order };
}
