using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>ScriptableObject mapping each Theme to an override Color, with a fallback used when no mapping exists.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[CreateAssetMenu(fileName = "ThemeColor", menuName = "ScriptableObject/ThemeColor")]
	public class ThemeColor : ScriptableObject
	{
		/// <summary>Pairs a Theme with the Color that themed components should display for it.</summary>
		[Serializable]
		public struct ThemeDefinition
		{
			public Theme Theme;
	
			public Color Color;
		}
	
		/// <summary>Ordered theme-to-color mappings scanned by GetColor; the first matching Theme wins.</summary>
		[SerializeField]
		private List<ThemeDefinition> colors;
	
		/// <summary>Color returned when the requested Theme has no entry in colors and as the default asset value.</summary>
		[SerializeField]
		private Color fallback = Color.white;
	
		/// <summary>Resolves the Color for the given Theme from colors, falling back to fallback when unmapped.</summary>
		public Color GetColor(Theme theme)
		{
			List<ThemeDefinition> definitions = colors;
			for (int i = 0; i < definitions.Count; i++)
			{
				ThemeDefinition themeDefinition = definitions[i];
				if (themeDefinition.Theme == theme)
				{
					return themeDefinition.Color;
				}
			}
			return fallback;
		}
	}
	
}