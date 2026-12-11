using System.Threading;
using Cysharp.Threading.Tasks;

namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Pause button handler that fires the parent button's activation only after the pointer is held for at least minDuration, skipping activation if released early.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class HoldPauseHandler : IPauseButtonHandler
	{
		/// <summary>Owning pause button whose OnActivation event is invoked once the hold duration elapses.</summary>
		private readonly PauseButton parent;
	
		/// <summary>Required hold time in seconds before the pause activates.</summary>
		private readonly float minDuration;
	
		/// <summary>Set on pointer release so a pending hold timer does not activate the pause.</summary>
		private bool released;
	
		/// <summary>Cancels the pending hold delay when the pointer is released; recreated for each new press.</summary>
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
	
		/// <summary>Waits minDuration in scaled Update time, then activates the parent button unless the press was released.</summary>
		private async UniTask HoldTask(CancellationToken token)
		{
			await UniTask.Delay((int)(minDuration * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
			if (!released)
			{
				parent.OnActivation.Invoke();
			}
		}
	}
	
}