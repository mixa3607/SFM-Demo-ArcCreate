using System.Collections.Generic;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public static class Pools
{
	private static readonly Dictionary<string, object> NameToPoolMap = new Dictionary<string, object>();

	public static Pool<T> New<T>(string name, GameObject prefab, Transform parent, int capacity) where T : Component
	{
		if (!NameToPoolMap.ContainsKey(name))
		{
			NameToPoolMap.Add(name, new Pool<T>(prefab, parent, capacity));
		}
		return NameToPoolMap[name] as Pool<T>;
	}

	public static Pool<T> Get<T>(string name) where T : Component
	{
		return NameToPoolMap[name] as Pool<T>;
	}

	public static void Destroy<T>(string name) where T : Component
	{
		if (!NameToPoolMap.ContainsKey(name))
		{
			return;
		}
		(NameToPoolMap[name] as Pool<T>).Destroy();
		NameToPoolMap.Remove(name);
	}
}
