namespace AuthWireframeKit.Maui.Models;

/// <summary>Body of POST /auth/login (shared/contracts/auth-api.openapi.yaml).</summary>
public sealed record LoginRequest(string UserNameOrEmail, string Password);

/// <summary>Body of POST /auth/register. <paramref name="ProfileImage"/> is optional.</summary>
public sealed record RegisterRequest(string UserName, string Email, string Password, ProfileImage? ProfileImage = null);

/// <summary>Body of POST /auth/forgot-password.</summary>
public sealed record ForgotPasswordRequest(string Email);
