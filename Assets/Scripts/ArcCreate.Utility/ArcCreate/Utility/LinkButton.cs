using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Utility
{
	/// <summary>Opens the configured URL in the system browser when the required Button on the same GameObject is clicked, unregistering the listener on destroy.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[RequireComponent(typeof(Button))]
	public class LinkButton : MonoBehaviour
	{
		/// <summary>URL passed to Application.OpenURL when the button is clicked.</summary>
		[SerializeField]
		private string targetLink;
	
		private void Awake()
		{
			Button component = GetComponent<Button>();
			UnityAction call = GoToTargetLink;
			component.onClick.AddListener(call);
		}
	
		private void OnDestroy()
		{
			Button component = GetComponent<Button>();
			UnityAction call = GoToTargetLink;
			component.onClick.RemoveListener(call);
		}
	
		private void GoToTargetLink()
		{
			Application.OpenURL(targetLink);
		}
	}
	
}