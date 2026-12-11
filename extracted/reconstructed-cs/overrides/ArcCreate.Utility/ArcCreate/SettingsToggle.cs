using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[RequireComponent(typeof(Toggle))]
public class SettingsToggle : MonoBehaviour
{
	private Toggle toggle;

	private BoolSetting setting;

	private Toggle Toggle => toggle = ((!(toggle == null)) ? toggle : GetComponent<Toggle>());

	public void Setup(BoolSetting setting)
	{
		this.setting = setting;
		UnityAction<bool> call = OnSettingChange;
		setting.OnValueChanged.AddListener(call);
		bool value = setting.Value;
		(toggle = ((!(toggle == null)) ? toggle : GetComponent<Toggle>())).SetIsOnWithoutNotify(value);
	}

	private void Awake()
	{
		Toggle toggle = (this.toggle = ((!(this.toggle == null)) ? this.toggle : GetComponent<Toggle>()));
		UnityAction<bool> call = OnUIChange;
		toggle.onValueChanged.AddListener(call);
	}

	private void OnDestroy()
	{
		Toggle toggle = (this.toggle = ((!(this.toggle == null)) ? this.toggle : GetComponent<Toggle>()));
		UnityAction<bool> call = OnUIChange;
		toggle.onValueChanged.RemoveListener(call);
		BoolSetting boolSetting = setting;
		if (setting != null)
		{
			UnityAction<bool> call2 = OnSettingChange;
			boolSetting.OnValueChanged.RemoveListener(call2);
		}
	}

	private void OnSettingChange(bool value)
	{
		(toggle = ((!(toggle == null)) ? toggle : GetComponent<Toggle>())).SetIsOnWithoutNotify(value);
	}

	private void OnUIChange(bool value)
	{
		setting.Value = value;
	}
}
