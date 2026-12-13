using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Abstractions;

/// <summary>Moves between the signed-out flow and the signed-in dashboard.</summary>
public interface IAuthNavigator
{
    /// <summary>The page to hand to <c>new Window(...)</c> in <c>App.CreateWindow</c>.</summary>
    Page CreateRootPage();

    /// <summary>Replaces the window root with the login flow (Back cannot return to the dashboard).</summary>
    void ShowLogin();

    /// <summary>Replaces the window root with the dashboard (Back cannot return to login).</summary>
    void ShowDashboard();

    Task GoToRegisterAsync();
    Task GoToForgotPasswordAsync();

    /// <summary>Pops back to the login page inside the signed-out flow.</summary>
    Task BackToLoginAsync();
}
