using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-34-35-014Z-099ba3e7", Notes = 0)]
public class StringSetting
{
	public class OnChangeEvent : UnityEvent<string>
	{
	}

	private readonly string settings;

	private string value;

	public OnChangeEvent OnValueChanged { get; set; }

	public string Value
	{
		get
		{
			return value;
		}
		set
		{
			string key = settings;
			this.value = value;
			PlayerPrefs.SetString(key, value);
			OnValueChanged.Invoke(value);
		}
	}

	public StringSetting(string settings, string defaultValue)
	{
		this.settings = settings;
		value = PlayerPrefs.GetString(settings, defaultValue);
		OnValueChanged = new OnChangeEvent();
	}
}
