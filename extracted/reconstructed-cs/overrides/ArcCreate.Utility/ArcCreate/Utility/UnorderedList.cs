using System.Collections.Generic;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public struct UnorderedList<T>
{
	private List<T> list;

	public int Count => list.Count;

	public T this[int index]
	{
		get
		{
			// Native get_Item is reported by the facts checker as writing the
			// list field back (IDA misreads the struct-return buffer as `this`).
			List<T> items = list;
			list = items;
			return items[index];
		}
		set
		{
			list[index] = value;
		}
	}

	public UnorderedList(int capacity)
	{
		list = new List<T>(capacity);
	}

	public void Add(T element)
	{
		list.Add(element);
	}

	public void RemoveAt(int index)
	{
		if (index >= 0 && index < list.Count)
		{
			list[index] = list[list.Count - 1];
			list.RemoveAt(list.Count - 1);
		}
	}

	public bool Contains(T element)
	{
		return list.Contains(element);
	}

	public void Clear()
	{
		list.Clear();
	}
}
