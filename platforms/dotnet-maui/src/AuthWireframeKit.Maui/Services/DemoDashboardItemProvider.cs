using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Services;

/// <summary>24 placeholder items so pagination can be tested immediately.</summary>
public sealed class DemoDashboardItemProvider : IDashboardItemProvider
{
    private static readonly string[] Subtitles =
    [
        "Short placeholder description",
        "Secondary line of wireframe copy",
        "Replace with real content later",
        "Status · Updated just now",
    ];

    public Task<IReadOnlyList<DashboardItem>> GetItemsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DashboardItem> items = Enumerable.Range(1, 24)
            .Select(i => new DashboardItem(i.ToString("00"), $"Sample item {i:00}", Subtitles[(i - 1) % Subtitles.Length]))
            .ToList();
        return Task.FromResult(items);
    }
}
