namespace ArcCreate.Compose.Macros
{
	/// <summary>Contract for the macro service that opens macro dialogs and resolves LUA macro track/selection requests through editor navigation actions.</summary>
	public interface IMacroService
	{
		void CreateDialog(string dialogTitle, DialogField[] fields, MacroRequest request);
	
		void RunMacro(string macro);
	
		/// <summary>Requests an event selection matching the constraint; the trailing bool indicates whether a single valid selection should complete the request immediately.</summary>
		void RequestSelection(EventSelectionConstraint constraint, EventSelectionRequest request, bool v);
	
		void RequestTrackLane(MacroRequest request);
	
		void RequestTrackPosition(MacroRequest request, int timing);
	
		void RequestTrackTiming(MacroRequest request);
	}
	
}