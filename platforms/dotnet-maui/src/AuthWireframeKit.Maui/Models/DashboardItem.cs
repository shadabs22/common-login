namespace AuthWireframeKit.Maui.Models;

/// <summary>A card shown in the dashboard items explorer.</summary>
public sealed record DashboardItem(string Id, string Title, string Subtitle, string? ImageUrl = null)
{
    /// <summary>Short text drawn inside the wireframe image placeholder.</summary>
    public string PlaceholderText => $"IMG {Id}";
}
