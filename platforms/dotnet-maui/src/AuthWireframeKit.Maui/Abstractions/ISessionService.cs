using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Abstractions;

/// <summary>Holds the signed-in user for the lifetime of the app process.</summary>
public interface ISessionService
{
    bool IsAuthenticated { get; }
    UserSession? Current { get; }
    string UserName { get; }
    string Email { get; }
    string? AvatarUrl { get; }

    /// <summary>Initials used inside the wireframe avatar box, e.g. "JD".</summary>
    string AvatarPlaceholder { get; }
    bool IsDemoSession { get; }

    event EventHandler? SessionChanged;

    void Start(UserSession session);
    void Clear();
}
