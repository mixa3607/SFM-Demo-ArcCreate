using System.Collections.Generic;
using ArcCreate.Utility.Extension;
using UnityEngine;

/// <summary>Reusable-component pool that preinstantiates a prefab's children under a shared parent and tracks available versus occupied instances.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class Pool<T> where T : Component
{
	private readonly GameObject prefab;

	private readonly Transform parent;

	/// <summary>Deactivated instances waiting to be handed out by Get.</summary>
	private Queue<T> available;

	/// <summary>Instances currently checked out and not yet returned to the pool.</summary>
	private HashSet<T> occupied;

	public List<T> CurrentlyOccupied => new List<T>(occupied);

	/// <summary>Set once Destroy has disposed every instance and released the internal collections.</summary>
	public bool IsDestroyed { get; private set; }

	public Pool(GameObject prefab, Transform parent, int capacity = 50)
	{
		this.prefab = prefab;
		this.parent = parent;
		available = new Queue<T>(capacity);
		occupied = new HashSet<T>();
		occupied.SetCapacity(capacity);
		for (int i = 0; i < capacity; i++)
		{
			GameObject gameObject = Object.Instantiate(this.prefab, this.parent);
			T component = gameObject.GetComponent<T>();
			gameObject.SetActive(value: false);
			available.Enqueue(component);
		}
	}

	public void AddNewObject()
	{
		GameObject gameObject = Object.Instantiate(prefab, parent);
		T component = gameObject.GetComponent<T>();
		gameObject.SetActive(value: false);
		available.Enqueue(component);
	}

	/// <summary>Takes an instance from the pool (growing it if empty), reparents it when requested, and activates it.</summary>
	public T Get(Transform newParent = null, bool worldPositionStay = true)
	{
		if (available.Count == 0)
		{
			AddNewObject();
		}
		T pooledObject = available.Dequeue();
		occupied.Add(pooledObject);
		if (newParent != null)
		{
			pooledObject.transform.SetParent(newParent, worldPositionStay);
		}
		pooledObject.gameObject.SetActive(value: true);
		return pooledObject;
	}

	/// <summary>Returns an instance to the available queue, deactivates it, and reparents it back under the pool parent.</summary>
	public void Return(T pooledObject)
	{
		if (pooledObject != null)
		{
			occupied.Remove(pooledObject);
			available.Enqueue(pooledObject);
			pooledObject.gameObject.SetActive(value: false);
			pooledObject.transform.SetParent(parent, worldPositionStays: true);
		}
	}

	/// <summary>Returns every occupied instance to the available queue and clears the occupied set.</summary>
	public void ReturnAll()
	{
		foreach (T pooledObject in occupied)
		{
			available.Enqueue(pooledObject);
			pooledObject.transform.SetParent(parent, worldPositionStays: true);
			pooledObject.gameObject.SetActive(value: false);
		}
		occupied.Clear();
	}

	/// <summary>Destroys all pooled GameObjects, nulls the internal collections, and marks the pool as destroyed.</summary>
	public void Destroy()
	{
		foreach (T pooledObject in occupied)
		{
			if (pooledObject != null)
			{
				Object.Destroy(pooledObject.gameObject);
			}
		}
		foreach (T pooledObject in available)
		{
			if (pooledObject != null)
			{
				Object.Destroy(pooledObject.gameObject);
			}
		}
		available = null;
		occupied = null;
		IsDestroyed = true;
	}
}
