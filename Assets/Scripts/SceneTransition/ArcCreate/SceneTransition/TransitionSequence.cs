using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition
{
	/// <summary>Builder that registers ITransition steps for scene show and hide, running each phase concurrently as a single awaited sequence; consumed by SceneTransitionManager.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class TransitionSequence
	{
		private struct TransitionStep
		{
			public ITransition Transition;
	
			public bool IsReversed;
	
			public int Delay;
	
			public TransitionStep(ITransition transiton, int delay, bool isReversed)
			{
				Transition = transiton;
				IsReversed = isReversed;
				Delay = delay;
			}
	
			public async UniTask Show(CancellationToken ct)
			{
				if (Delay > 0 && await UniTask.Delay(Delay, false, PlayerLoopTiming.Update, ct).SuppressCancellationThrow())
				{
					return;
				}
				if (IsReversed)
				{
					await Backward(ct);
				}
				else
				{
					await Forward();
				}
			}
	
			public async UniTask Hide(CancellationToken ct)
			{
				if (Delay > 0 && await UniTask.Delay(Delay, false, PlayerLoopTiming.Update, ct).SuppressCancellationThrow())
				{
					return;
				}
				if (IsReversed)
				{
					await Forward();
				}
				else
				{
					await Backward(ct);
				}
			}
	
			private async UniTask Forward()
			{
				Transition.EnableGameObject();
				await Transition.StartTransition();
			}
	
			private async UniTask Backward(CancellationToken ct)
			{
				await Transition.EndTransition();
				if (!ct.IsCancellationRequested)
				{
					Transition.DisableGameObject();
				}
			}
		}
	
		private readonly List<TransitionStep> onShow;
	
		private readonly List<TransitionStep> onHide;
	
		private readonly List<UniTask> waitTask;
	
		/// <summary>Registration mode for subsequent AddTransition calls: -1 = show only, 1 = hide only, 0 = both.</summary>
		private short mode;
	
		/// <summary>Token source for the current show/hide phase, cancelled and recreated by KillAllAnimations so newly started phases abort in-flight steps.</summary>
		private CancellationTokenSource cts;
	
		public int WaitDurationMs { get; set; }
	
		public int ShowDurationMs { get; private set; }
	
		public int HideDurationMs { get; private set; }
	
		public int FullSequenceMs => WaitDurationMs + ShowDurationMs + HideDurationMs;
	
		public float FullSequenceSeconds => (float)FullSequenceMs / 1000f;
	
		public float WaitDurationSeconds => (float)WaitDurationMs / 1000f;
	
		public float ShowDurationSeconds => (float)ShowDurationMs / 1000f;
	
		public float HidedDurationSeconds => (float)HideDurationMs / 1000f;
	
		public async UniTask Show()
		{
			KillAllAnimations();
			waitTask.Clear();
			for (int i = 0; i < onShow.Count; i++)
			{
				waitTask.Add(onShow[i].Show(cts.Token));
			}
			await UniTask.WhenAll(waitTask);
		}
	
		public async UniTask Hide()
		{
			KillAllAnimations();
			waitTask.Clear();
			for (int i = 0; i < onHide.Count; i++)
			{
				waitTask.Add(onHide[i].Hide(cts.Token));
			}
			await UniTask.WhenAll(waitTask);
		}
	
		public void DisableGameObject()
		{
			foreach (TransitionStep transitionStep in onShow)
			{
				transitionStep.Transition.DisableGameObject();
			}
			foreach (TransitionStep transitionStep2 in onHide)
			{
				transitionStep2.Transition.DisableGameObject();
			}
		}
	
		/// <summary>Disables show-phase transitions and enables hide-phase transitions, used while the incoming scene has not yet taken over.</summary>
		public void EnableGameObject()
		{
			foreach (TransitionStep transitionStep in onShow)
			{
				transitionStep.Transition.DisableGameObject();
			}
			foreach (TransitionStep transitionStep2 in onHide)
			{
				transitionStep2.Transition.EnableGameObject();
			}
		}
	
		public TransitionSequence OnShow()
		{
			mode = -1;
			return this;
		}
	
		public TransitionSequence OnHide()
		{
			mode = 1;
			return this;
		}
	
		public TransitionSequence OnBoth()
		{
			mode = 0;
			return this;
		}
	
		public TransitionSequence SetWaitDuration(int ms)
		{
			WaitDurationMs = ms;
			return this;
		}
	
		/// <summary>Registers a forward transition according to the current mode and extends the show/hide duration to the longest step duration plus its delay.</summary>
		public TransitionSequence AddTransition(ITransition transition, int delay = 0)
		{
			if (mode <= 0)
			{
				onShow.Add(new TransitionStep(transition, delay, false));
				ShowDurationMs = Math.Max(ShowDurationMs, transition.DurationMs + delay);
				if (mode < 0)
				{
					return this;
				}
			}
			onHide.Add(new TransitionStep(transition, delay, false));
			HideDurationMs = Math.Max(HideDurationMs, transition.DurationMs + delay);
			return this;
		}
	
		/// <summary>Registers a reversed transition (EndTransition on show, StartTransition on hide) and extends the matching phase duration.</summary>
		public TransitionSequence AddTransitionReversed(ITransition transition, int delay = 0)
		{
			if (mode <= 0)
			{
				onShow.Add(new TransitionStep(transition, delay, true));
				ShowDurationMs = Math.Max(ShowDurationMs, transition.DurationMs + delay);
				if (mode < 0)
				{
					return this;
				}
			}
			onHide.Add(new TransitionStep(transition, delay, true));
			HideDurationMs = Math.Max(HideDurationMs, transition.DurationMs + delay);
			return this;
		}
	
		/// <summary>Cancels the active token source and replaces it with a fresh one so any running show/hide steps stop.</summary>
		private void KillAllAnimations()
		{
			cts.Cancel();
			cts.Dispose();
			cts = new CancellationTokenSource();
		}
	
		public TransitionSequence()
		{
			onShow = new List<TransitionStep>();
			onHide = new List<TransitionStep>();
			waitTask = new List<UniTask>();
			cts = new CancellationTokenSource();
		}
	}
	
}