using UnityEngine;

namespace ArcCreate.Utility.Extension;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public static class InputExtension
{
	public static Vector2 ScaledMousePosition
	{
		get
		{
			float scale = 1920f / Screen.width;
			Vector2 mousePosition = Input.mousePosition;
			return new Vector2(scale * mousePosition.x, scale * mousePosition.y);
		}
	}

	public static Vector2 ScaledMousePositionWithSize(Vector2 size)
	{
		float scale = size.x / Screen.width;
		Vector2 mousePosition = Input.mousePosition;
		return new Vector2(scale * mousePosition.x, scale * mousePosition.y);
	}
}
