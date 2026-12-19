using CustomHandlerDemo.Handlers;
using Microsoft.Extensions.Logging;
namespace CustomHandlerDemo;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont(
					"OpenSans-Regular.ttf",
					"OpenSansRegular");
			});
		builder.ConfigureMauiHandlers(handlers =>
		{
			handlers.AddHandler<
				CustomHandlerDemo.Controls.CustomEntry,
				CustomEntryHandler>();
		});
#if DEBUG
		builder.Logging.AddDebug();
#endif
		return builder.Build();
	}
}