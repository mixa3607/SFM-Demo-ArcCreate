namespace ArcCreate.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-33-58-899Z-dc02f354", Notes = 0)]
public static class ClearResultUtility
{
	public static string GetText(this Grade grade)
	{
		return grade switch
		{
			Grade.EX => "EX", 
			Grade.EXPlus => "EX+", 
			Grade.A => "A", 
			Grade.AA => "AA", 
			Grade.C => "C", 
			Grade.B => "B", 
			_ => "D", 
		};
	}
}
