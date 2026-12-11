namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public static class ArcLineTypeConvert
{
	public static string ToLineTypeString(this ArcLineType type)
	{
		return type switch
		{
			ArcLineType.B => "b", 
			ArcLineType.Si => "si", 
			ArcLineType.So => "so", 
			ArcLineType.SiSi => "sisi", 
			ArcLineType.SiSo => "siso", 
			ArcLineType.SoSi => "sosi", 
			ArcLineType.SoSo => "soso", 
			_ => "s", 
		};
	}

	public static ArcLineType ToArcLineType(this string type)
	{
		return type switch
		{
			"b" => ArcLineType.B, 
			"s" => ArcLineType.S, 
			"si" => ArcLineType.Si, 
			"so" => ArcLineType.So, 
			"sisi" => ArcLineType.SiSi, 
			"siso" => ArcLineType.SiSo, 
			"sosi" => ArcLineType.SoSi, 
			"soso" => ArcLineType.SoSo, 
			_ => ArcLineType.S, 
		};
	}
}
