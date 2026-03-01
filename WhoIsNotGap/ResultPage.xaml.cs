using Microsoft.Maui.Media;

namespace WhoIsNotGap;

public partial class ResultPage : ContentPage
{
    private bool _isSpeaking;
    private CancellationTokenSource? _currentCts;
    private readonly string _message;

    public ResultPage(string name, bool isGap)
    {
        InitializeComponent();

        _message = $"{name} {(isGap ? "是GAY" : "不是GAY")}";
        ResultLabel.Text = _message;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
        {
#if ANDROID
            if (Microsoft.Maui.ApplicationModel.Platform.CurrentActivity is Android.App.Activity activity)
            {
                activity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Landscape;
            }
#elif IOS
            if (OperatingSystem.IsIOSVersionAtLeast(16))
            {
                var windowScene = UIKit.UIApplication.SharedApplication.ConnectedScenes.ToArray().FirstOrDefault() as UIKit.UIWindowScene;
                if (windowScene != null)
                {
                    windowScene.RequestGeometryUpdate(new UIKit.UIWindowSceneGeometryPreferencesIOS(UIKit.UIInterfaceOrientationMask.Landscape), null);
                }
            }
            else
            {
                UIKit.UIDevice.CurrentDevice.SetValueForKey(new Foundation.NSNumber((int)UIKit.UIInterfaceOrientation.LandscapeLeft), new Foundation.NSString("orientation"));
            }
#endif
        }

        _isSpeaking = true;
        _currentCts = new CancellationTokenSource();
        await StartSpeakingLoopAsync(_currentCts.Token);
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();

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

        await StopSpeakingAsync();
    }

    private async Task StartSpeakingLoopAsync(CancellationToken cancellationToken)
    {
        while (_isSpeaking && !cancellationToken.IsCancellationRequested)
        {
            try
            {
                await TextToSpeech.Default.SpeakAsync(_message, cancelToken: cancellationToken);
                
                // Small delay to prevent machine gun speech if cancelled or fast
                await Task.Delay(500, cancellationToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in TTS loop: {ex.Message}");
                // Break to avoid infinite error loop
                break; 
            }
        }
    }

    private async Task StopSpeakingAsync()
    {
        _isSpeaking = false;
        if (_currentCts != null)
        {
            await _currentCts.CancelAsync();
            _currentCts.Dispose();
            _currentCts = null;
        }

        try
        {
            if (TextToSpeech.Default != null)
            {
                // Try to cancel any currently playing speech immediately
                await TextToSpeech.Default.SpeakAsync(""); // Sometimes needed to force stop on some platforms?
                                                           // More standard way:
                // Actually TextToSpeech doesn't have a direct 'Stop' method other than Cancel token on SpeakAsync call.
                // But let's check if there is a Cancel method on the singleton.
                // Ah, the SpeakAsync returns a Task that completes when speech is done. Passing cancellation token cancels it.
            }
        }
        catch { }
    }

    private async void OnContentTapped(object sender, TappedEventArgs e)
    {
        // Stop speaking immediately
        await StopSpeakingAsync();

        // Navigate back
        await Navigation.PopAsync();
    }

    private void OnRootGridSizeChanged(object sender, EventArgs e)
    {
        if (sender is not Grid grid || grid.Width <= 0 || grid.Height <= 0)
            return;

        double containerWidth = grid.Width - grid.Padding.HorizontalThickness;
        double containerHeight = grid.Height - grid.Padding.VerticalThickness;

        // 保留少量边距，避免极限字号在不同平台上被裁切
        containerWidth *= 0.96;
        containerHeight *= 0.96;

        if (containerWidth <= 0 || containerHeight <= 0)
            return;

        double low = 10;
        double high = Math.Max(containerWidth, containerHeight);
        double bestFit = low;

        // 二分搜索最大可用字号：既不超宽也不超高
        while (high - low > 0.5)
        {
            double currentSize = (low + high) / 2;
            ResultLabel.FontSize = currentSize;

            // 宽度限制为 containerWidth，高度不限制，以获取实际需要的总高度
            Size request = ResultLabel.Measure(containerWidth, double.PositiveInfinity);
            bool fits = request.Width <= containerWidth && request.Height <= containerHeight;

            if (fits)
            {
                bestFit = currentSize;
                low = currentSize;
            }
            else
            {
                high = currentSize;
            }
        }

        ResultLabel.FontSize = bestFit;
    }
}
