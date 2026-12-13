namespace AuthWireframeKit.Maui.Models;

/// <summary>Outcome of a login, registration or forgot-password call.</summary>
public sealed record AuthResult
{
    public bool Succeeded { get; init; }
    public string? ErrorMessage { get; init; }
    public UserSession? Session { get; init; }

    /// <summary>Optional neutral message to show the user (e.g. forgot-password confirmation).</summary>
    public string? Message { get; init; }

    public static AuthResult Success(UserSession? session = null, string? message = null) =>
        new() { Succeeded = true, Session = session, Message = message };

    public static AuthResult Failure(string errorMessage) =>
        new() { Succeeded = false, ErrorMessage = errorMessage };
}
