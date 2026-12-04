using Microsoft.Extensions.Logging;
using SMARTrackM.Services;

namespace SMARTrackM;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if ANDROID
		builder.Services.AddSingleton<IPushTokenProvider, FirebasePushTokenProvider>();
#else
		builder.Services.AddSingleton<IPushTokenProvider, NullPushTokenProvider>();
#endif
		builder.Services.AddSingleton<AuthService>();
		builder.Services.AddTransient<LoginPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
