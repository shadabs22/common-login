namespace AuthWireframeKit.Maui.Models;

/// <summary>An entry of the style selector dropdown.</summary>
public sealed record StyleOption(AuthStylePreset Preset, string DisplayName, string Description)
{
    public override string ToString() => DisplayName;
}
