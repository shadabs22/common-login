using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Validation;

namespace AuthWireframeKit.Maui.Services;

/// <summary>Keeps the session in memory only; it is gone when the app process ends.</summary>
public sealed class InMemorySessionService : ISessionService
{
    public UserSession? Current { get; private set; }
    public bool IsAuthenticated => Current is not null;
    public string UserName => Current?.UserName ?? string.Empty;
    public string Email => Current?.Email ?? string.Empty;
    public string? AvatarUrl => Current?.AvatarUrl;
    public string AvatarPlaceholder => AuthValidator.GetInitials(Current?.UserName ?? Current?.Email);
    public bool IsDemoSession => Current?.IsDemoSession ?? false;

    public event EventHandler? SessionChanged;

    public void Start(UserSession session)
    {
        Current = session ?? throw new ArgumentNullException(nameof(session));
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        if (Current is null) return;
        Current = null;
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }
}
