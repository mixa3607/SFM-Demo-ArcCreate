namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public static class CameraTypeConvert
{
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
