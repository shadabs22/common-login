using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Validation;

namespace AuthWireframeKit.Maui.Services;

/// <summary>
/// No-backend implementation so the kit works out of the box. Accepts any valid-looking
/// identifier with a password of at least <see cref="AuthKitOptions.MinPasswordLength"/> characters.
/// </summary>
public sealed class DemoAuthService(AuthKitOptions options) : IAuthService
{
    private static readonly TimeSpan SimulatedLatency = TimeSpan.FromMilliseconds(700);

    public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        await Task.Delay(SimulatedLatency, cancellationToken);

        var error = AuthValidator.ValidateLogin(request.UserNameOrEmail, request.Password);
        if (error is not null) return AuthResult.Failure(error);
        if (request.Password.Length < options.MinPasswordLength)
            return AuthResult.Failure($"Demo mode: use a password of at least {options.MinPasswordLength} characters.");

        var identifier = request.UserNameOrEmail.Trim();
        var isEmail = identifier.Contains('@');
        return AuthResult.Success(new UserSession
        {
            UserName = isEmail ? ToDisplayName(identifier) : identifier,
            Email = isEmail ? identifier : $"{identifier.ToLowerInvariant()}@demo.local",
            IsDemoSession = true,
        });
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        await Task.Delay(SimulatedLatency, cancellationToken);

        var error = AuthValidator.ValidateRegister(request.UserName, request.Email, request.Password, request.Password, options.MinPasswordLength);
        if (error is not null) return AuthResult.Failure(error);

        return AuthResult.Success(new UserSession
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            AvatarUrl = await SaveProfileImageAsync(request.ProfileImage, cancellationToken),
            IsDemoSession = true,
        });
    }

    public async Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        await Task.Delay(SimulatedLatency, cancellationToken);

        var error = AuthValidator.ValidateForgotPassword(request.Email);
        return error is not null
            ? AuthResult.Failure(error)
            : AuthResult.Success(message: $"If an account exists for {request.Email.Trim()}, a reset link is on its way. (Demo mode: no email is sent.)");
    }

    public Task SignOutAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    /// <summary>Demo stand-in for an upload: keeps a copy in the app cache and returns its local path.</summary>
    private static async Task<string?> SaveProfileImageAsync(ProfileImage? image, CancellationToken cancellationToken)
    {
        if (image is null) return null;
        var path = Path.Combine(FileSystem.CacheDirectory, $"avatar-{Guid.NewGuid():N}{image.Extension}");
        await File.WriteAllBytesAsync(path, image.Data, cancellationToken);
        return path;
    }

    private static string ToDisplayName(string email)
    {
        var local = email.Split('@')[0];
        var parts = local.Split(['.', '_', '-'], StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parts.Select(p => char.ToUpperInvariant(p[0]) + p[1..]));
    }
}
