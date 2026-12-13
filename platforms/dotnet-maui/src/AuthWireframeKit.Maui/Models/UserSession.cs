namespace AuthWireframeKit.Maui.Models;

/// <summary>The signed-in user, as returned by an <see cref="Abstractions.IAuthService"/>.</summary>
public sealed record UserSession
{
    public required string UserName { get; init; }
    public required string Email { get; init; }
    public string? AvatarUrl { get; init; }
    public bool IsDemoSession { get; init; }

    /// <summary>Bearer token from a real backend; null for demo sessions.</summary>
    public string? AccessToken { get; init; }
    public string? RefreshToken { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
}
