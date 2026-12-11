using UnityEngine;

namespace ArcCreate.ChartFormat
{
	/// <summary>Parsed representation of an Aff `camera(...)` event, holding absolute stage translation/rotation and playback metadata consumed by AffChartFileWriter.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawCamera : RawEvent
	{
		/// <summary>Absolute camera position offset serialized as the first three camera() float arguments.</summary>
		public Vector3 Move { get; set; }
	
		/// <summary>Absolute camera rotation in degrees, serialized as the next three camera() float arguments.</summary>
		public Vector3 Rotate { get; set; }
	
		/// <summary>Camera behavior name token from the chart (e.g. "normal"/"inverted"), written verbatim before the duration.</summary>
		public string CameraType { get; set; }
	
		/// <summary>Camera transition length in milliseconds; the parser rejects negative values.</summary>
		public int Duration { get; set; }
	
		public RawCamera()
		{
			Length = -1;
		}
	}
	
}