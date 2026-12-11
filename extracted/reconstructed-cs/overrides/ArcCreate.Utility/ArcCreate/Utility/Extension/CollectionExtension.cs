using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ArcCreate.Utility.Extension;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public static class CollectionExtension
{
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

	public static int BisectLeft<T, R>(this IList<T> list, R value, Func<T, R> property) where R : IComparable<R>
	{
		if (value.CompareTo(property(list[0])) <= 0)
		{
			return 0;
		}
		if (value.CompareTo(property(list[list.Count - 1])) >= 0)
		{
			return list.Count - 1;
		}

		int low = 0;
		int high = list.Count;
		while (low < high)
		{
			int mid = (low + high) / 2;
			if (property(list[mid]).CompareTo(value) < 0)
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
		if (low > list.Count - 1)
		{
			return list.Count - 1;
		}
		return low;
	}

	public static int BisectLeft<T>(this IList<T> list, T value) where T : IComparable<T>
	{
		if (value.CompareTo(list[0]) <= 0)
		{
			return 0;
		}
		if (value.CompareTo(list[list.Count - 1]) >= 0)
		{
			return list.Count - 1;
		}

		int low = 0;
		int high = list.Count;
		while (low < high)
		{
			int mid = (low + high) / 2;
			if (list[mid].CompareTo(value) < 0)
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
		if (low > list.Count - 1)
		{
			return list.Count - 1;
		}
		return low;
	}

	public static int BisectRight<T, R>(this IList<T> list, R value, Func<T, R> property) where R : IComparable<R>
	{
		int low = 0;
		int high = list.Count;
		while (low < high)
		{
			int mid = (low + high) / 2;
			if (value.CompareTo(property(list[mid])) < 0)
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

	public static int BisectRight<T>(this IList<T> list, T value) where T : IComparable<T>
	{
		int low = 0;
		int high = list.Count;
		while (low < high)
		{
			int mid = (low + high) / 2;
			if (value.CompareTo(list[mid]) < 0)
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

	public static int BinarySearchNearest<T, R>(this IList<T> list, R value, Func<T, R> property) where R : IComparable<R>
	{
		if (value.CompareTo(property(list[0])) <= 0)
		{
			return 0;
		}
		if (value.CompareTo(property(list[list.Count - 1])) >= 0)
		{
			return list.Count - 1;
		}

		int low = 0;
		int high = list.Count - 1;
		int mid = 0;
		R probed = property(list[0]);
		if (list.Count - 2 > 0)
		{
			do
			{
				mid = (low + high) / 2;
				probed = property(list[mid]);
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
		if (index > list.Count - 1)
		{
			return list.Count - 1;
		}
		return index;
	}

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

	public static void SetNumberDigitsToArray(this char[] array, int number, out int length)
	{
		bool negative = number < 0;
		int value = negative ? -number : number;
		int index = array.Length - 1;
		length = 0;
		while (index >= 0)
		{
			if (value <= 0)
			{
				break;
			}
			array[index] = (char)(value % 10 + 48);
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
			array[index] = '-';
		}
	}
}
