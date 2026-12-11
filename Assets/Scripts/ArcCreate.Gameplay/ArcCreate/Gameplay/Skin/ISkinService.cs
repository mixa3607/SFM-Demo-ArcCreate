using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Skin contract exposing gameplay rendering colors, track sprites, arc red-intensity values, and the video background selection.</summary>
	public interface ISkinService : ISkinControl
	{
		/// <summary>Accent color applied to the combo counter and its outline for the active skin.</summary>
		Color ComboColor { get; }
	
		/// <summary>Background sprite of the currently selected alignment skin.</summary>
		Sprite DefaultBackground { get; }
	
		/// <summary>Returns the (track, track-extra) sprites for the named track skin, falling back to the first configured option.</summary>
		(Sprite, Sprite) GetTrackSprite(string name);
	
		/// <summary>Stores the red-arc intensity for the given arc color index, or for the unknown-color slot when the index is out of range.</summary>
		void ApplyRedArcValue(int color, float value);
	
		/// <summary>Returns the (arc, arc-low) colors for the given arc color index, clamped to the configured color list.</summary>
		(Color, Color) GetArcColor(int colorId);
	
		/// <summary>Returns the (desaturated-low, low) colors used for arc particles at the given color index.</summary>
		(Color, Color) GetArcParticleColor(int colorId);
	
		/// <summary>Enables the video background for a local file or URI path, respecting the advanced-graphics setting.</summary>
		void SetVideoBackground(string path, bool isUri);
	}
	
}