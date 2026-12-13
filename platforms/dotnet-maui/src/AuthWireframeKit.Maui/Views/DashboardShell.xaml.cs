using AuthWireframeKit.Maui.Controls;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AuthWireframeKit.Maui.Views;

public partial class DashboardShell : FlyoutPage
{
    private readonly DashboardViewModel _viewModel;
    private readonly IServiceProvider _services;

    public DashboardShell(DashboardViewModel viewModel, IServiceProvider services)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _services = services;

        Detail = CreateDashboardDetail();
        viewModel.MenuItemSelected += OnMenuItemSelected;
    }

    private Page CreateDashboardDetail() => new AuthNavigationPage(new DashboardPage(_viewModel));

    private void OnMenuItemSelected(object? sender, DrawerMenuItem item)
    {
        switch (item.Kind)
        {
            case DrawerMenuItemKind.Dashboard:
                Detail = CreateDashboardDetail();
                break;

            case DrawerMenuItemKind.Page when item.PageType is not null:
                var page = (Page)_services.GetRequiredService(item.PageType);
                if (string.IsNullOrEmpty(page.Title)) page.Title = item.Title;
                Detail = new AuthNavigationPage(page);
                break;
        }

        IsPresented = false;
    }
}
