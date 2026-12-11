using System;
using System.Collections.Generic;

namespace ArcCreate.Utility.RangeTree
{
	/// <summary>Struct enumerator that yields, via a shared traversal stack, every value in a RangeTree whose range intersects the query interval [from, to].</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public struct RangeTreeEnumerator<T>
	{
		/// <summary>Shared depth-first traversal stack; because it is static, the enumerator is not thread-safe and only one enumeration should run at a time.</summary>
		private static readonly Stack<RangeTreeNode<T>> Stack;
	
		private readonly RangeTreeNode<T> root;
	
		/// <summary>Inclusive lower bound of the query interval against which ranges are tested.</summary>
		private readonly double from;
	
		/// <summary>Inclusive upper bound of the query interval against which ranges are tested.</summary>
		private readonly double to;
	
		private int index;
	
		public T Current
		{
			get
			{
				RangeTreeNode<T> node = Stack.Peek();
				if (node == null || node.Items == null || index < 0 || index >= node.Items.Count)
				{
					throw new InvalidOperationException();
				}
				return node.Items[index].Value;
			}
		}
	
		public RangeTreeEnumerator(RangeTreeNode<T> root, double from, double to)
		{
			Stack.Clear();
			Stack.Push(root);
			this.from = from;
			this.to = to;
			this.root = root;
			index = -1;
		}
	
		public bool MoveNext()
		{
			if (Stack.Count == 0)
			{
				return false;
			}
			index++;
			RangeTreeNode<T> node = Stack.Peek();
			while (true)
			{
				while (node.Items != null && index < node.Items.Count)
				{
					RangeValuePair<T> rangeEntry = node.Items[index];
					if (rangeEntry.From > to)
					{
						break;
					}
					if (rangeEntry.To >= from)
					{
						if (Stack.Count > 0)
						{
							return true;
						}
						return index < node.Items.Count;
					}
					index++;
				}
				Stack.Pop();
				if (node.LeftNode != null && node.Center > from)
				{
					Stack.Push(node.LeftNode);
				}
				if (node.RightNode != null && to > node.Center)
				{
					Stack.Push(node.RightNode);
				}
				if (Stack.Count == 0)
				{
					return false;
				}
				node = Stack.Peek();
				index = 0;
			}
		}
	
		public void Reset()
		{
			Stack.Clear();
			Stack.Push(root);
			index = -1;
		}
	
		static RangeTreeEnumerator()
		{
			Stack<RangeTreeNode<T>> stack = new Stack<RangeTreeNode<T>>(32);
			Stack = stack;
		}
	}
	
}