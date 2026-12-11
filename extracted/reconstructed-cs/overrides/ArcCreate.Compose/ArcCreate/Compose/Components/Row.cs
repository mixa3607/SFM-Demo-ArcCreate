using System.Runtime.CompilerServices;
using UnityEngine;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[RequireComponent(typeof(RectTransform))]
public abstract class Row<T> : MonoBehaviour
{
	private RectTransform rect;

	public RectTransform RectTransform
	{
		get
		{
			if (rect == null)
			{
				rect = GetComponent<RectTransform>();
			}
			return rect;
		}
	}

	public T Reference
	{
		[CompilerGenerated]
		get;
		[CompilerGenerated]
		protected set;
	}

	public Table<T> Table
	{
		[CompilerGenerated]
		get;
		[CompilerGenerated]
		set;
	}

	public abstract bool Highlighted { get; set; }

	public abstract void SetReference(T datum);

	public abstract void RemoveReference();

	public abstract void SetInteractable(bool interactable);
}
