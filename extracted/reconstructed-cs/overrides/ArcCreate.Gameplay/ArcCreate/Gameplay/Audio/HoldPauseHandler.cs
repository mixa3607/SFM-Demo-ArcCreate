using System.Threading;
using Cysharp.Threading.Tasks;

namespace ArcCreate.Gameplay.Audio;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class HoldPauseHandler : IPauseButtonHandler
{
	private readonly PauseButton parent;

	private readonly float minDuration;

	private bool released;

	private CancellationTokenSource cts;

	public HoldPauseHandler(PauseButton parent, float minDuration)
	{
		this.minDuration = minDuration;
		this.parent = parent;
		cts = new CancellationTokenSource();
	}

	public void OnClick()
	{
		HoldTask(cts.Token).Forget();
		released = false;
	}

	public void OnRelease()
	{
		released = true;
		cts.Cancel();
		cts.Dispose();
		cts = new CancellationTokenSource();
	}

	private async UniTask HoldTask(CancellationToken token)
	{
		await UniTask.Delay((int)(minDuration * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		if (!released)
		{
			parent.OnActivation.Invoke();
		}
	}
}
