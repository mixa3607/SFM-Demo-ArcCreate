using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Controller contract for RectTransform-based scene objects, exposing size, anchor and pivot channels consumed by Controller.UpdateController when EnableRectModule is set.</summary>
	public interface IRectController : IController
	{
		bool EnableRectModule { get; set; }
	
		ValueChannel RectW { get; set; }
	
		ValueChannel RectH { get; set; }
	
		ValueChannel AnchorMinX { get; set; }
	
		ValueChannel AnchorMinY { get; set; }
	
		ValueChannel AnchorMaxX { get; set; }
	
		ValueChannel AnchorMaxY { get; set; }
	
		ValueChannel PivotX { get; set; }
	
		ValueChannel PivotY { get; set; }
	
		float DefaultRectW { get; }
	
		float DefaultRectH { get; }
	
		Vector2 DefaultAnchorMin { get; }
	
		Vector2 DefaultAnchorMax { get; }
	
		Vector2 DefaultPivot { get; }
	
		/// <summary>Applies the resolved rect state to the RectTransform: anchors, pivot, and explicit width/height.</summary>
		void UpdateRect(float width, float height, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot);
	}
	
}