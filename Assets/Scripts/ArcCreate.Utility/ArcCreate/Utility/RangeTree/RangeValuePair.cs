using System;
using System.Collections.Generic;

namespace ArcCreate.Utility.RangeTree
{
	/// <summary>Immutable value range [From, To] carrying a Value, used as the item type stored and ordered by RangeTreeNode and RangeTree.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public readonly struct RangeValuePair<T> : IEquatable<RangeValuePair<T>>
	{
		public double From { get; }
	
		public double To { get; }
	
		public T Value { get; }
	
		public RangeValuePair(double from, double to, T value)
		{
			From = from;
			To = to;
			Value = value;
		}
	
		public static bool operator ==(RangeValuePair<T> left, RangeValuePair<T> right)
		{
			return left.Equals(right);
		}
	
		public static bool operator !=(RangeValuePair<T> left, RangeValuePair<T> right)
		{
			return !(left == right);
		}
	
		public override string ToString()
		{
			return string.Format("[{0} - {1}] {2}", From, To, Value);
		}
	
		public override int GetHashCode()
		{
			unchecked
			{
				int hash = 23;
				hash = hash * 37 + From.GetHashCode();
				hash = hash * 37 + To.GetHashCode();
				if (Value != null)
				{
					hash = hash * 37 + Value.GetHashCode();
				}
				return hash;
			}
		}
	
		public bool Equals(RangeValuePair<T> other)
		{
			if (EqualityComparer<double>.Default.Equals(From, other.From)
				&& EqualityComparer<double>.Default.Equals(To, other.To))
			{
				return EqualityComparer<T>.Default.Equals(Value, other.Value);
			}
			return false;
		}
	
		/// <summary>Returns false for instances of a different generic instantiation, otherwise delegates to the strongly typed Equals.</summary>
		public override bool Equals(object otherObject)
		{
			if (otherObject is RangeValuePair<T> other)
			{
				return Equals(other);
			}
			return false;
		}
	}
	
}