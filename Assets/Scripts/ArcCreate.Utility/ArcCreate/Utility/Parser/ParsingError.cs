namespace ArcCreate.Utility.Parser
{
	/// <summary>Error produced by StringParser when a token cannot be read or converted, carrying the failing span and localized message key.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class ParsingError : Error
	{
		public enum Kind
		{
			CharacterNotFound,
			InvalidConversionToInt,
			InvalidConversionToBool,
			InvalidConversionToFloat
		}
	
		/// <summary>The offending string or terminator that failed to parse.</summary>
		public string Cause { get; private set; }
	
		/// <summary>Zero-based character index in the source string where the failing span begins.</summary>
		public int StartCharPos { get; private set; }
	
		public int Length { get; private set; }
	
		public Kind ErrorKind { get; private set; }
	
		public override string Message
		{
			get
			{
				string key = string.Format("Parsing.Exception.{0}", ErrorKind);
				object[] formatArgs = new object[1];
				formatArgs[0] = Cause;
				return I18n.S(key, formatArgs);
			}
		}
	
		public ParsingError(string cause, int startCharPos, int length, Kind kind)
		{
			ErrorKind = kind;
			Cause = cause;
			StartCharPos = startCharPos;
			Length = length;
		}
	}
	
}