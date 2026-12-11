using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Components
{
	/// <summary>Keeps the attached TMP_InputField's scrollSensitivity in sync with the ScrollSensitivityVertical setting, scaled down by a factor of 10.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[RequireComponent(typeof(TMP_InputField))]
	public class ScrollSensitivityInputField : MonoBehaviour
	{
		private TMP_InputField inputField;
	
		private void Awake()
		{
			inputField = GetComponent<TMP_InputField>();
			inputField.scrollSensitivity = Settings.ScrollSensitivityVertical.Value / 10f;
			Settings.ScrollSensitivityVertical.OnValueChanged.AddListener(OnScrollSensitivitySettings);
		}
	
		private void OnDestroy()
		{
			Settings.ScrollSensitivityVertical.OnValueChanged.RemoveListener(OnScrollSensitivitySettings);
		}
	
		private void OnScrollSensitivitySettings(float sensitivity)
		{
			inputField.scrollSensitivity = sensitivity / 10f;
		}
	}
	
}