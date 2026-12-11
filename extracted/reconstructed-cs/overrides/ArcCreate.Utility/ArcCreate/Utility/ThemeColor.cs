using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[CreateAssetMenu(fileName = "ThemeColor", menuName = "ScriptableObject/ThemeColor")]
public class ThemeColor : ScriptableObject
{
	[Serializable]
	public struct ThemeDefinition
	{
		public Theme Theme;

		public Color Color;
	}

	[SerializeField]
	private List<ThemeDefinition> colors;

	[SerializeField]
	private Color fallback = Color.white;

	public Color GetColor(Theme theme)
	{
		List<ThemeDefinition> list = colors;
		for (int i = 0; i < list.Count; i++)
		{
			ThemeDefinition themeDefinition = list[i];
			if (themeDefinition.Theme == theme)
			{
				return themeDefinition.Color;
			}
		}
		return fallback;
	}
}
