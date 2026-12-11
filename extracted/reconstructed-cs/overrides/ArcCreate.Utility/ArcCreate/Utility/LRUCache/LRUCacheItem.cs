namespace ArcCreate.Utility.LRUCache;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public class LRUCacheItem<K, V>
{
	public K Key { get; set; }

	public V Value { get; set; }

	public LRUCacheItem(K k, V v)
	{
		Key = k;
		Value = v;
	}
}
