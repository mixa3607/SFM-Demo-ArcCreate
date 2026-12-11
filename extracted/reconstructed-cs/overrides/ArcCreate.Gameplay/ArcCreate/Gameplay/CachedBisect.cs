using System;
using System.Collections.Generic;
using ArcCreate.Utility.Extension;

namespace ArcCreate.Gameplay;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class CachedBisect<T, R> where R : IComparable<R>
{
	private R nextRebisect;

	private R nextIncrement;

	private R prevDecrement;

	private R prevRebisect;

	private int cachedIndex;

	private bool nextRebisectAvailable;

	private bool nextIncrementAvailable;

	private bool prevDecrementAvailable;

	private bool prevRebisectAvailable;

	private bool hasResetted = true;

	private readonly List<T> list;

	private int count;

	private readonly Func<T, R> property;

	private readonly IComparer<T> comparer;

	public List<T> List => list;

	public CachedBisect(IEnumerable<T> list, Func<T, R> property, IComparer<T> comparer = null)
	{
		this.list = new List<T>(list);
		count = this.list.Count;
		this.property = property;
		this.comparer = comparer;
		if (comparer != null)
		{
			this.list.Sort(comparer);
		}
		else
		{
			this.list.Sort((T a, T b) => this.property(a).CompareTo(this.property(b)));
		}
		count = this.list.Count;
		nextRebisectAvailable = false;
		nextIncrementAvailable = false;
		prevDecrementAvailable = false;
		prevRebisectAvailable = false;
		hasResetted = true;
	}

	public void Sort()
	{
		if (comparer != null)
		{
			list.Sort(comparer);
		}
		else
		{
			list.Sort((T a, T b) => property(a).CompareTo(property(b)));
		}
		count = list.Count;
		nextRebisectAvailable = false;
		nextIncrementAvailable = false;
		prevDecrementAvailable = false;
		prevRebisectAvailable = false;
		hasResetted = true;
	}

	public int Bisect(R value)
	{
		int num;
		if (!hasResetted
			&& (!prevRebisectAvailable || value.CompareTo(prevRebisect) > 0)
			&& (!nextRebisectAvailable || value.CompareTo(nextRebisect) < 0))
		{
			num = cachedIndex;
		}
		else
		{
			hasResetted = false;
			int num2 = list.BisectLeft(value, property);
			if (num2 < 0)
			{
				cachedIndex = 0;
			}
			else
			{
				cachedIndex = ((num2 >= count - 1) ? (count - 1) : num2);
			}
			RecalculateCheckpoints();
			num = cachedIndex;
		}
		if (nextIncrementAvailable && value.CompareTo(nextIncrement) > 0)
		{
			int num3 = cachedIndex + 1;
			cachedIndex = ((num3 >= count - 1) ? (count - 1) : num3);
		}
		if (prevDecrementAvailable && value.CompareTo(prevDecrement) <= 0)
		{
			int num4 = cachedIndex - 1;
			cachedIndex = ((num4 <= 0) ? 0 : num4);
		}
		if (num != cachedIndex)
		{
			RecalculateCheckpoints();
		}
		return cachedIndex;
	}

	public void Reset()
	{
		nextRebisectAvailable = false;
		nextIncrementAvailable = false;
		prevDecrementAvailable = false;
		prevRebisectAvailable = false;
		hasResetted = true;
	}

	private void RecalculateCheckpoints()
	{
		if (cachedIndex >= 1)
		{
			prevDecrement = property(list[cachedIndex - 1]);
			prevDecrementAvailable = true;
		}
		else
		{
			prevDecrementAvailable = false;
		}
		if (cachedIndex >= 2)
		{
			prevRebisect = property(list[cachedIndex - 2]);
			prevRebisectAvailable = true;
		}
		else
		{
			prevRebisectAvailable = false;
		}
		if (cachedIndex < count)
		{
			nextIncrement = property(list[cachedIndex]);
			nextIncrementAvailable = true;
		}
		else
		{
			nextIncrementAvailable = false;
		}
		if (cachedIndex >= count - 1)
		{
			nextRebisectAvailable = false;
			return;
		}
		nextRebisect = property(list[cachedIndex + 1]);
		nextRebisectAvailable = true;
	}
}
