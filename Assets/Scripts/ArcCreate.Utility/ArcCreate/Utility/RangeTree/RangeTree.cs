using System;

namespace ArcCreate.Utility.RangeTree
{
	/// <summary>Interval tree over double ranges that stores values and answers overlap queries through its [from, to] indexer.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class RangeTree<T>
	{
		/// <summary>Root of the internal interval tree used by the indexer; rebuilt from the flat item list by Rebuild.</summary>
		private RangeTreeNode<T> root;
	
		/// <summary>Flat list of every stored range, backing Count, Items, and the source of truth for Rebuild.</summary>
		private UnorderedList<RangeValuePair<T>> items = new UnorderedList<RangeValuePair<T>>(0);
	
		public int Count => items.Count;
	
		public UnorderedList<RangeValuePair<T>> Items => items;
	
		public RangeTreeEnumerator<T> this[double from, double to] => new RangeTreeEnumerator<T>(root, from, to);
	
		public RangeTree()
		{
			Clear();
		}
	
		/// <summary>Adds a range to the flat list only; the query tree stays stale until Rebuild is called.</summary>
		public void AddSilent(double from, double to, T value)
		{
			if (from > to)
			{
				throw new ArgumentOutOfRangeException("from cannot be larger than to");
			}
			items.Add(new RangeValuePair<T>(from, to, value));
		}
	
		/// <summary>Adds a range to both the flat list and the live interval tree so queries see it immediately.</summary>
		public void Add(double from, double to, T value)
		{
			if (from > to)
			{
				throw new ArgumentOutOfRangeException("from cannot be larger than to");
			}
			RangeValuePair<T> node = new RangeValuePair<T>(from, to, value);
			items.Add(node);
			root.Add(node);
		}
	
		public void Clear()
		{
			root = new RangeTreeNode<T>();
			items = new UnorderedList<RangeValuePair<T>>(0);
		}
	
		/// <summary>Reconstructs the interval tree from all ranges currently held in the flat list.</summary>
		public void Rebuild()
		{
			if (items.Count <= 0)
			{
				root = new RangeTreeNode<T>();
			}
			else
			{
				root = new RangeTreeNode<T>(items);
			}
		}
	
		/// <summary>Removes the range at the given flat-list index from both the list and the interval tree.</summary>
		public void RemoveAt(int index)
		{
			RangeValuePair<T> node = items[index];
			items.RemoveAt(index);
			root.Remove(node);
		}
	}
	
}