using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Abstractions;

/// <summary>Supplies the items of the dashboard explorer. Replace it to load real data.</summary>
public interface IDashboardItemProvider
{
    Task<IReadOnlyList<DashboardItem>> GetItemsAsync(CancellationToken cancellationToken = default);
}
