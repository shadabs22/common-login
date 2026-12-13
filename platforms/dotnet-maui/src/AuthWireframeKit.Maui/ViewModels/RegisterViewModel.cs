using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Validation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AuthWireframeKit.Maui.ViewModels;

public sealed partial class RegisterViewModel(
    IAuthService auth,
    ISessionService session,
    IStyleService styles,
    IAuthNavigator navigator,
    IMediaPicker mediaPicker,
    AuthKitOptions options) : StyleAwareViewModel(styles)
{
    [ObservableProperty]
    public partial string UserName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ConfirmPassword { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordToggleText))]
    public partial bool IsPasswordHidden { get; set; } = true;

    public string PasswordToggleText => IsPasswordHidden ? "Show" : "Hide";

    public string PasswordHint => $"At least {options.MinPasswordLength} characters.";

    // ----- Optional profile photo -----
    public bool IsProfileImageEnabled => options.EnableProfileImage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasProfileImage), nameof(ShowProfileImagePlaceholder), nameof(ProfileImagePreview), nameof(ProfileImageButtonText))]
    [NotifyCanExecuteChangedFor(nameof(RemoveProfileImageCommand))]
    public partial ProfileImage? ProfileImage { get; set; }

    public bool HasProfileImage => ProfileImage is not null;
    public bool ShowProfileImagePlaceholder => !HasProfileImage;

    public ImageSource? ProfileImagePreview => ProfileImage is { } image
        ? ImageSource.FromStream(() => new MemoryStream(image.Data))
        : null;

    public string ProfileImageButtonText => HasProfileImage ? "Change photo" : "Add photo";

    public string ProfileImageHint =>
        $"Optional. JPG, PNG or WebP, up to {options.MaxProfileImageBytes / (1024d * 1024d):0.#} MB.";

    [RelayCommand]
    private async Task PickProfileImageAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;

        FileResult? file;
        try
        {
            var picked = await mediaPicker.PickPhotosAsync(new MediaPickerOptions
            {
                Title = "Choose a profile photo",
                SelectionLimit = 1,
                MaximumWidth = options.ProfileImageMaxDimension,
                MaximumHeight = options.ProfileImageMaxDimension,
                CompressionQuality = 85,
            });
            file = picked?.FirstOrDefault();
        }
        catch (PermissionException)
        {
            ErrorMessage = "Allow access to your photos to add a profile photo.";
            return;
        }
        catch (FeatureNotSupportedException)
        {
            ErrorMessage = "This device can't pick photos.";
            return;
        }

        if (file is null) return; // Cancelled: keep the current photo.

        byte[] data;
        try
        {
            await using var stream = await file.OpenReadAsync();
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer);
            data = buffer.ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ErrorMessage = "That image could not be read. Choose another one.";
            return;
        }

        var contentType = ProfileImage.ResolveContentType(file.ContentType, file.FileName);
        var error = AuthValidator.ValidateProfileImage(contentType, data.Length, options.MaxProfileImageBytes);
        if (error is not null)
        {
            ErrorMessage = error;
            return;
        }

        ProfileImage = new ProfileImage(file.FileName, contentType, data);
    }

    [RelayCommand(CanExecute = nameof(HasProfileImage))]
    private void RemoveProfileImage() => ProfileImage = null;

    [RelayCommand]
    private void TogglePasswordVisibility() => IsPasswordHidden = !IsPasswordHidden;

    [RelayCommand]
    private Task CreateAccountAsync() => RunBusyAsync(async () =>
    {
        var error = AuthValidator.ValidateRegister(UserName, Email, Password, ConfirmPassword, options.MinPasswordLength);
        if (error is not null)
        {
            ErrorMessage = error;
            return;
        }

        var result = await auth.RegisterAsync(new RegisterRequest(UserName.Trim(), Email.Trim(), Password, ProfileImage));
        if (!result.Succeeded || result.Session is null)
        {
            ErrorMessage = result.ErrorMessage ?? "Could not create the account.";
            return;
        }

        session.Start(result.Session);
        Password = ConfirmPassword = string.Empty;
        ProfileImage = null;
        navigator.ShowDashboard();
    });

    [RelayCommand]
    private Task BackToLoginAsync() => navigator.BackToLoginAsync();
}
