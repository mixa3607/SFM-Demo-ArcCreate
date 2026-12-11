namespace ArcCreate.Gameplay.Data
{
	/// <summary>Converts ArcLineType values to and from the lowercase line-type tokens used in chart files.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public static class ArcLineTypeConvert
	{
		/// <summary>Serializes an ArcLineType to its chart token, falling back to "s" (arc/slide) for unknown values.</summary>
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
	
		/// <summary>Parses a chart line-type token into an ArcLineType, falling back to S for unrecognized input.</summary>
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
	
}