using UnityEngine;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
public class RawCamera : RawEvent
{
	public Vector3 Move { get; set; }

	public Vector3 Rotate { get; set; }

	public string CameraType { get; set; }

	public int Duration { get; set; }

	public RawCamera()
	{
		Length = -1;
	}
}
