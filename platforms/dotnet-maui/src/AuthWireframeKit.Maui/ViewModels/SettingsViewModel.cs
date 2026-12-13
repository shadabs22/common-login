using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;

namespace AuthWireframeKit.Maui.ViewModels;

/// <summary>Placeholder settings: style selector plus session details. Replace or extend freely.</summary>
public sealed partial class SettingsViewModel(IStyleService styles, ISessionService session, AuthKitOptions options)
    : StyleAwareViewModel(styles)
{
    public string UserName => session.UserName;
    public string Email => session.Email;
    public string SessionKind => session.IsDemoSession ? "Temporary demo session (in memory)" : "Signed in";
    public string StylePersistenceNote => options.PersistStyleSelection
        ? "Your style choice is remembered on this device."
        : "Style choice resets on restart (PersistStyleSelection is off).";
}
