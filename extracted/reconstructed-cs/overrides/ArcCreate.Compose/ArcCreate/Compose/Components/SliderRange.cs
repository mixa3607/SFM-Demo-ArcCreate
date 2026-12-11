using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class SliderRange : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private enum DragMode
	{
		None,
		Start,
		Body,
		End
	}

	[SerializeField]
	private Camera editorCamera;

	[SerializeField]
	private RectTransform container;

	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private float dragHandleWidth;

	[SerializeField]
	private float minSize;

	private DragMode dragMode;

	private float startDragDistanceToLeft;

	private float startDragDistanceToRight;

	private float val1;

	private float val2;

	public event Action<float, float> OnValueChanged;

	public event Action<float, float> OnEndEdit;

	public float From => Mathf.Min(val1, val2);

	public float To => Mathf.Max(val1, val2);

	public void SetValue(float from, float to)
	{
		float previousVal2 = val2;
		val1 = ((previousVal2 > val1) ? from : to);
		val2 = ((previousVal2 > val1) ? to : from);
		UpdateVisual();
		OnValueChanged?.Invoke(From, To);
		OnEndEdit?.Invoke(From, To);
	}

	public void SetValueWithoutNotify(float from, float to)
	{
		float previousVal2 = val2;
		val1 = ((previousVal2 > val1) ? from : to);
		val2 = ((previousVal2 > val1) ? to : from);
		UpdateVisual();
	}

	public void OnDrag(PointerEventData ev)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(container, ev.position, editorCamera, out Vector2 localPoint);
		float num = localPoint.x / container.rect.width;
		num = Mathf.Clamp(num, -0.5f, 0.5f);
		float num2 = num + 0.5f;
		switch (dragMode)
		{
		case DragMode.Start:
			val1 = num2;
			break;
		case DragMode.Body:
			val1 = num2 - startDragDistanceToLeft;
			val2 = num2 + startDragDistanceToRight;
			break;
		case DragMode.End:
			val2 = num2;
			break;
		}
		UpdateVisual();
		OnValueChanged?.Invoke(From, To);
	}

	public void OnEndDrag(PointerEventData ev)
	{
		OnEndEdit?.Invoke(val1, val2);
		dragMode = DragMode.None;
	}

	public void OnPointerDown(PointerEventData ev)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(container, ev.position, editorCamera, out Vector2 localPoint);
		float num = localPoint.x / container.rect.width;
		num = Mathf.Clamp(num, -0.5f, 0.5f);
		float num2 = num + 0.5f;
		float handleWidth = dragHandleWidth / container.rect.width;
		float anchorMinX = content.anchorMin.x;
		if (num2 >= anchorMinX && anchorMinX + handleWidth >= num2)
		{
			dragMode = ((val2 > val1) ? DragMode.Start : DragMode.End);
			return;
		}
		float anchorMaxX = content.anchorMax.x;
		if (anchorMaxX >= num2 && num2 >= anchorMaxX - handleWidth)
		{
			dragMode = ((val2 > val1) ? DragMode.End : DragMode.Start);
			return;
		}
		anchorMinX = content.anchorMin.x;
		anchorMaxX = content.anchorMax.x;
		if (num2 >= anchorMinX && anchorMaxX >= num2)
		{
			dragMode = DragMode.Body;
			startDragDistanceToLeft = num2 - anchorMinX;
			startDragDistanceToRight = anchorMaxX - num2;
		}
	}

	private void UpdateVisual()
	{
		float from = From;
		float to = To;
		float minWidth = minSize / container.rect.width;
		float size = Mathf.Max(to - from, minWidth);
		float sum = to + from;
		Vector2 anchorMin = content.anchorMin;
		anchorMin.x = (sum - size) * 0.5f;
		content.anchorMin = anchorMin;
		Vector2 anchorMax = content.anchorMax;
		anchorMax.x = (sum + size) * 0.5f;
		content.anchorMax = anchorMax;
	}
}
