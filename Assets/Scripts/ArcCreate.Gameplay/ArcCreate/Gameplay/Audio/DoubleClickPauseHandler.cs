using UnityEngine;

namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Pause button handler that fires the parent PauseButton's OnActivation event when two releases occur within maxDuration.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class DoubleClickPauseHandler : IPauseButtonHandler
	{
		/// <summary>Pause button whose OnActivation event is invoked once a double click is detected.</summary>
		private readonly PauseButton parent;
	
		/// <summary>Maximum interval in seconds between two releases for them to count as a double click.</summary>
		private readonly float maxDuration;
	
		/// <summary>Time of the previous release, reset to float.MinValue once a double click has fired.</summary>
		private float lastClickAt = float.MinValue;
	
		public DoubleClickPauseHandler(PauseButton parent, float maxDuration)
		{
			OnClick();
			this.maxDuration = maxDuration;
			this.parent = parent;
		}
	
		/// <summary>Ignores press events; double-click timing is measured only on release.</summary>
		public void OnClick()
		{
		}
	
		public void OnRelease()
		{
			float previousClickAt = lastClickAt;
			float now = Time.time;
			lastClickAt = now;
			if (previousClickAt + maxDuration >= now)
			{
				lastClickAt = float.MinValue;
				parent.OnActivation.Invoke();
			}
		}
	}
	
}