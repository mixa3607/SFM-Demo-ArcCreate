using System;
using System.Collections.Generic;
using ArcCreate.Utility.Extension;

namespace ArcCreate.Gameplay
{
	/// <summary>Caches a binary-search index into a property-sorted list and reuses it while the queried value stays within the maintained checkpoint bounds.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class CachedBisect<T, R> where R : IComparable<R>
	{
		/// <summary>Property of the element at cachedIndex + 1; queries above it invalidate the cache and force a full re-bisect.</summary>
		private R nextRebisect;
	
		/// <summary>Property of the element at cachedIndex; queries above it advance the cached index by one.</summary>
		private R nextIncrement;
	
		/// <summary>Property of the element at cachedIndex - 1; queries at or below it retreat the cached index by one.</summary>
		private R prevDecrement;
	
		/// <summary>Property of the element at cachedIndex - 2; queries at or below it invalidate the cache and force a full re-bisect.</summary>
		private R prevRebisect;
	
		private int cachedIndex;
	
		private bool nextRebisectAvailable;
	
		private bool nextIncrementAvailable;
	
		private bool prevDecrementAvailable;
	
		private bool prevRebisectAvailable;
	
		/// <summary>When true, the next Bisect call must perform a fresh bisect instead of reusing cachedIndex.</summary>
		private bool hasResetted = true;
	
		private readonly List<T> list;
	
		private int count;
	
		private readonly Func<T, R> property;
	
		private readonly IComparer<T> comparer;
	
		public List<T> List => list;
	
		public CachedBisect(IEnumerable<T> items, Func<T, R> property, IComparer<T> comparer = null)
		{
			this.list = new List<T>(items);
			count = this.list.Count;
			this.property = property;
			this.comparer = comparer;
			if (comparer != null)
			{
				this.list.Sort(comparer);
			}
			else
			{
				this.list.Sort((T left, T right) => this.property(left).CompareTo(this.property(right)));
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
				list.Sort((T left, T right) => property(left).CompareTo(property(right)));
			}
			count = list.Count;
			nextRebisectAvailable = false;
			nextIncrementAvailable = false;
			prevDecrementAvailable = false;
			prevRebisectAvailable = false;
			hasResetted = true;
		}
	
		/// <summary>Returns the index of the closest element whose property is not greater than value, reusing or minimally adjusting the cached index.</summary>
		public int Bisect(R value)
		{
			int resultIndex;
			if (!hasResetted
				&& (!prevRebisectAvailable || value.CompareTo(prevRebisect) > 0)
				&& (!nextRebisectAvailable || value.CompareTo(nextRebisect) < 0))
			{
				resultIndex = cachedIndex;
			}
			else
			{
				hasResetted = false;
				int bisectIndex = list.BisectLeft(value, property);
				if (bisectIndex < 0)
				{
					cachedIndex = 0;
				}
				else
				{
					cachedIndex = ((bisectIndex >= count - 1) ? (count - 1) : bisectIndex);
				}
				RecalculateCheckpoints();
				resultIndex = cachedIndex;
			}
			if (nextIncrementAvailable && value.CompareTo(nextIncrement) > 0)
			{
				int nextIndex = cachedIndex + 1;
				cachedIndex = ((nextIndex >= count - 1) ? (count - 1) : nextIndex);
			}
			if (prevDecrementAvailable && value.CompareTo(prevDecrement) <= 0)
			{
				int previousIndex = cachedIndex - 1;
				cachedIndex = ((previousIndex <= 0) ? 0 : previousIndex);
			}
			if (resultIndex != cachedIndex)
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
	
}