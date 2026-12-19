using CustomHandlerDemo.Controls;
using Microsoft.Maui.Handlers;
#if ANDROID
using Android.Content.Res;
using Android.Graphics;
#elif WINDOWS
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
#endif
namespace CustomHandlerDemo.Handlers;

public class CustomEntryHandler : EntryHandler
{
	public CustomEntryHandler() : base(Mapper)
	{
	}
	public static IPropertyMapper<IEntry, CustomEntryHandler>
		Mapper = new PropertyMapper<IEntry, CustomEntryHandler>(EntryHandler.Mapper)
		{
			[nameof(IEntry.Text)] = MapText,
		};
	private static void MapText(
	   CustomEntryHandler handler,
	   IEntry entry)
	{
		EntryHandler.MapText(handler, entry);
#if ANDROID
        handler.PlatformView.BackgroundTintList =
            ColorStateList.ValueOf(
             Android.Graphics.Color.ParseColor("#2563EB"));
		
		#elif WINDOWS
        handler.PlatformView.BorderBrush =
            new Microsoft.UI.Xaml.Media.SolidColorBrush(
                ColorHelper.FromArgb(255, 37, 99, 235));
        handler.PlatformView.BorderThickness =
            new Microsoft.UI.Xaml.Thickness(2);
#endif
	}
}