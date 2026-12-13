using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Abstractions;

/// <summary>
/// Talks to your identity backend. The kit ships <c>DemoAuthService</c> (no backend) and
/// <c>RestAuthService</c> (follows shared/contracts/auth-api.openapi.yaml). Implement this
/// interface to plug in anything else.
/// </summary>
public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
    Task SignOutAsync(CancellationToken cancellationToken = default);
}
