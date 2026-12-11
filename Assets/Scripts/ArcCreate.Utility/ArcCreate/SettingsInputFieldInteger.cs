using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate
{
	/// <summary>Two-way binding that keeps a TMP_InputField in sync with an IntSetting, parsing typed expressions through Evaluator.TryInt.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[RequireComponent(typeof(TMP_InputField))]
	public class SettingsInputFieldInteger : MonoBehaviour
	{
		[SerializeField] private TMP_InputField input;
	
		[SerializeField] private IntSetting setting;
	
		private TMP_InputField Input => input = input == null ? GetComponent<TMP_InputField>() : input;
	
		public void Setup(IntSetting setting)
		{
			this.setting = setting;
			setting.OnValueChanged.AddListener(OnSettingChange);
			Input.SetTextWithoutNotify(setting.Value.ToString());
		}
	
		private void Awake()
		{
			Input.onValueChanged.AddListener(OnUIChange);
		}
	
		private void OnDestroy()
		{
			Input.onValueChanged.RemoveListener(OnUIChange);
			setting?.OnValueChanged.RemoveListener(OnSettingChange);
		}
	
		private void OnSettingChange(int value)
		{
			Input.SetTextWithoutNotify(value.ToString());
		}
	
		/// <summary>Parses the raw input as an integer expression, writes valid results to the setting, and rewrites the field to the setting's canonical value.</summary>
		private void OnUIChange(string value)
		{
			if (Evaluator.TryInt(value, out int result))
			{
				setting.Value = result;
			}
	
			Input.SetTextWithoutNotify(setting.Value.ToString());
		}
	}
	
}