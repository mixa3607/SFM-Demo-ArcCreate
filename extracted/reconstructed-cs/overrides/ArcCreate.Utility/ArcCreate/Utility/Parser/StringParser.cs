using System;

namespace ArcCreate.Utility.Parser;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class StringParser
{
	private readonly string str;

	private int pos;

	public char Current => str[pos];

	public int Pos => pos;

	public bool HasEnded => pos >= str.Length;

	public StringParser(string str)
	{
		this.str = str;
	}

	public void Skip(int length)
	{
		pos += length;
	}

	public Result<TextSpan<float>, ParsingError> ReadFloat(string terminator = null)
	{
		if (ReadString(terminator).TryUnwrap(out var value, out var error))
		{
			if (Evaluator.TryFloat(value.Value, out var result))
			{
				return new TextSpan<float>(result, value.StartPos, value.Length);
			}
			return new ParsingError(value.Value, value.StartPos, value.Length, ParsingError.Kind.InvalidConversionToFloat);
		}
		return error;
	}

	public Result<TextSpan<int>, ParsingError> ReadInt(string terminator = null)
	{
		if (ReadString(terminator).TryUnwrap(out var value, out var error))
		{
			if (Evaluator.TryInt(value.Value, out var result))
			{
				return new TextSpan<int>(result, value.StartPos, value.Length);
			}
			return new ParsingError(value.Value, value.StartPos, value.Length, ParsingError.Kind.InvalidConversionToInt);
		}
		return error;
	}

	public Result<TextSpan<bool>, ParsingError> ReadBool(string terminator = null)
	{
		if (ReadString(terminator).TryUnwrap(out var value, out var error))
		{
			if (bool.TryParse(value.Value, out var result))
			{
				return new TextSpan<bool>(result, value.StartPos, value.Length);
			}
			return new ParsingError(value.Value, value.StartPos, value.Length, ParsingError.Kind.InvalidConversionToBool);
		}
		return error;
	}

	public Result<TextSpan<string>, ParsingError> ReadString(string terminator = null)
	{
		int start = pos;
		int index = ((terminator != null) ? str.IndexOf(terminator, start) : str.Length);
		if (index != -1)
		{
			string text = str.Substring(start, index - start);
			TextSpan<string> span = new TextSpan<string>(text, start, text.Length);
			pos = index + 1;
			return span;
		}
		return new ParsingError(terminator, start, str.Length - start, ParsingError.Kind.CharacterNotFound);
	}

	public bool PeekTerminator(string terminator)
	{
		return str.IndexOf(terminator, pos, StringComparison.InvariantCulture) != -1;
	}
}
