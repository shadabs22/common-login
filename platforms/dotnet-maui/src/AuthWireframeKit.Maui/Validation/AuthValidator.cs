using System.Text.RegularExpressions;

namespace AuthWireframeKit.Maui.Validation;

/// <summary>Client-side checks shared by the auth view models. Rules match shared/contracts/feature-parity.md.</summary>
public static partial class AuthValidator
{
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    public static bool IsValidEmail(string? value) =>
        !string.IsNullOrWhiteSpace(value) && EmailRegex().IsMatch(value.Trim());

    public static string? ValidateLogin(string? userNameOrEmail, string? password)
    {
        if (string.IsNullOrWhiteSpace(userNameOrEmail)) return "Enter your email or username.";
        if (userNameOrEmail.Contains('@') && !IsValidEmail(userNameOrEmail)) return "Enter a valid email address.";
        if (string.IsNullOrEmpty(password)) return "Enter your password.";
        return null;
    }

    public static string? ValidateRegister(string? userName, string? email, string? password, string? confirmPassword, int minPasswordLength)
    {
        if (string.IsNullOrWhiteSpace(userName)) return "Enter your name or username.";
        if (string.IsNullOrWhiteSpace(email)) return "Enter your email address.";
        if (!IsValidEmail(email)) return "Enter a valid email address.";
        if (string.IsNullOrEmpty(password)) return "Enter a password.";
        if (password.Length < minPasswordLength) return $"Password must be at least {minPasswordLength} characters.";
        if (password != confirmPassword) return "Passwords do not match.";
        return null;
    }

    public static string? ValidateForgotPassword(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return "Enter your email address.";
        if (!IsValidEmail(email)) return "Enter a valid email address.";
        return null;
    }

    /// <summary>Checks an optional profile photo. Returns null when it is acceptable.</summary>
    public static string? ValidateProfileImage(string contentType, long sizeInBytes, long maxBytes)
    {
        if (!Models.ProfileImage.AllowedContentTypes.Contains(contentType)) return "Choose a JPG, PNG or WebP image.";
        if (sizeInBytes <= 0) return "That image could not be read. Choose another one.";
        if (sizeInBytes > maxBytes) return $"Profile photo must be {FormatMegabytes(maxBytes)} MB or smaller.";
        return null;
    }

    private static string FormatMegabytes(long bytes) =>
        (bytes / (1024d * 1024d)).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>"Jane Doe" → "JD", "jane.doe@x.com" → "JD", "sam" → "S".</summary>
    public static string GetInitials(string? nameOrEmail)
    {
        if (string.IsNullOrWhiteSpace(nameOrEmail)) return "?";
        var source = nameOrEmail.Split('@')[0];
        var parts = source.Split([' ', '.', '_', '-'], StringSplitOptions.RemoveEmptyEntries);
        var initials = string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
        return initials.Length == 0 ? "?" : initials;
    }
}
