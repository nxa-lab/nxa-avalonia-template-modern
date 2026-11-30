using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace Modern.Avalonia.Template.Android;

[Activity(
    Label = "Modern.Avalonia.Template.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}
