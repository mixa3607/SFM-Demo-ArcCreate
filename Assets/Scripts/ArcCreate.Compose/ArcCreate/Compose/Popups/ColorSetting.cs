using System;
using UnityEngine;

namespace ArcCreate.Compose.Popups
{
	/// <summary>A selectable arc color entry shown in ArcColorPickerWindow and rendered as a gradient by ArcColorPickerRow.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public struct ColorSetting : IEquatable<ColorSetting>
	{
		/// <summary>Index of the color slot; 0/1/2 map to the Blue/Red/Green presets and other values are custom, and it alone determines equality.</summary>
		public int Id;
	
		/// <summary>Low-end color of the arc gradient (secondary gradient stop in ArcColorPickerRow).</summary>
		public Color Low;
	
		/// <summary>High-end color of the arc gradient (primary gradient stop in ArcColorPickerRow).</summary>
		public Color High;
	
		/// <summary>Compares entries by Id only, so gradient colors do not affect selection identity.</summary>
		public bool Equals(ColorSetting other)
		{
			return Id == other.Id;
		}
	}
	
}