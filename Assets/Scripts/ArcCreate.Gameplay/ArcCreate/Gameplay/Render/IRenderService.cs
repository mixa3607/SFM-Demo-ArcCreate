using UnityEngine;

namespace ArcCreate.Gameplay.Render
{
	/// <summary>Rendering contract for note layers (tap/hold/arc/trace); calls are queued and flushed into instanced renderer pools by UpdateRenderers.</summary>
	public interface IRenderService
	{
		bool IsLoaded { get; }
	
		Mesh TapMesh { get; }
	
		Mesh HoldMesh { get; }
	
		Mesh ArcTapMesh { get; }
	
		/// <summary>Draws an arc cap; isController selects the controller mesh variant instead of the regular cap.</summary>
		void DrawArcCap(Texture texture, Matrix4x4 matrix, Color color, bool isController);
	
		/// <summary>Draws an arc head, tinting by skin colorId, height y (1..5.5 gradient), redValue (0..1 red highlight), and selected/highlight flags.</summary>
		void DrawArcHead(int colorId, bool highlight, Matrix4x4 matrix, Color color, bool selected, float redValue, float y);
	
		/// <summary>Queues an arc segment draw call; colorId picks the skin color, y drives the vertical gradient, and depth controls draw ordering.</summary>
		void DrawArcSegment(int colorId, bool highlight, Matrix4x4 matrix, Color color, bool selected, float redValue, float y, float depth);
	
		/// <summary>Draws an arc shadow, with cornerOffset supplying the per-corner shadow offset vector.</summary>
		void DrawArcShadow(Matrix4x4 matrix, Color color, Vector4 cornerOffset);
	
		/// <summary>Draws an arc tap; sfx selects the hit-sound variant mesh and pool instead of the silent variant.</summary>
		void DrawArcTap(bool sfx, Texture texture, Matrix4x4 matrix, Color color, bool selected);
	
		void DrawArcTapShadow(Matrix4x4 matrix, Color color);
	
		void DrawConnectionLine(Matrix4x4 matrix, Color color);
	
		void DrawHeightIndicator(Matrix4x4 matrix, Color color);
	
		/// <summary>Draws a hold note, where from sets the hold start fraction and highlight toggles the highlight shader property.</summary>
		void DrawHold(Texture texture, Matrix4x4 matrix, Color color, bool selected, float from, bool highlight);
	
		void DrawTap(Texture texture, Matrix4x4 matrix, Color color, bool selected);
	
		void DrawTraceHead(Matrix4x4 matrix, Color color, bool selected);
	
		void DrawTraceSegment(Matrix4x4 matrix, Color color, bool selected, float depth);
	
		void DrawTraceShadow(Matrix4x4 matrix, Color color);
	
		void SetArcMaterial(Material material);
	
		void SetShadowMaterial(Material material);
	
		/// <summary>Assigns the height-indicator and arc-tap shadow textures, rebuilding their renderer pools.</summary>
		void SetTextures(Texture heightIndicator, Texture arctapShadow);
	
		void SetTraceMaterial(Material material);
	
		void UpdateRenderers();
	}
	
}