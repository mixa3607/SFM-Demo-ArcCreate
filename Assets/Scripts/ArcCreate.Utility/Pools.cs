using System.Collections.Generic;
using UnityEngine;

/// <summary>Global string-keyed registry that creates, retrieves, and destroys named Pool&lt;T&gt; instances shared across the game.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public static class Pools
{
	/// <summary>Holds every registered pool typed as object so pools of different component types can share one string namespace.</summary>
	private static readonly Dictionary<string, object> NameToPoolMap = new Dictionary<string, object>();

	/// <summary>Returns the named pool of T, lazily creating and registering it with the supplied prefab, parent, and capacity.</summary>
	public static Pool<T> New<T>(string name, GameObject prefab, Transform parent, int capacity) where T : Component
	{
		if (!NameToPoolMap.ContainsKey(name))
		{
			NameToPoolMap.Add(name, new Pool<T>(prefab, parent, capacity));
		}
		return NameToPoolMap[name] as Pool<T>;
	}

	/// <summary>Looks up a registered pool by name and casts it to Pool&lt;T&gt;, throwing if the name was never registered.</summary>
	public static Pool<T> Get<T>(string name) where T : Component
	{
		return NameToPoolMap[name] as Pool<T>;
	}

	/// <summary>Destroys all objects owned by the named pool and unregisters it; a no-op when the name is unknown.</summary>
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
