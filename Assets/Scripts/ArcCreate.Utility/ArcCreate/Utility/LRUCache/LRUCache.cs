using System;
using System.Collections.Generic;

namespace ArcCreate.Utility.LRUCache
{
	/// <summary>Bounded key-value cache that evicts the least recently used entry when the entry count exceeds its capacity.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 2)]
	public class LRUCache<K, V>
	{
		/// <summary>Maximum number of entries retained before the least recently used one is evicted.</summary>
		private readonly int capacity;
	
		/// <summary>Optional callback invoked with the evicted value whenever an entry leaves the cache.</summary>
		private readonly Action<V> onRemove;
	
		private readonly Dictionary<K, LinkedListNode<LRUCacheItem<K, V>>> cacheMap = new Dictionary<K, LinkedListNode<LRUCacheItem<K, V>>>();
	
		private readonly LinkedList<LRUCacheItem<K, V>> lruList = new LinkedList<LRUCacheItem<K, V>>();
	
		public LRUCache(int capacity, Action<V> onRemove = null)
		{
			this.capacity = capacity;
			this.onRemove = onRemove;
		}
	
		/// <summary>Returns the cached value for key and marks it most recently used, or default when the key is absent.</summary>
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
	
		/// <summary>Inserts a new key-value pair, evicting the least recently used entry first when at capacity; re-adding an existing key throws.</summary>
		public void Add(K key, V value)
		{
			if (cacheMap.Count >= capacity)
			{
				if (lruList.First == null)
				{
					throw new InvalidOperationException("The LinkedList is empty.");
				}
				RemoveFirst();
			}
			LRUCacheItem<K, V> lRUCacheItem = new LRUCacheItem<K, V>(key, value);
			LinkedListNode<LRUCacheItem<K, V>> linkedListNode = new LinkedListNode<LRUCacheItem<K, V>>(lRUCacheItem);
			lruList.AddLast(linkedListNode);
			cacheMap.Add(key, linkedListNode);
		}
	
		/// <summary>Evicts the least recently used entry and notifies the onRemove callback with its value.</summary>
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
	
}