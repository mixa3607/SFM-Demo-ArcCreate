using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[RequireComponent(typeof(TMP_InputField))]
public class SettingsInputFieldText : MonoBehaviour
{
	private TMP_InputField input;

	private StringSetting setting;

	private TMP_InputField Input => input = ((!(input == null)) ? input : GetComponent<TMP_InputField>());

	public void Setup(StringSetting setting)
	{
		this.setting = setting;
		UnityAction<string> call = OnSettingChange;
		setting.OnValueChanged.AddListener(call);
		string value = setting.Value;
		Input.SetTextWithoutNotify(value);
	}

	private void Awake()
	{
		TMP_InputField tMP_InputField = Input;
		UnityAction<string> call = OnUIChange;
		tMP_InputField.onValueChanged.AddListener(call);
	}

	private void OnDestroy()
	{
		TMP_InputField tMP_InputField = Input;
		UnityAction<string> call = OnUIChange;
		tMP_InputField.onValueChanged.RemoveListener(call);
		StringSetting stringSetting = setting;
		if (setting != null)
		{
			UnityAction<string> call2 = OnSettingChange;
			stringSetting.OnValueChanged.RemoveListener(call2);
		}
	}

	private void OnSettingChange(string value)
	{
		Input.SetTextWithoutNotify(value);
	}

	private void OnUIChange(string value)
	{
		setting.Value = value;
	}
}
