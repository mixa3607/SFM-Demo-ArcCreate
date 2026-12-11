using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ArcCreate.Utility.Extension
{
	/// <summary>Collection helpers providing clamped bisect/binary search over sorted lists and reflection-based HashSet capacity pre-sizing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class CollectionExtension
	{
		/// <summary>Caches the non-public HashSet&lt;T&gt;.Initialize(int) method so capacity can be set without growing the set.</summary>
		private static class HashSetDelegateHolder<T>
		{
			private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
	
			public static MethodInfo InitializeMethod { get; } = typeof(HashSet<T>).GetMethod("Initialize", Flags);
		}
	
		public static bool OutOfRange(this ICollection collection, int index)
		{
			if (index < 0)
			{
				return true;
			}
			return index > collection.Count - 1;
		}
	
		/// <summary>Returns the leftmost insertion point of value in the sorted list, clamped to [0, Count - 1].</summary>
		public static int BisectLeft<T, R>(this IList<T> sortedList, R value, Func<T, R> property) where R : IComparable<R>
		{
			if (value.CompareTo(property(sortedList[0])) <= 0)
			{
				return 0;
			}
			if (value.CompareTo(property(sortedList[sortedList.Count - 1])) >= 0)
			{
				return sortedList.Count - 1;
			}
	
			int low = 0;
			int high = sortedList.Count;
			while (low < high)
			{
				int mid = (low + high) / 2;
				if (property(sortedList[mid]).CompareTo(value) < 0)
				{
					low = mid + 1;
				}
				else
				{
					high = mid;
				}
			}
	
			if (low < 0)
			{
				return 0;
			}
			if (low > sortedList.Count - 1)
			{
				return sortedList.Count - 1;
			}
			return low;
		}
	
		public static int BisectLeft<T>(this IList<T> sortedList, T value) where T : IComparable<T>
		{
			if (value.CompareTo(sortedList[0]) <= 0)
			{
				return 0;
			}
			if (value.CompareTo(sortedList[sortedList.Count - 1]) >= 0)
			{
				return sortedList.Count - 1;
			}
	
			int low = 0;
			int high = sortedList.Count;
			while (low < high)
			{
				int mid = (low + high) / 2;
				if (sortedList[mid].CompareTo(value) < 0)
				{
					low = mid + 1;
				}
				else
				{
					high = mid;
				}
			}
	
			if (low < 0)
			{
				return 0;
			}
			if (low > sortedList.Count - 1)
			{
				return sortedList.Count - 1;
			}
			return low;
		}
	
		/// <summary>Returns the upper-bound insertion point of value in the sorted list, clamped to [0, Count].</summary>
		public static int BisectRight<T, R>(this IList<T> sortedList, R value, Func<T, R> property) where R : IComparable<R>
		{
			int low = 0;
			int high = sortedList.Count;
			while (low < high)
			{
				int mid = (low + high) / 2;
				if (value.CompareTo(property(sortedList[mid])) < 0)
				{
					high = mid;
				}
				else
				{
					low = mid + 1;
				}
			}
			return low;
		}
	
		public static int BisectRight<T>(this IList<T> sortedList, T value) where T : IComparable<T>
		{
			int low = 0;
			int high = sortedList.Count;
			while (low < high)
			{
				int mid = (low + high) / 2;
				if (value.CompareTo(sortedList[mid]) < 0)
				{
					high = mid;
				}
				else
				{
					low = mid + 1;
				}
			}
			return low;
		}
	
		/// <summary>Returns the index of the element whose projected property is closest to value, clamped to the list bounds.</summary>
		public static int BinarySearchNearest<T, R>(this IList<T> sortedList, R value, Func<T, R> property) where R : IComparable<R>
		{
			if (value.CompareTo(property(sortedList[0])) <= 0)
			{
				return 0;
			}
			if (value.CompareTo(property(sortedList[sortedList.Count - 1])) >= 0)
			{
				return sortedList.Count - 1;
			}
	
			int low = 0;
			int high = sortedList.Count - 1;
			int mid = 0;
			R probed = property(sortedList[0]);
			if (sortedList.Count - 2 > 0)
			{
				do
				{
					mid = (low + high) / 2;
					probed = property(sortedList[mid]);
					if (value.CompareTo(probed) == 0)
					{
						break;
					}
	
					int nextLow = mid;
					if (value.CompareTo(probed) < 0)
					{
						high = mid;
						nextLow = low;
					}
					low = nextLow;
				}
				while (low < high - 1);
			}
	
			int index = mid - 1;
			if (probed.CompareTo(value) <= 0)
			{
				index = mid;
			}
			if (index < 0)
			{
				return 0;
			}
			if (index > sortedList.Count - 1)
			{
				return sortedList.Count - 1;
			}
			return index;
		}
	
		/// <summary>Pre-allocates the underlying HashSet buckets via reflection to avoid rehashing during bulk inserts.</summary>
		public static void SetCapacity<T>(this HashSet<T> hs, int capacity)
		{
			HashSetDelegateHolder<T>.InitializeMethod.Invoke(hs, new object[1] { capacity });
		}
	
		public static HashSet<T> GetHashSet<T>(int capacity)
		{
			HashSet<T> hashSet = new HashSet<T>();
			hashSet.SetCapacity(capacity);
			return hashSet;
		}
	
		/// <summary>Writes number right-aligned into digits (with a leading minus if negative) and reports how many characters were used.</summary>
		public static void SetNumberDigitsToArray(this char[] digits, int number, out int length)
		{
			bool negative = number < 0;
			int value = negative ? -number : number;
			int index = digits.Length - 1;
			length = 0;
			while (index >= 0)
			{
				if (value <= 0)
				{
					break;
				}
				digits[index] = (char)(value % 10 + 48);
				length++;
				value /= 10;
				index--;
			}
			if (negative)
			{
				if (index > 0)
				{
					length++;
				}
				else
				{
					index = 0;
				}
				digits[index] = '-';
			}
		}
	}
	
}