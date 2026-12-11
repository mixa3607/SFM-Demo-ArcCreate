using UnityEngine;

namespace ArcCreate.Utility.Extension
{
	/// <summary>Screen-space input helpers that rescale the raw mouse position into a fixed reference resolution.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class InputExtension
	{
		/// <summary>Mouse position scaled against a 1920-pixel reference width so UI hit-testing is resolution independent.</summary>
		public static Vector2 ScaledMousePosition
		{
			get
			{
				float scale = 1920f / Screen.width;
				Vector2 mousePosition = Input.mousePosition;
				return new Vector2(scale * mousePosition.x, scale * mousePosition.y);
			}
		}
	
		/// <summary>Mouse position scaled by the width of the supplied reference size, for canvases narrower or wider than 1920.</summary>
		public static Vector2 ScaledMousePositionWithSize(Vector2 size)
		{
			float scale = size.x / Screen.width;
			Vector2 mousePosition = Input.mousePosition;
			return new Vector2(scale * mousePosition.x, scale * mousePosition.y);
		}
	}
	
}