using System;

/// <summary>Optional-value container whose absence is represented by default(Option&lt;T&gt;); used by ThemeGroup to hold an optional theme override.</summary>
[Sfm.Reconstruction(Model = "audit-verified/surgical-fix", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public readonly struct Option<T>
{
	/// <summary>False for None(), which is the default-initialized struct.</summary>
	public readonly bool HasValue;

	public readonly T Value;

	private Option(T value, bool hasValue)
	{
		Value = value;
		HasValue = hasValue;
	}

	public static implicit operator Option<T>(T value)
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

	/// <summary>Projects the contained value through mapper, propagating None when HasValue is false.</summary>
	public Option<R> Map<R>(Func<T, R> mapper)
	{
		if (HasValue)
		{
			return Option<R>.Some(mapper(Value));
		}
		return Option<R>.None();
	}
}
