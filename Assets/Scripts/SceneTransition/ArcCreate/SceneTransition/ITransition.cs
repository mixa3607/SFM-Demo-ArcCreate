using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition
{
	/// <summary>A single visual transition step that TransitionSequence shows forward (EnableGameObject + StartTransition) and reverses (EndTransition + DisableGameObject).</summary>
	public interface ITransition
	{
		/// <summary>Forward animation length in milliseconds, used by TransitionSequence to compute the overall show/hide duration.</summary>
		int DurationMs { get; }
	
		/// <summary>Activates the transition's GameObject before its forward animation is played.</summary>
		void EnableGameObject();
	
		/// <summary>Deactivates the transition's GameObject once its reverse animation has finished.</summary>
		void DisableGameObject();
	
		/// <summary>Completes once the forward transition animation has finished.</summary>
		UniTask StartTransition();
	
		/// <summary>Plays the reverse animation, completing when the transition has been undone.</summary>
		UniTask EndTransition();
	}
	
}