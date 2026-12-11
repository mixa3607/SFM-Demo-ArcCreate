using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-34-35-014Z-099ba3e7", Notes = 0)]
public class BoolSetting
{
	public class OnChangeEvent : UnityEvent<bool>
	{
	}

	private readonly string settings;

	private bool value;

	public OnChangeEvent OnValueChanged { get; set; }

	public bool Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			PlayerPrefs.SetInt(settings, value ? 1 : 0);
			OnValueChanged.Invoke(value);
		}
	}

	public BoolSetting(string settings, bool defaultValue)
	{
		this.settings = settings;
		int num = PlayerPrefs.GetInt(settings, defaultValue ? 1 : 0);
		value = num == 1;
		OnValueChanged = new OnChangeEvent();
	}
}
