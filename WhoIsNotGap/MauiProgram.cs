using Microsoft.Extensions.Logging;

namespace WhoIsNotGap
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("HarmonyOS_Sans_Regular.ttf", "HarmonyOSSansRegular");
                    fonts.AddFont("HarmonyOS_Sans_Bold.ttf", "HarmonyOSSansBold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
