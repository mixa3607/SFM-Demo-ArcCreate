using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-34-35-014Z-099ba3e7", Notes = 0)]
	public class IntSetting
	{
		public class OnChangeEvent : UnityEvent<int>
		{
		}

		private readonly string settings;

		private readonly int minvalue;

		private readonly int maxvalue;

		private int value;

		public OnChangeEvent OnValueChanged { get; set; }

		public int Value
		{
			get
			{
				return value;
			}
			set
			{
				int clampedValue = minvalue;
				if (value >= minvalue)
				{
					clampedValue = maxvalue;
					if (value <= maxvalue)
					{
						clampedValue = value;
					}
				}
				this.value = clampedValue;
				PlayerPrefs.SetInt(settings, clampedValue);
				OnValueChanged.Invoke(clampedValue);
			}
		}

		public IntSetting(string settings, int defaultValue, int minvalue = int.MinValue, int maxvalue = int.MaxValue)
		{
			this.maxvalue = maxvalue;
			this.settings = settings;
			this.minvalue = minvalue;
			value = PlayerPrefs.GetInt(settings, defaultValue);
			OnValueChanged = new OnChangeEvent();
		}
	}
}
