using System.Net.Http.Json;
using System.Text.Json;
using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;
using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Services;

/// <summary>
/// <see cref="IAuthService"/> over HTTP, following shared/contracts/auth-api.openapi.yaml.
/// Enable with <c>options.UseRestAuthService("https://api.example.com/")</c>.
/// </summary>
public sealed class RestAuthService(HttpClient httpClient, AuthKitOptions options, ISessionService session) : IAuthService
{
    // Omit null fields, so register without a photo sends no "profileImage" key.
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    public Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default) =>
        SendForSessionAsync(options.RestEndpoints.Login, new { userNameOrEmail = request.UserNameOrEmail, password = request.Password }, cancellationToken);

    public Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default) =>
        SendForSessionAsync(options.RestEndpoints.Register, new
        {
            userName = request.UserName,
            email = request.Email,
            password = request.Password,
            profileImage = request.ProfileImage is { } image
                ? new { fileName = image.FileName, contentType = image.ContentType, data = Convert.ToBase64String(image.Data) }
                : null,
        }, cancellationToken);

    public async Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.PostAsJsonAsync(options.RestEndpoints.ForgotPassword, new { email = request.Email }, Json, cancellationToken);
            if (!response.IsSuccessStatusCode) return AuthResult.Failure(await ReadErrorAsync(response, cancellationToken));
            var body = await response.Content.ReadFromJsonAsync<MessageResponse>(Json, cancellationToken);
            return AuthResult.Success(message: body?.Message ?? "If an account exists for that email, a reset link is on its way.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return AuthResult.Failure("Could not reach the server. Check your connection and try again.");
        }
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, options.RestEndpoints.Logout);
            if (session.Current?.AccessToken is { } token)
                message.Headers.Authorization = new("Bearer", token);
            using var _ = await httpClient.SendAsync(message, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Signing out locally must still succeed when the server is unreachable.
        }
    }

    private async Task<AuthResult> SendForSessionAsync(string path, object payload, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.PostAsJsonAsync(path, payload, Json, cancellationToken);
            if (!response.IsSuccessStatusCode) return AuthResult.Failure(await ReadErrorAsync(response, cancellationToken));

            var body = await response.Content.ReadFromJsonAsync<SessionResponse>(Json, cancellationToken);
            if (body is null || string.IsNullOrWhiteSpace(body.Email))
                return AuthResult.Failure("The server returned an unexpected response.");

            return AuthResult.Success(new UserSession
            {
                UserName = body.UserName ?? body.Email,
                Email = body.Email,
                AvatarUrl = body.AvatarUrl,
                AccessToken = body.AccessToken,
                RefreshToken = body.RefreshToken,
                ExpiresAt = body.ExpiresAt,
                IsDemoSession = false,
            });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return AuthResult.Failure("Could not reach the server. Check your connection and try again.");
        }
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ErrorResponse>(Json, cancellationToken);
            if (!string.IsNullOrWhiteSpace(problem?.Message)) return problem.Message;
            if (!string.IsNullOrWhiteSpace(problem?.Detail)) return problem.Detail;
            if (!string.IsNullOrWhiteSpace(problem?.Title)) return problem.Title;
        }
        catch (JsonException) { }
        catch (NotSupportedException) { }

        return (int)response.StatusCode switch
        {
            400 => "Please check the details you entered.",
            401 => "Incorrect email/username or password.",
            409 => "An account with this email already exists.",
            _ => $"Request failed ({(int)response.StatusCode}). Please try again.",
        };
    }

    private sealed record SessionResponse(string? UserName, string Email, string? AvatarUrl, string? AccessToken, string? RefreshToken, DateTimeOffset? ExpiresAt);
    private sealed record MessageResponse(string? Message);
    private sealed record ErrorResponse(string? Message, string? Title, string? Detail);
}
