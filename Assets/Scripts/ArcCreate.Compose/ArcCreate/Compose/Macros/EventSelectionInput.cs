using ArcCreate.Compose.Popups;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyDoc("Class for requesting note selection input from user.")]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class EventSelectionInput
	{
		[EmmyDoc("Request for selection of a single event.")]
		public static EventSelectionRequest RequestSingleEvent(EventSelectionConstraint constraint, string notification = null)
		{
			EventSelectionRequest eventSelectionRequest = new EventSelectionRequest();
			if (notification == null)
			{
				notification = constraint.GetConstraintDescription();
			}
			Services.Popups.Notify(Severity.Info, notification);
			Services.Macros.RequestSelection(constraint, eventSelectionRequest, v: true);
			return eventSelectionRequest;
		}
	
		[EmmyDoc("Request for selection of multiple events.")]
		public static EventSelectionRequest RequestEvents(EventSelectionConstraint constraint, string notification = null)
		{
			EventSelectionRequest eventSelectionRequest = new EventSelectionRequest();
			if (notification == null)
			{
				notification = constraint.GetConstraintDescription();
			}
			Services.Popups.Notify(Severity.Info, notification);
			Services.Macros.RequestSelection(constraint, eventSelectionRequest, v: false);
			return eventSelectionRequest;
		}
	}
	
}