using CommunityToolkit.Mvvm.ComponentModel;

namespace AuthWireframeKit.Maui.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    public partial bool IsBusy { get; set; }

    public bool IsNotBusy => !IsBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; set; }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    /// <summary>Called by <see cref="Views.AuthPageBase"/> when its page appears.</summary>
    public virtual void OnAppearing() { }

    /// <summary>Called by <see cref="Views.AuthPageBase"/> when its page disappears.</summary>
    public virtual void OnDisappearing() { }

    /// <summary>Runs <paramref name="work"/> with IsBusy set and unexpected errors shown inline.</summary>
    protected async Task RunBusyAsync(Func<Task> work)
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await work();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ErrorMessage = "Something went wrong. Please try again.";
            System.Diagnostics.Debug.WriteLine($"[AuthWireframeKit] {ex}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
