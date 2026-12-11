using System.Collections.Generic;

namespace ArcCreate.Utility.RangeTree
{
	/// <summary>Node of an interval tree that stores items overlapping its Center and partitions the rest into LeftNode/RightNode by range.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class RangeTreeNode<T> : IComparer<RangeValuePair<T>>
	{
		/// <summary>Split point derived from the items' range midpoints; left items end before it, right items start after it.</summary>
		public double Center { get; private set; }
	
		public RangeTreeNode<T> LeftNode { get; private set; }
	
		public RangeTreeNode<T> RightNode { get; private set; }
	
		public List<RangeValuePair<T>> Items { get; private set; }
	
		public RangeTreeNode()
		{
			Center = 0.0;
			LeftNode = null;
			RightNode = null;
			Items = null;
		}
	
		public RangeTreeNode(RangeValuePair<T> pair)
		{
			LeftNode = null;
			RightNode = null;
			Center = (pair.To + pair.From) * 0.5;
			Items = new List<RangeValuePair<T>> { pair };
		}
	
		/// <summary>Builds the subtree and, when no item straddles Center, collapses all remaining items into this node as a leaf.</summary>
		public RangeTreeNode(UnorderedList<RangeValuePair<T>> items)
		{
			int count = items.Count;
			double center = 0.0;
			for (int i = 0; i < count; i++)
			{
				RangeValuePair<T> pair = items[i];
				center = center + pair.From / (2 * count);
				center = center + pair.To / (2 * count);
			}
			Center = center;
			Items = new List<RangeValuePair<T>>();
			UnorderedList<RangeValuePair<T>> leftItems = new UnorderedList<RangeValuePair<T>>(0);
			UnorderedList<RangeValuePair<T>> rightItems = new UnorderedList<RangeValuePair<T>>(0);
			for (int j = 0; j < items.Count; j++)
			{
				RangeValuePair<T> pair = items[j];
				if (Center > pair.To)
				{
					leftItems.Add(pair);
				}
				else if (pair.From > Center)
				{
					rightItems.Add(pair);
				}
				else
				{
					Items.Add(pair);
				}
			}
			if (Items.Count == 0)
			{
				for (int k = 0; k < items.Count; k++)
				{
					Items.Add(items[k]);
				}
				Items.Sort(this);
			}
			else
			{
				Items.Sort(this);
				if (leftItems.Count > 0)
				{
					LeftNode = new RangeTreeNode<T>(leftItems);
				}
				if (rightItems.Count > 0)
				{
					RightNode = new RangeTreeNode<T>(rightItems);
				}
			}
		}
	
		public void Add(RangeValuePair<T> node)
		{
			if (Center > node.To)
			{
				if (LeftNode != null)
				{
					LeftNode.Add(node);
				}
				else
				{
					LeftNode = new RangeTreeNode<T>(node);
				}
			}
			else if (node.From > Center)
			{
				if (RightNode != null)
				{
					RightNode.Add(node);
				}
				else
				{
					RightNode = new RangeTreeNode<T>(node);
				}
			}
			else
			{
				Items.Add(node);
				Items.Sort(this);
			}
		}
	
		public bool Remove(RangeValuePair<T> node)
		{
			if (Center > node.To && LeftNode != null)
			{
				LeftNode.Remove(node);
				return true;
			}
			if (node.From > Center && RightNode != null)
			{
				RightNode.Remove(node);
				return true;
			}
			return Items.Remove(node);
		}
	
		/// <summary>Orders items by From and breaks ties by To so the node's Items list stays sorted.</summary>
		int IComparer<RangeValuePair<T>>.Compare(RangeValuePair<T> x, RangeValuePair<T> y)
		{
			int fromComparison = x.From.CompareTo(y.From);
			if (fromComparison == 0)
			{
				fromComparison = x.To.CompareTo(y.To);
			}
			return fromComparison;
		}
	}
	
}