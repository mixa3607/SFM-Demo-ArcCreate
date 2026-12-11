using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate
{
	/// <summary>Float preference backed by PlayerPrefs that clamps writes to a configured range and broadcasts the stored value via OnValueChanged.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-39-35-483Z-78b913fe", Notes = 0)]
	public class FloatSetting
	{
		public class OnChangeEvent : UnityEvent<float>
		{
		}
	
		/// <summary>PlayerPrefs key used to persist the value across sessions.</summary>
		private readonly string settings;
	
		private readonly float minvalue;
	
		private readonly float maxvalue;
	
		private float value;
	
		public float Value
		{
			get
			{
				return value;
			}
			set
			{
				float clamped = minvalue;
				if (minvalue <= value)
				{
					clamped = maxvalue;
					if (value <= maxvalue)
					{
						clamped = value;
					}
				}
				this.value = clamped;
				PlayerPrefs.SetFloat(settings, clamped);
				OnValueChanged.Invoke(clamped);
			}
		}
	
		public OnChangeEvent OnValueChanged { get; set; }
	
		public FloatSetting(string settings, float defaultValue, float minvalue = float.MinValue, float maxvalue = float.MaxValue)
		{
			this.maxvalue = maxvalue;
			this.minvalue = minvalue;
			this.settings = settings;
			value = PlayerPrefs.GetFloat(settings, defaultValue);
			OnValueChanged = new OnChangeEvent();
		}
	}
	
}