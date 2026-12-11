using UnityEngine;

namespace ArcCreate.Utility.Extension
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public static class CameraExtension
	{
		public static Ray ScreenPointToRay(this Camera camera)
		{
			Vector3 mousePosition = Input.mousePosition;
			Vector3 pos = mousePosition;
			pos.z = mousePosition.z;
			Ray ray = camera.ScreenPointToRay(pos);
			return ray;
		}
	}
	
}