using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition;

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

	public UniTask EndTransition()
	{
		PlaySound();
		return default;
	}

	public UniTask StartTransition()
	{
		PlaySound();
		return default;
	}

	public void PlaySound()
	{
		if (TransitionScene.Instance != null)
		{
			TransitionScene.Instance.PlaySoundEffect(sound);
		}
	}
}
