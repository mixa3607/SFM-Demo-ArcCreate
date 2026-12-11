using System;

namespace ArcCreate.Utility.RangeTree;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class RangeTree<T>
{
	private RangeTreeNode<T> root;

	private UnorderedList<RangeValuePair<T>> items = new UnorderedList<RangeValuePair<T>>(0);

	public int Count => items.Count;

	public UnorderedList<RangeValuePair<T>> Items => items;

	public RangeTreeEnumerator<T> this[double from, double to] => new RangeTreeEnumerator<T>(root, from, to);

	public RangeTree()
	{
		Clear();
	}

	public void AddSilent(double from, double to, T value)
	{
		if (from > to)
		{
			throw new ArgumentOutOfRangeException("from cannot be larger than to");
		}
		items.Add(new RangeValuePair<T>(from, to, value));
	}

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

	public void RemoveAt(int index)
	{
		RangeValuePair<T> node = items[index];
		items.RemoveAt(index);
		root.Remove(node);
	}
}
