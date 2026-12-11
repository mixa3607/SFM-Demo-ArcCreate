using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate
{
	/// <summary>String-valued settings entry persisted under a PlayerPrefs key, initialized from a default and notifying listeners on every assignment.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-34-35-014Z-099ba3e7", Notes = 0)]
	public class StringSetting
	{
		public class OnChangeEvent : UnityEvent<string>
		{
		}
	
		/// <summary>PlayerPrefs key this setting is stored under; remains fixed for the lifetime of the instance.</summary>
		private readonly string settings;
	
		private string value;
	
		/// <summary>Raised with the new string value after each successful assignment to Value.</summary>
		public OnChangeEvent OnValueChanged { get; set; }
	
		/// <summary>Current value; setting it writes to PlayerPrefs and raises OnValueChanged.</summary>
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
	
}