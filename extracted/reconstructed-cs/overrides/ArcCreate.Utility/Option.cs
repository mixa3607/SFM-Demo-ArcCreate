using System;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public readonly struct Option<T>
{
	public readonly bool HasValue;

	public readonly T Value;

	private Option(T value, bool hasValue)
	{
		Value = value;
		HasValue = hasValue;
	}

	public static Option<T> op_Implicit(T value)
	{
		return Some(value);
	}

	public static Option<T> Some(T value)
	{
		return new Option<T>(value, hasValue: true);
	}

	public static Option<T> None()
	{
		return default(Option<T>);
	}

	public T Or(T alternate)
	{
		if (HasValue)
		{
			return Value;
		}
		return alternate;
	}

	public Option<R> Map<R>(Func<T, R> mapper)
	{
		if (HasValue)
		{
			return Option<R>.Some(mapper(Value));
		}
		return Option<R>.None();
	}
}
