namespace ArcCreate.Utility.LRUCache
{
	/// <summary>Key/value entry stored as a node in LRUCache's recency-ordered linked list.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class LRUCacheItem<K, V>
	{
		public K Key { get; set; }
	
		public V Value { get; set; }
	
		/// <summary>Creates an entry pairing the cache key with its cached value.</summary>
		public LRUCacheItem(K k, V initialValue)
		{
			Key = k;
			Value = initialValue;
		}
	}
	
}