using System;
using UnityEngine;

namespace ArcCreate.Compose.Components
{
	/// <summary>Groups child Option toggles into a single-selection control, highlighting the chosen option and broadcasting its value through OnSelect.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class OptionsPanel : MonoBehaviour
	{
		/// <summary>All Option components collected from children in Awake; only one is highlighted at a time.</summary>
		private Option[] options;
	
		/// <summary>Value of the currently selected Option, used so setting Value to an unknown value leaves selection unchanged.</summary>
		private string value;
	
		public Action<string> OnSelect { get; set; }
	
		public string Value
		{
			get
			{
				return value;
			}
			set
			{
				foreach (Option option in options)
				{
					if (!(option.Value == value))
					{
						continue;
					}
					this.value = value;
					SetHighlight(option);
					OnSelect?.Invoke(option.Value);
					return;
				}
			}
		}
	
		public void SetValueWithoutNotify(string value)
		{
			foreach (Option option in options)
			{
				if (!(option.Value == value))
				{
					continue;
				}
				this.value = value;
				SetHighlight(option);
				return;
			}
		}
	
		public void OnOptionSelected(Option option)
		{
			value = option.Value;
			SetHighlight(option);
			OnSelect?.Invoke(option.Value);
		}
	
		public Option GetOptionByValue(string value)
		{
			foreach (Option option in options)
			{
				if (option.Value == value)
				{
					return option;
				}
			}
			return null;
		}
	
		private void SetHighlight(Option option)
		{
			foreach (Option option2 in options)
			{
				option2.Highlighted = option2 == option;
			}
		}
	
		private void Awake()
		{
			options = GetComponentsInChildren<Option>();
			if (options.Length != 0)
			{
				SetHighlight(options[0]);
			}
			foreach (Option option in options)
			{
				option.Panel = this;
			}
		}
	}
	
}