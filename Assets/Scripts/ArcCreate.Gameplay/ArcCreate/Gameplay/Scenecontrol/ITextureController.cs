using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Contract for scene controllers that animate a sprite's texture UV offset and tiling through ValueChannels (implemented by SpriteController and driven by Controller.UpdateController).</summary>
	public interface ITextureController : IController
	{
		/// <summary>Gates per-frame evaluation of the texture channels; Controller sets it when a texture channel is assigned and clears it on Reset.</summary>
		bool EnableTextureModule { get; set; }
	
		/// <summary>Channel supplying the horizontal UV offset sampled at the current timing.</summary>
		ValueChannel TextureOffsetX { get; set; }
	
		ValueChannel TextureOffsetY { get; set; }
	
		/// <summary>Channel supplying the horizontal UV tiling scale sampled at the current timing.</summary>
		ValueChannel TextureScaleX { get; set; }
	
		ValueChannel TextureScaleY { get; set; }
	
		/// <summary>Offset captured from the shader's _Modify vector at SetupDefault, used when the texture module is reset.</summary>
		Vector2 DefaultTextureOffset { get; }
	
		Vector2 DefaultTextureScale { get; }
	
		/// <summary>Writes the resolved UV offset and scale into the renderer's _Modify material property block.</summary>
		void UpdateTexture(Vector2 offset, Vector2 scale);
	}
	
}