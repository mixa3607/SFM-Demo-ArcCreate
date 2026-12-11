using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Components
{
	/// <summary>UI scroll forwarder that relays IScrollHandler events from this object to the ScrollReceiver found on a parent transform.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 1)]
	public class ScrollDetector : MonoBehaviour, IScrollHandler, IEventSystemHandler
	{
		/// <summary>Parent ScrollReceiver resolved in Awake, which consumes the forwarded scroll events.</summary>
		private ScrollReceiver passToComponent;
	
		public void OnScroll(PointerEventData eventData)
		{
			passToComponent.ReceiveScroll(eventData);
		}
	
		private void Awake()
		{
			passToComponent = GetComponentInParent<ScrollReceiver>();
		}
	}
	
}