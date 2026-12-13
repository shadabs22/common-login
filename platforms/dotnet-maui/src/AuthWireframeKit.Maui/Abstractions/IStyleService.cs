using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Abstractions;

/// <summary>Applies one of the wireframe style dictionaries to <c>Application.Current.Resources</c>.</summary>
public interface IStyleService
{
    AuthStylePreset CurrentStyle { get; }
    IReadOnlyList<StyleOption> AvailableStyles { get; }
    bool ShowStyleSelector { get; }

    /// <summary>Raised after a different style has been applied.</summary>
    event EventHandler<AuthStylePreset>? StyleChanged;

    /// <summary>Applies the default (or persisted) style. Safe to call more than once.</summary>
    void Initialize();

    /// <summary>Applies <paramref name="style"/>. Does nothing when it is already the current style.</summary>
    void ApplyStyle(AuthStylePreset style);
}
