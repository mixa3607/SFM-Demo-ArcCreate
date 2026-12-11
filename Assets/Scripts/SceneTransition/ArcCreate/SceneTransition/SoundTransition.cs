using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition
{
	/// <summary>Non-blocking ITransition that fires a one-shot transition sound effect without moving UI or covering the screen.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	public class SoundTransition : ITransition
	{
		private readonly TransitionScene.Sound sound;
	
		public int DurationMs => 0;
	
		public SoundTransition(TransitionScene.Sound sound)
		{
			this.sound = sound;
		}
	
		public void DisableGameObject()
		{
		}
	
		public void EnableGameObject()
		{
		}
	
		/// <summary>Plays the configured sound effect and completes on the same frame.</summary>
		public UniTask EndTransition()
		{
			PlaySound();
			return default;
		}
	
		/// <summary>Plays the configured sound effect and completes on the same frame.</summary>
		public UniTask StartTransition()
		{
			PlaySound();
			return default;
		}
	
		/// <summary>Routes the sound to the active TransitionScene instance, no-op when no transition scene is loaded.</summary>
		public void PlaySound()
		{
			if (TransitionScene.Instance != null)
			{
				TransitionScene.Instance.PlaySoundEffect(sound);
			}
		}
	}
	
}