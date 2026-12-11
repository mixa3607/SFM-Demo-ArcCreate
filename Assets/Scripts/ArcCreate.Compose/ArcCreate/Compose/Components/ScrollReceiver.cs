using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Components
{
	/// <summary>Relays scroll-wheel input forwarded by an ancestor ScrollDetector to subscribers such as Table.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ScrollReceiver : MonoBehaviour
	{
		public event Action<PointerEventData> OnScroll;
	
		/// <summary>Entry point for ScrollDetector, which forwards its IScrollHandler callback here.</summary>
		public void ReceiveScroll(PointerEventData ev)
		{
			OnScroll?.Invoke(ev);
		}
	}
	
}