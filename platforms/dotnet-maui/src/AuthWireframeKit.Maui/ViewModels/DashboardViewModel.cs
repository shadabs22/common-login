using System.Collections.ObjectModel;
using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AuthWireframeKit.Maui.ViewModels;

/// <summary>
/// State for the drawer and the dashboard page. One instance is shared by both, so the top and
/// bottom pagination bars and the grid/list switch always show the same state.
/// </summary>
public sealed partial class DashboardViewModel : ViewModelBase
{
    private readonly ISessionService _session;
    private readonly IAuthService _auth;
    private readonly IAuthNavigator _navigator;
    private readonly IDashboardItemProvider _itemProvider;
    private IReadOnlyList<DashboardItem> _allItems = [];
    private bool _loaded;

    public DashboardViewModel(
        ISessionService session,
        IAuthService auth,
        IAuthNavigator navigator,
        IDashboardItemProvider itemProvider,
        AuthKitOptions options)
    {
        _session = session;
        _auth = auth;
        _navigator = navigator;
        _itemProvider = itemProvider;
        PageSize = options.DashboardPageSize;
        AppTitle = options.AppTitle;
        MenuItems = new ObservableCollection<DrawerMenuItem>(BuildMenu(options));
    }

    /// <summary>Raised when a drawer entry other than Sign Out is chosen. <see cref="DashboardShell"/> handles it.</summary>
    public event EventHandler<DrawerMenuItem>? MenuItemSelected;

    /// <summary>Raised after <see cref="PagedItems"/> is refilled, so the view can scroll to the top.</summary>
    public event EventHandler? PageChanged;

    public string AppTitle { get; }

    // ----- Session / greeting -----
    public string UserName => _session.UserName;
    public string Email => _session.Email;
    public string GreetingText => $"Hello, {(_session.IsAuthenticated ? _session.UserName : "there")}";
    public string AvatarPlaceholder => _session.AvatarPlaceholder;
    public string? AvatarUrl => _session.AvatarUrl;
    public bool HasAvatar => AvatarImage is not null;
    public bool ShowAvatarInitials => !HasAvatar;

    /// <summary>The photo for <see cref="AvatarUrl"/>: a web URL (real backend) or a local file (demo upload).</summary>
    public ImageSource? AvatarImage => _session.AvatarUrl switch
    {
        null or "" => null,
        var url when Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            => ImageSource.FromUri(uri),
        var path when File.Exists(path) => ImageSource.FromFile(path),
        _ => null,
    };
    public bool IsDemoSession => _session.IsDemoSession;
    public string SessionBadgeText => _session.IsDemoSession ? "TEMPORARY DEMO SESSION" : "SIGNED IN";
    public string SessionStatusText => _session.IsDemoSession
        ? $"Signed in as {_session.Email}. This session lives in memory only."
        : $"Signed in as {_session.Email}.";

    // ----- Drawer -----
    public ObservableCollection<DrawerMenuItem> MenuItems { get; }

    // ----- View mode -----
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsListView))]
    public partial bool IsGridView { get; set; } = true;

    public bool IsListView => !IsGridView;

    [RelayCommand]
    private void ToggleViewMode() => IsGridView = !IsGridView;

    [RelayCommand]
    private void SetViewMode(bool isGrid) => IsGridView = isGrid;

    // ----- Pagination (CurrentPage is 1-based) -----
    public ObservableCollection<DashboardItem> PagedItems { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoPrevious), nameof(CanGoNext), nameof(PageLabel))]
    [NotifyCanExecuteChangedFor(nameof(FirstPageCommand), nameof(PreviousPageCommand), nameof(NextPageCommand), nameof(LastPageCommand))]
    public partial int CurrentPage { get; set; } = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalPages), nameof(CanGoNext), nameof(PageLabel))]
    [NotifyCanExecuteChangedFor(nameof(NextPageCommand), nameof(LastPageCommand))]
    public partial int PageSize { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalPages), nameof(CanGoNext), nameof(PageLabel), nameof(HasItems))]
    [NotifyCanExecuteChangedFor(nameof(NextPageCommand), nameof(LastPageCommand))]
    public partial int TotalItems { get; set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)Math.Max(1, PageSize)));
    public bool CanGoPrevious => CurrentPage > 1;
    public bool CanGoNext => CurrentPage < TotalPages;
    public string PageLabel => $"Page {CurrentPage} of {TotalPages}";
    public bool HasItems => TotalItems > 0;

    [RelayCommand(CanExecute = nameof(CanGoPrevious))]
    private void FirstPage() => GoToPage(1);

    [RelayCommand(CanExecute = nameof(CanGoPrevious))]
    private void PreviousPage() => GoToPage(CurrentPage - 1);

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void NextPage() => GoToPage(CurrentPage + 1);

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void LastPage() => GoToPage(TotalPages);

    // ----- Lifecycle -----
    public override async void OnAppearing()
    {
        base.OnAppearing();
        RefreshSession();
        if (_loaded) return;
        _loaded = true;
        await LoadItemsAsync();
    }

    [RelayCommand]
    private Task LoadItemsAsync() => RunBusyAsync(async () =>
    {
        _allItems = await _itemProvider.GetItemsAsync();
        TotalItems = _allItems.Count;
        GoToPage(Math.Min(CurrentPage, TotalPages));
    });

    private void GoToPage(int page)
    {
        CurrentPage = Math.Clamp(page, 1, TotalPages);
        PagedItems.Clear();
        foreach (var item in _allItems.Skip((CurrentPage - 1) * PageSize).Take(PageSize))
            PagedItems.Add(item);
        PageChanged?.Invoke(this, EventArgs.Empty);
    }

    // ----- Menu actions -----
    [RelayCommand]
    private async Task SelectMenuItemAsync(DrawerMenuItem? item)
    {
        if (item is null) return;
        if (item.Kind == DrawerMenuItemKind.SignOut)
        {
            await SignOutAsync();
            return;
        }
        MenuItemSelected?.Invoke(this, item);
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        try
        {
            await _auth.SignOutAsync();
        }
        finally
        {
            _session.Clear();
            _navigator.ShowLogin();
        }
    }

    private void RefreshSession()
    {
        OnPropertyChanged(nameof(UserName));
        OnPropertyChanged(nameof(Email));
        OnPropertyChanged(nameof(GreetingText));
        OnPropertyChanged(nameof(AvatarPlaceholder));
        OnPropertyChanged(nameof(AvatarUrl));
        OnPropertyChanged(nameof(AvatarImage));
        OnPropertyChanged(nameof(HasAvatar));
        OnPropertyChanged(nameof(ShowAvatarInitials));
        OnPropertyChanged(nameof(IsDemoSession));
        OnPropertyChanged(nameof(SessionBadgeText));
        OnPropertyChanged(nameof(SessionStatusText));
    }

    private static IEnumerable<DrawerMenuItem> BuildMenu(AuthKitOptions options)
    {
        DrawerMenuItem[] builtIn =
        [
            new() { Title = "Dashboard", Glyph = "▦", Kind = DrawerMenuItemKind.Dashboard, Order = 0 },
            DrawerMenuItem.ForPage<SettingsPage>("Settings", "⚙", 800),
            DrawerMenuItem.ForPage<AboutPage>("About", "ⓘ", 900),
            new() { Title = "Sign Out", Glyph = "↩", Kind = DrawerMenuItemKind.SignOut, Order = 1000 },
        ];
        // OrderBy is stable: items with equal Order keep registration order.
        return builtIn.Concat(options.ExtraMenuItems).OrderBy(i => i.Order);
    }
}
