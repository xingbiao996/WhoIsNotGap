namespace WhoIsNotGap;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
        {
#if ANDROID
            if (Microsoft.Maui.ApplicationModel.Platform.CurrentActivity is Android.App.Activity activity)
            {
                activity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Portrait;
            }
#elif IOS
            if (OperatingSystem.IsIOSVersionAtLeast(16))
            {
                var windowScene = UIKit.UIApplication.SharedApplication.ConnectedScenes.ToArray().FirstOrDefault() as UIKit.UIWindowScene;
                if (windowScene != null)
                {
                    windowScene.RequestGeometryUpdate(new UIKit.UIWindowSceneGeometryPreferencesIOS(UIKit.UIInterfaceOrientationMask.Portrait), null);
                }
            }
            else
            {
                UIKit.UIDevice.CurrentDevice.SetValueForKey(new Foundation.NSNumber((int)UIKit.UIInterfaceOrientation.Portrait), new Foundation.NSString("orientation"));
            }
#endif
        }
    }

    private async void OnIsNotGapClicked(object sender, EventArgs e)
    {
        await NavigateToResult(false);
    }

    private async void OnIsGapClicked(object sender, EventArgs e)
    {
        await NavigateToResult(true);
    }

    private bool _isNavigating;

    private async Task NavigateToResult(bool isGap)
    {
        if (_isNavigating)
            return;

        _isNavigating = true;

        try
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                await DisplayAlert("有 Problem 喵", "请输入任何の名字（like 文鸿轩）喵~", "AGREE");
                return;
            }

            string name = NameEntry.Text;
            await Navigation.PushAsync(new ResultPage(name, isGap));
        }
        finally
        {
            _isNavigating = false;
        }
    }
}
