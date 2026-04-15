using Microsoft.Extensions.Logging;

#if WINDOWS
using Maui_AspectFitImageSample.Images;
#endif

namespace Maui_AspectFitImageSample;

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
			})
			.ConfigureImageSources(services =>
			{
#if WINDOWS
				services.AddService<FileImageSource>(provider => new FileImageSourceServiceWithWritableBitmap());
#endif
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}