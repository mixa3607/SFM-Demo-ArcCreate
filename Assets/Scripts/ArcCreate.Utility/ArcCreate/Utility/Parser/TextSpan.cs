namespace ArcCreate.Utility.Parser
{
	/// <summary>Pairs a parsed value with the start position and length of the source text it was read from.</summary>
	[Sfm.Reconstruction(Model = "audit-verified/surgical-fix", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
	public struct TextSpan<T>
	{
		public T Value;
	
		/// <summary>Zero-based index in the source string where the parsed token begins.</summary>
		public int StartPos;
	
		/// <summary>Number of characters consumed from the source string for this token.</summary>
		public int Length;
	
		public TextSpan(T value, int startPos, int length)
		{
			Value = value;
			StartPos = startPos;
			Length = length;
		}
	
		public static implicit operator T(TextSpan<T> original)
		{
			return original.Value;
		}
	}
	
}