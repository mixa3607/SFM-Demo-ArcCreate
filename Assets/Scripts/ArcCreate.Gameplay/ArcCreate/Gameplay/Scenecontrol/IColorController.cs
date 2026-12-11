using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Color module consumed by Controller.UpdateController, which samples these channels each timing frame when EnableColorModule is enabled.</summary>
	public interface IColorController : IController
	{
		/// <summary>Gates per-frame color evaluation; false leaves the controller using its default color unchanged.</summary>
		bool EnableColorModule { get; set; }
	
		/// <summary>Absolute red channel in the 0-255 range, converted along with G/B/A before the HSV offsets are applied.</summary>
		ValueChannel ColorR { get; set; }
	
		/// <summary>Absolute green channel in the 0-255 range, converted along with R/B/A before the HSV offsets are applied.</summary>
		ValueChannel ColorG { get; set; }
	
		/// <summary>Absolute blue channel in the 0-255 range, converted along with R/G/A before the HSV offsets are applied.</summary>
		ValueChannel ColorB { get; set; }
	
		/// <summary>Hue offset in degrees, added to the base color's hue modulo 360.</summary>
		ValueChannel ColorH { get; set; }
	
		/// <summary>Additive saturation offset applied to the base color's saturation, then clamped to 0-1.</summary>
		ValueChannel ColorS { get; set; }
	
		/// <summary>Additive value/brightness offset applied to the base color's value, then clamped to 0-1.</summary>
		ValueChannel ColorV { get; set; }
	
		/// <summary>Absolute alpha channel in the 0-255 range.</summary>
		ValueChannel ColorA { get; set; }
	
		/// <summary>Base color that the R/G/B/A channels are initialized from and that HSV offsets are applied to; also restored on reset.</summary>
		Color DefaultColor { get; }
	
		/// <summary>Applies the evaluated color to the underlying sprite, text, or renderer.</summary>
		void UpdateColor(Color color);
	}
	
}