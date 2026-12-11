using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate
{
	/// <summary>Binds a Unity UI Toggle to a BoolSetting, keeping the toggle's visual state and the stored setting value in sync in both directions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[RequireComponent(typeof(Toggle))]
	public class SettingsToggle : MonoBehaviour
	{
		/// <summary>Cached Toggle component on this GameObject, resolved lazily via GetComponent when null.</summary>
		private Toggle toggle;
	
		/// <summary>Bound boolean setting whose value is mirrored by the toggle; null until Setup is called.</summary>
		private BoolSetting setting;
	
		private Toggle Toggle => toggle = ((!(toggle == null)) ? toggle : GetComponent<Toggle>());
	
		/// <summary>Binds this toggle to the given setting and seeds the UI state without firing the setting's change event.</summary>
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
	
		/// <summary>Pushes an external setting change into the toggle without notifying the UI listener.</summary>
		private void OnSettingChange(bool value)
		{
			(toggle = ((!(toggle == null)) ? toggle : GetComponent<Toggle>())).SetIsOnWithoutNotify(value);
		}
	
		/// <summary>Writes a user-driven toggle change back into the bound setting, which propagates to other listeners.</summary>
		private void OnUIChange(bool value)
		{
			setting.Value = value;
		}
	}
	
}