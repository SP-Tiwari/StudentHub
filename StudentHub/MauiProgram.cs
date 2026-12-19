using Microsoft.Maui.Handlers;


namespace StudentHub;


public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
		.UseMauiApp<App>()
		.ConfigureFonts(fonts =>
		{
			fonts.AddFont("OpenSans-Regular.ttf",
	"OpenSansRegular");
			fonts.AddFont("OpenSans-Semibold.ttf",
	"OpenSansSemibold");
		});
		EntryHandler.Mapper.AppendToMapping(
		"StudentHubEntryStyle",
		(handler, view) =>
		{
#if ANDROID
			handler.PlatformView.BackgroundTintList =
	Android.Content.Res.ColorStateList.ValueOf(
	Android.Graphics.Color.ParseColor("#2563EB"));
#elif WINDOWS
handler.PlatformView.BorderBrush =
new Microsoft.UI.Xaml.Media.SolidColorBrush(
Microsoft.UI.Colors.DodgerBlue);
handler.PlatformView.BorderThickness =
new Microsoft.UI.Xaml.Thickness(1.5);
#endif
		});
		return builder.Build();
	}
}


//namespace StudentHub;


//public static class MauiProgram
//{
//    public static MauiApp CreateMauiApp()
//    {
//        var builder = MauiApp.CreateBuilder();


//        builder
//            .UseMauiApp<App>()
//            .ConfigureFonts(fonts =>
//            {
//                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
//                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
//            });


//        return builder.Build();
//    }
//}