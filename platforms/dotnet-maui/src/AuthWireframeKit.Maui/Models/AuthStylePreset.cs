namespace AuthWireframeKit.Maui.Models;

/// <summary>
/// The wireframe styles shipped with the kit. Every style defines the same semantic resource keys
/// (see shared/design-tokens/auth-wireframe-tokens.json), so switching never misses a key.
/// </summary>
public enum AuthStylePreset
{
    /// <summary>Classic crisp wireframe: light neutral canvas, 1px sharp borders.</summary>
    StyleOne = 0,

    /// <summary>Soft card wireframe: warmer neutrals, rounded corners, airier padding.</summary>
    StyleTwo = 1,

    /// <summary>Compact high-contrast wireframe: tighter spacing, bold structural borders.</summary>
    StyleThree = 2,
}
