using UnityEngine;

namespace ArcCreate.Utility.Extension
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public static class LineRendererExtension
	{
		public static void DrawLine(this LineRenderer line, Vector3 from, Vector3 to)
		{
			line.positionCount = 2;
			line.SetPosition(0, from);
			line.SetPosition(1, to);
		}
	}
	
}