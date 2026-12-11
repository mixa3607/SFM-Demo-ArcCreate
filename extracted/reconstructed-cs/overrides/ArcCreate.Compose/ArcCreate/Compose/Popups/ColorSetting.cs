using System;
using UnityEngine;

namespace ArcCreate.Compose.Popups;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public struct ColorSetting : IEquatable<ColorSetting>
{
	public int Id;

	public Color Low;

	public Color High;

	public bool Equals(ColorSetting other)
	{
		return Id == other.Id;
	}
}
