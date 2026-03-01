using Microsoft.Maui.Graphics;
using Microsoft.Maui.ApplicationModel;
using System; // Action

#if WINDOWS
using Windows.UI.ViewManagement;
#elif ANDROID
using Android.Content.Res;
#endif

namespace WhoIsNotGap.Services;

public static class SystemThemeService
{
#if WINDOWS
    private static UISettings? _uiSettings;

    static SystemThemeService()
    {
        try
        {
            _uiSettings = new UISettings();
            _uiSettings.ColorValuesChanged += (s, e) =>
            {
                MainThread.BeginInvokeOnMainThread(() => ThemeChanged?.Invoke());
            };
        }
        catch { }
    }
#endif

    public static event Action? ThemeChanged;

    public static Color? GetSystemAccentColor()
    {
#if WINDOWS
        try
        {
            var uiSettings = new UISettings();
            var color = uiSettings.GetColorValue(UIColorType.Accent);
            return Color.FromRgba(color.R, color.G, color.B, color.A);
        }
        catch
        {
            return null;
        }
#elif ANDROID
        try
        {
            // Dynamic colors are available on Android 12+ (API 31+)
            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.S)
            {
                var context = Platform.CurrentActivity;
                if (context != null && context.Resources != null)
                {
                    // simple dynamic color if available
                    // android.R.color.system_accent1_500 is a good default for primary
                    var colorId = context.Resources.GetIdentifier("system_accent1_500", "color", "android");
                    if (colorId > 0)
                    {
#pragma warning disable CA1416 // Validate platform compatibility
                         var androidColor = context.Resources.GetColor(colorId, context.Theme);
#pragma warning restore CA1416
                         // Xamarin/Maui Android.Graphics.Color usually has ToArgb()
                         return Color.FromInt(androidColor); 
                    }
                }
            }
        }
        catch
        {
            return null;
        }
        return null;
#else
        return null;
#endif
    }
}
