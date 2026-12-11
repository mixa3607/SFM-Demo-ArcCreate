namespace ArcCreate.Utility.Parser;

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

	public string Cause { get; private set; }

	public int StartCharPos { get; private set; }

	public int Length { get; private set; }

	public Kind ErrorKind { get; private set; }

	public override string Message
	{
		get
		{
			string key = string.Format("Parsing.Exception.{0}", ErrorKind);
			object[] array = new object[1];
			array[0] = Cause;
			return I18n.S(key, array);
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
