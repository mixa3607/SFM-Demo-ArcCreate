namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Judgement subsystem contract that queues tap/hold/arc requests and dispatches them to the active input handler each frame.</summary>
	public interface IJudgementService
	{
		/// <summary>World-space Y of the sky input line, used to map screen touches onto the judgement plane.</summary>
		float SkyInputY { get; }
	
		/// <summary>Active debug overlay receiver; a no-op implementation is used while the overlay is hidden.</summary>
		IJudgementDebug Debug { get; }
	
		/// <summary>Toggles the on-screen judgement debug overlay and rebinds Debug to either the real view or a no-op.</summary>
		void SetDebugDisplayMode(bool display);
	
		void Request(LaneTapJudgementRequest request);
	
		void Request(LaneHoldJudgementRequest request);
	
		void Request(ArcJudgementRequest request);
	
		void Request(ArcTapJudgementRequest request);
	
		/// <summary>Polls the active input handler and evaluates all queued requests at the given chart timing; no-op while audio is paused or stopped.</summary>
		void ProcessInput(int currentTiming);
	
		/// <summary>Clears every queued request and resets both the active and autoplay input handlers.</summary>
		void ResetJudge();
	
		/// <summary>Rebuilds the input handler from the current Settings.InputMode value.</summary>
		void RefreshInputHandler();
	}
	
}