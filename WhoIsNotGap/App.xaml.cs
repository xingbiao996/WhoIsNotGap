using System; // For Math
using WhoIsNotGap.Services;

namespace WhoIsNotGap
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UpdateThemeColor();
            SystemThemeService.ThemeChanged += UpdateThemeColor;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        protected override void OnResume()
        {
            base.OnResume();
            UpdateThemeColor();
        }

        protected override void OnStart()
        {
            base.OnStart();
            UpdateThemeColor();
        }

        private void UpdateThemeColor()
        {
            var accentColor = SystemThemeService.GetSystemAccentColor() ?? Color.FromArgb("#512BD4");

            var primaryColor = accentColor;
            var primaryText = Colors.White;

            // Adjust based on theme if needed, usually accent color is fine as is or we can tweak brightness
            if (Application.Current?.RequestedTheme == AppTheme.Dark)
            {
               // Make sure primary is visible on dark background (not too dark)
               if (primaryColor.GetLuminosity() < 0.6f)
                   primaryColor = primaryColor.WithLuminosity(0.6f);

               // In dark mode, buttons usually have lighter background, so dark text
               primaryText = Color.FromArgb("#242424");
            }
            else
            {
               // In light mode, buttons have accent background, usually white text
               primaryText = Colors.White; 
            }

            Resources["Primary"] = primaryColor;
            Resources["PrimaryDark"] = primaryColor;
            Resources["PrimaryText"] = primaryText;
        }
    }
}