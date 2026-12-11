using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>Keeps this GameObject's active state synchronized with the user's Settings.ShowFPSCounter toggle.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class FpsCounterMenu : MonoBehaviour
	{
		private void Awake()
		{
			Settings.ShowFPSCounter.OnValueChanged.AddListener(OnSettings);
			base.gameObject.SetActive(Settings.ShowFPSCounter.Value);
		}
	
		private void OnDestroy()
		{
			Settings.ShowFPSCounter.OnValueChanged.RemoveListener(OnSettings);
		}
	
		private void OnSettings(bool on)
		{
			base.gameObject.SetActive(on);
		}
	}
	
}