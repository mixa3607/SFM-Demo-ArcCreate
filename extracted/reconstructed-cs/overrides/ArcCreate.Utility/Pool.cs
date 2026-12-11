using System.Collections.Generic;
using ArcCreate.Utility.Extension;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class Pool<T> where T : Component
{
	private readonly GameObject prefab;

	private readonly Transform parent;

	private Queue<T> available;

	private HashSet<T> occupied;

	public List<T> CurrentlyOccupied => new List<T>(occupied);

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

	public T Get(Transform newParent = null, bool worldPositionStay = true)
	{
		if (available.Count == 0)
		{
			AddNewObject();
		}
		T obj = available.Dequeue();
		occupied.Add(obj);
		if (newParent != null)
		{
			obj.transform.SetParent(newParent, worldPositionStay);
		}
		obj.gameObject.SetActive(value: true);
		return obj;
	}

	public void Return(T obj)
	{
		if (obj != null)
		{
			occupied.Remove(obj);
			available.Enqueue(obj);
			obj.gameObject.SetActive(value: false);
			obj.transform.SetParent(parent, worldPositionStays: true);
		}
	}

	public void ReturnAll()
	{
		foreach (T obj in occupied)
		{
			available.Enqueue(obj);
			obj.transform.SetParent(parent, worldPositionStays: true);
			obj.gameObject.SetActive(value: false);
		}
		occupied.Clear();
	}

	public void Destroy()
	{
		foreach (T obj in occupied)
		{
			if (obj != null)
			{
				Object.Destroy(obj.gameObject);
			}
		}
		foreach (T obj in available)
		{
			if (obj != null)
			{
				Object.Destroy(obj.gameObject);
			}
		}
		available = null;
		occupied = null;
		IsDestroyed = true;
	}
}
