using System;
using System.Collections.Generic;

namespace ArcCreate.Utility.LRUCache;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 2)]
public class LRUCache<K, V>
{
	private readonly int capacity;

	private readonly Action<V> onRemove;

	private readonly Dictionary<K, LinkedListNode<LRUCacheItem<K, V>>> cacheMap = new Dictionary<K, LinkedListNode<LRUCacheItem<K, V>>>();

	private readonly LinkedList<LRUCacheItem<K, V>> lruList = new LinkedList<LRUCacheItem<K, V>>();

	public LRUCache(int capacity, Action<V> onRemove = null)
	{
		this.capacity = capacity;
		this.onRemove = onRemove;
	}

	public V Get(K key)
	{
		if (!cacheMap.TryGetValue(key, out var node))
		{
			return default(V);
		}
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		V result = node.Value.Value;
		try
		{
			lruList.Remove(node);
		}
		catch (InvalidOperationException)
		{
			throw new InvalidOperationException("The LinkedList node does not belong to current LinkedList.");
		}
		try
		{
			lruList.AddLast(node);
		}
		catch (InvalidOperationException)
		{
			throw new InvalidOperationException("The LinkedList node already belongs to a LinkedList.");
		}
		return result;
	}

	public void Add(K key, V val)
	{
		if (cacheMap.Count >= capacity)
		{
			if (lruList.First == null)
			{
				throw new InvalidOperationException("The LinkedList is empty.");
			}
			RemoveFirst();
		}
		LRUCacheItem<K, V> lRUCacheItem = new LRUCacheItem<K, V>(key, val);
		LinkedListNode<LRUCacheItem<K, V>> linkedListNode = new LinkedListNode<LRUCacheItem<K, V>>(lRUCacheItem);
		lruList.AddLast(linkedListNode);
		cacheMap.Add(key, linkedListNode);
	}

	private void RemoveFirst()
	{
		LinkedListNode<LRUCacheItem<K, V>> first = lruList.First;
		if (first == null)
		{
			throw new InvalidOperationException("The LinkedList is empty.");
		}
		lruList.RemoveFirst();
		cacheMap.Remove(first.Value.Key);
		if (onRemove != null)
		{
			onRemove(first.Value.Value);
		}
	}
}
