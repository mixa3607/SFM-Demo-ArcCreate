using System;
using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Serialized color tier for editor beatlines: beatlines whose spacing matches Density are drawn with Color, and a Density of 1 marks the beat line.</summary>
	[Serializable]
	public struct BeatlineColorSetting
	{
		/// <summary>Beatline density (in beats per line) at which this color applies; 1 targets whole beats and settings are applied in ascending Density order.</summary>
		public float Density;
	
		/// <summary>Color rendered for beatlines that fall on this setting's density tier.</summary>
		public Color Color;
	}
	
}