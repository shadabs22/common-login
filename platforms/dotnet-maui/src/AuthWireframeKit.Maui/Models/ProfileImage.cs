namespace AuthWireframeKit.Maui.Models;

/// <summary>
/// Optional profile photo chosen on Register. Sent as <c>profileImage</c> in POST /auth/register
/// (shared/contracts/auth-api.openapi.yaml) with <see cref="Data"/> base64-encoded.
/// </summary>
public sealed record ProfileImage(string FileName, string ContentType, byte[] Data)
{
    /// <summary>MIME types every platform kit and backend must accept.</summary>
    public static readonly IReadOnlyList<string> AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

    /// <summary>Content type from the picker, or from the file extension when the picker gives none.</summary>
    public static string ResolveContentType(string? reportedContentType, string fileName)
    {
        if (!string.IsNullOrWhiteSpace(reportedContentType) && reportedContentType != "application/octet-stream")
            return reportedContentType.ToLowerInvariant();

        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream",
        };
    }

    /// <summary>File extension matching <see cref="ContentType"/>, for saving a copy.</summary>
    public string Extension => ContentType switch
    {
        "image/png" => ".png",
        "image/webp" => ".webp",
        _ => ".jpg",
    };
}
