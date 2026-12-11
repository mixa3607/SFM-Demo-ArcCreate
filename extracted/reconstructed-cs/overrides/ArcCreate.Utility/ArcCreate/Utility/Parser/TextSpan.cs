namespace ArcCreate.Utility.Parser;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public struct TextSpan<T>
{
	public T Value;

	public int StartPos;

	public int Length;

	public TextSpan(T value, int startPos, int length)
	{
		Value = value;
		StartPos = startPos;
		Length = length;
	}

	public static T op_Implicit(TextSpan<T> original)
	{
		return original.Value;
	}
}
