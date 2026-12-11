using ArcCreate.Compose.Popups;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyGroup("Macros")]
	[EmmyDoc("Class for requesting input from user through interacting with the track.")]
	[MoonSharpUserData]
	public class TrackInput
	{
		[EmmyDoc("DEPRECATED. showVertical is no longer supported")]
		public static MacroRequest RequestTiming(bool showVertical = false, string notification = null)
		{
			MacroRequest request = new MacroRequest();
			if (notification == null)
			{
				notification = I18n.S("Compose.Notify.Macros.Select.Timing");
			}
			Services.Popups.Notify(Severity.Info, notification);
			Services.Macros.RequestTrackTiming(request);
			return request;
		}
	
		[EmmyDoc("Request a timing selection. Returned value is accessed through the key \"timing\"")]
		public static MacroRequest RequestTiming(string notification = null)
		{
			MacroRequest request = new MacroRequest();
			if (notification == null)
			{
				notification = I18n.S("Compose.Notify.Macros.Select.Timing");
			}
			Services.Popups.Notify(Severity.Info, notification);
			Services.Macros.RequestTrackTiming(request);
			return request;
		}
	
		[EmmyDoc("Request a vertical position selection. Returned value is accessed through the key \"x\", \"y\" or \"xy\"")]
		public static MacroRequest RequestPosition(int timing, string notification = null)
		{
			MacroRequest request = new MacroRequest();
			if (notification == null)
			{
				notification = I18n.S("Compose.Notify.Macros.Select.Position");
			}
			Services.Popups.Notify(Severity.Info, notification);
			Services.Macros.RequestTrackPosition(request, timing);
			return request;
		}
	
		[EmmyDoc("Request a lane selection. Returned value is accessed through the key \"lane\"")]
		public static MacroRequest RequestLane(string notification = null)
		{
			MacroRequest request = new MacroRequest();
			if (notification == null)
			{
				notification = I18n.S("Compose.Notify.Macros.Select.Lane");
			}
			Services.Popups.Notify(Severity.Info, notification);
			Services.Macros.RequestTrackLane(request);
			return request;
		}
	}
	
}