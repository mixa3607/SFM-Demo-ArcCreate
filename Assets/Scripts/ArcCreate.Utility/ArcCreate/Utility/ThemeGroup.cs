using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate.Utility
{
	/// <summary>ScriptableObject asset that resolves the active Theme (with an optional override), persists the selection in PlayerPrefs, and broadcasts changes to themed components.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[CreateAssetMenu(fileName = "Theme", menuName = "ScriptableObject/Theme")]
	public class ThemeGroup : ScriptableObject
	{
		public class OnChangeEvent : UnityEvent<Theme>
		{
		}
	
		/// <summary>PlayerPrefs key under which the selected theme's enum value is stored.</summary>
		[SerializeField]
		private string playerPrefKey;
	
		/// <summary>Theme reported by LastSelectedTheme when no selection has been saved yet.</summary>
		[SerializeField]
		private Theme defaultTheme;
	
		private Theme value;
	
		/// <summary>Temporary theme override that takes precedence over the user-selected value while it has a value.</summary>
		private Option<Theme> overrideValue;
	
		/// <summary>Sets or clears the temporary override theme and re-broadcasts the effective selection.</summary>
		public Option<Theme> OverrideValue
		{
			get
			{
				return overrideValue;
			}
			set
			{
				overrideValue = value;
				Update();
			}
		}
	
		/// <summary>Effective theme: the override when present, otherwise the user-selected value.</summary>
		public Theme Value
		{
			get
			{
				if (!overrideValue.HasValue)
				{
					return value;
				}
				return overrideValue.Value;
			}
			set
			{
				this.value = value;
				Update();
			}
		}
	
		/// <summary>Theme restored from PlayerPrefs, falling back to defaultTheme when nothing is stored.</summary>
		public Theme LastSelectedTheme => (Theme)PlayerPrefs.GetInt(playerPrefKey, (int)defaultTheme);
	
		/// <summary>Raised with the new theme whenever the effective selection changes; consumed by ThemedComponent.</summary>
		public OnChangeEvent OnValueChange { get; set; } = new OnChangeEvent();
	
		/// <summary>Broadcasts the effective theme via OnValueChange and persists it to PlayerPrefs.</summary>
		private void Update()
		{
			Theme selectedTheme = overrideValue.HasValue ? overrideValue.Value : value;
			OnValueChange.Invoke(selectedTheme);
			PlayerPrefs.SetInt(playerPrefKey, (int)selectedTheme);
		}
	}
	
}