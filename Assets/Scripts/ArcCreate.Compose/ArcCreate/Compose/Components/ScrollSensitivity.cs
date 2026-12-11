using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Keeps a ScrollRect's scrollSensitivity synced with either the vertical or horizontal scroll-sensitivity FloatSetting from Settings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollSensitivity : MonoBehaviour
	{
		private ScrollRect scrollRect;
	
		/// <summary>Selects Settings.ScrollSensitivityVertical when set, otherwise Settings.ScrollSensitivityHorizontal.</summary>
		[SerializeField]
		private bool isVertical;
	
		private void Awake()
		{
			scrollRect = GetComponent<ScrollRect>();
			FloatSetting setting = isVertical ? Settings.ScrollSensitivityVertical : Settings.ScrollSensitivityHorizontal;
			scrollRect.scrollSensitivity = setting.Value;
			setting.OnValueChanged.AddListener(OnScrollSensitivitySettings);
		}
	
		private void OnDestroy()
		{
			FloatSetting setting = isVertical ? Settings.ScrollSensitivityVertical : Settings.ScrollSensitivityHorizontal;
			setting.OnValueChanged.RemoveListener(OnScrollSensitivitySettings);
		}
	
		private void OnScrollSensitivitySettings(float sensitivity)
		{
			scrollRect.scrollSensitivity = sensitivity;
		}
	}
	
}