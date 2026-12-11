using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Utility
{
	/// <summary>Keeps the color of its required Graphic in sync with the active theme resolved by an assigned ThemeColor.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[RequireComponent(typeof(Graphic))]
	public class ThemedComponent : MonoBehaviour
	{
		/// <summary>Source of the active theme and the change event that triggers recoloring.</summary>
		[SerializeField]
		private ThemeGroup themeGroup;
	
		/// <summary>Palette that resolves each theme to a concrete color, with a fallback when no entry matches.</summary>
		[SerializeField]
		private ThemeColor themeColor;
	
		/// <summary>Cached Graphic whose color is updated to the resolved theme color.</summary>
		private Graphic graphic;
	
		/// <summary>Caches the Graphic, subscribes to theme changes, and applies the current theme color immediately.</summary>
		private void Awake()
		{
			graphic = GetComponent<Graphic>();
			themeGroup.OnValueChange.AddListener(OnThemeChange);
			graphic.color = themeColor.GetColor(themeGroup.Value);
		}
	
		/// <summary>Unsubscribes from the theme change event to avoid dangling listeners after destruction.</summary>
		private void OnDestroy()
		{
			themeGroup.OnValueChange.RemoveListener(OnThemeChange);
		}
	
		private void OnThemeChange(Theme theme)
		{
			graphic.color = themeColor.GetColor(theme);
		}
	}
	
}