using System;
using System.Collections.Generic;
using ArcCreate.Utility.Extension;

namespace ArcCreate.Gameplay
{
	/// <summary>Binary search over a list kept sorted by a projected property, caching the last index and neighbor checkpoints so repeated nearby queries avoid a full binary search.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class CachedBinarySearch<T, R> where R : IComparable<R>
	{
		/// <summary>Projected value at cachedIndex + 2; a query at or above it falls outside the cached window and forces a fresh binary search.</summary>
		private R nextRebisect;
	
		/// <summary>Projected value at cachedIndex + 1; a query at or above it advances the cached index by one.</summary>
		private R nextIncrement;
	
		/// <summary>Projected value at cachedIndex; a query below it moves the cached index back by one.</summary>
		private R prevDecrement;
	
		/// <summary>Projected value at cachedIndex - 1; a query above it falls outside the cached window and forces a fresh binary search.</summary>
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
	
		public CachedBinarySearch(IEnumerable<T> sourceList, Func<T, R> property, IComparer<T> comparer = null)
		{
			this.list = new List<T>(sourceList);
			count = this.list.Count;
			this.property = property;
			this.comparer = comparer;
			Sort();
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
			Reset();
		}
	
		/// <summary>Returns the index of the nearest element to value, reusing the cached index when value stays inside the current checkpoint window.</summary>
		public int Search(R value)
		{
			int previousIndex;
			if (!hasResetted
				&& (!prevRebisectAvailable || value.CompareTo(prevRebisect) > 0)
				&& (!nextRebisectAvailable || value.CompareTo(nextRebisect) < 0))
			{
				previousIndex = cachedIndex;
			}
			else
			{
				hasResetted = false;
				int found = list.BinarySearchNearest(value, property);
				cachedIndex = found < 0 ? 0 : Math.Min(found, count - 1);
				RecalculateCheckpoints();
				previousIndex = cachedIndex;
			}
			if (nextIncrementAvailable && value.CompareTo(nextIncrement) >= 0)
			{
				cachedIndex = Math.Min(cachedIndex + 1, count - 1);
			}
			if (prevDecrementAvailable && value.CompareTo(prevDecrement) < 0)
			{
				cachedIndex = Math.Max(cachedIndex - 1, 0);
			}
			if (previousIndex != cachedIndex)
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
			if (cachedIndex >= 0)
			{
				prevDecrement = property(list[cachedIndex]);
				prevDecrementAvailable = true;
			}
			else
			{
				prevDecrementAvailable = false;
			}
			if (cachedIndex >= 1)
			{
				prevRebisect = property(list[cachedIndex - 1]);
				prevRebisectAvailable = true;
			}
			else
			{
				prevRebisectAvailable = false;
			}
			if (cachedIndex < count - 1)
			{
				nextIncrement = property(list[cachedIndex + 1]);
				nextIncrementAvailable = true;
			}
			else
			{
				nextIncrementAvailable = false;
			}
			if (cachedIndex < count - 2)
			{
				nextRebisect = property(list[cachedIndex + 2]);
				nextRebisectAvailable = true;
			}
			else
			{
				nextRebisectAvailable = false;
			}
		}
	}
	
}