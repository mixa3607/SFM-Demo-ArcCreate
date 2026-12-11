namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Contract for scenecontrol components that are toggled on and off over time via an Active value channel.</summary>
	public interface IController
	{
		/// <summary>Channel sampled per timing point; the controller is active when it evaluates to 0.5 or greater.</summary>
		ValueChannel Active { get; set; }
	
		/// <summary>Initial active state captured from the GameObject before any channel overrides it.</summary>
		bool DefaultActive { get; }
	}
	
}