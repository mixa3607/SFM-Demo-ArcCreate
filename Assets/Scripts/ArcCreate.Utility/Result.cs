using System;

[Sfm.Reconstruction(Model = "audit-verified/surgical-fix", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 2)]
public readonly struct Result<T, E> where E : class
{
	public readonly T Value;

	public readonly E Error;

	public bool IsOk => Error == null;

	public bool IsError => Error != null;

	private Result(T value, E error)
	{
		Value = value;
		Error = error;
	}

	public static implicit operator Result<T, E>(T value)
	{
		return new Result<T, E>(value, null);
	}

	public static implicit operator Result<T, E>(E error)
	{
		return new Result<T, E>(default(T), error);
	}

	public static Result<T, E> Ok(T value)
	{
		return new Result<T, E>(value, null);
	}

	public static Result<T, E> Err(E error)
	{
		return new Result<T, E>(default(T), error);
	}

	/// <summary>Returns Value on success, otherwise the mapped handler result, or default(T) when no handler is supplied.</summary>
	public T UnwrapOrElse(Func<E, T> errorHandler)
	{
		Result<T, E> result;
		if (IsOk)
		{
			result = this;
		}
		else if (errorHandler == null)
		{
			result = new Result<T, E>(default(T), null);
		}
		else
		{
			result = new Result<T, E>(errorHandler(Error), null);
		}
		return result.Value;
	}

	public bool TryUnwrap(out T value, out E error)
	{
		value = Value;
		error = Error;
		return IsOk;
	}

	/// <summary>Transforms Value on success, preserving Error unchanged; a null mapper leaves the value untouched.</summary>
	public Result<T, E> Map(Func<T, T> mapper)
	{
		if (IsError)
		{
			return new Result<T, E>(default(T), Error);
		}
		if (mapper == null)
		{
			return new Result<T, E>(Value, null);
		}
		return new Result<T, E>(mapper(Value), null);
	}
}

public readonly struct Result<E> where E : class
{
	public readonly E Error;

	public bool IsOk => Error == null;

	public bool IsError => Error != null;

	private Result(E error)
	{
		Error = error;
	}

	public static implicit operator Result<E>(E error)
	{
		return new Result<E>(error);
	}

	public static Result<E> Ok()
	{
		return default(Result<E>);
	}

	public static Result<E> Err(E error)
	{
		return new Result<E>(error);
	}
}
