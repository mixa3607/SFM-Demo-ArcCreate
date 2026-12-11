namespace ArcCreate.Gameplay.Data
{
	/// <summary>Converts CameraType enum values to and from their lower-case chart-script string tokens.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public static class CameraTypeConvert
	{
		/// <summary>Maps a CameraType to its chart token ("l", "qi", "qo", "s"), falling back to "reset" for any other value.</summary>
		public static string ToCameraString(this CameraType type)
		{
			switch (type)
			{
			case CameraType.L:
				return "l";
			case CameraType.Qi:
				return "qi";
			case CameraType.Qo:
				return "qo";
			case CameraType.S:
				return "s";
			default:
				return "reset";
			}
		}
	
		/// <summary>Parses a chart token into a CameraType, treating an unrecognized token as S when it is "s" and Reset otherwise.</summary>
		public static CameraType ToCameraType(this string type)
		{
			switch (type)
			{
			case "l":
				return CameraType.L;
			case "reset":
				return CameraType.Reset;
			case "qi":
				return CameraType.Qi;
			case "qo":
				return CameraType.Qo;
			default:
			{
				bool isS = type == "s";
				return (CameraType)((isS ? 1 : 0) + 3);
			}
			}
		}
	}
	
}