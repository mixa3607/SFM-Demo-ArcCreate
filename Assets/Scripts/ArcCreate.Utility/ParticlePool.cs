using System;
using UnityEngine;

/// <summary>Recycles a fixed set of T components instantiated from a prefab, handing them out round-robin via Get().</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class ParticlePool<T> where T : Component
{
	/// <summary>Source GameObject cloned once per pooled instance during construction and growth.</summary>
	private readonly GameObject prefab;

	private readonly Transform parent;

	/// <summary>Backing instances; entries may be null after external destruction and are skipped when destroying.</summary>
	private T[] pool;

	/// <summary>Next round-robin slot returned by Get(), wrapping to zero at the end of the pool.</summary>
	private int index;

	public ParticlePool(GameObject prefab, Transform parent, int poolSize)
	{
		this.prefab = prefab;
		this.parent = parent;
		pool = new T[poolSize];
		for (int i = 0; i < poolSize; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab, parent);
			pool[i] = gameObject.GetComponent<T>();
		}
	}

	/// <summary>Returns the next pooled instance in round-robin order without activating or resetting it.</summary>
	public T Get()
	{
		T result = pool[index];
		index++;
		if (index >= pool.Length)
		{
			index = 0;
		}
		return result;
	}

	/// <summary>Destroys every live pooled GameObject and leaves the pool empty.</summary>
	public void Destroy()
	{
		for (int i = 0; i < pool.Length; i++)
		{
			if ((UnityEngine.Object)pool[i] != null)
			{
				UnityEngine.Object.Destroy(pool[i].gameObject);
			}
		}
		pool = new T[0];
	}

	/// <summary>Grows or shrinks the pool by instantiating or destroying instances at the tail while preserving existing ones.</summary>
	public void Resize(int newPoolSize)
	{
		if (newPoolSize < pool.Length)
		{
			T[] newPool = new T[newPoolSize];
			Array.Copy(pool, newPool, newPoolSize);
			for (int i = newPoolSize; i < pool.Length; i++)
			{
				UnityEngine.Object.Destroy(pool[i].gameObject);
			}
			pool = newPool;
		}
		else if (newPoolSize > pool.Length)
		{
			T[] newPool = new T[newPoolSize];
			Array.Copy(pool, newPool, pool.Length);
			for (int i = pool.Length; i < newPoolSize; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(prefab, parent);
				newPool[i] = gameObject.GetComponent<T>();
			}
			pool = newPool;
		}
	}
}
