using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Components
{
	/// <summary>Two-handle range slider that reports normalized [0,1] From/To values, used by WaveformDisplay to select the visible audio range.</summary>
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
	
		/// <summary>Raw normalized handle positions; From/To expose them in sorted order regardless of which handle was dragged.</summary>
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
			float normalizedPosition = localPoint.x / container.rect.width;
			normalizedPosition = Mathf.Clamp(normalizedPosition, -0.5f, 0.5f);
			float anchorPosition = normalizedPosition + 0.5f;
			switch (dragMode)
			{
			case DragMode.Start:
				val1 = anchorPosition;
				break;
			case DragMode.Body:
				val1 = anchorPosition - startDragDistanceToLeft;
				val2 = anchorPosition + startDragDistanceToRight;
				break;
			case DragMode.End:
				val2 = anchorPosition;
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
			float normalizedPosition = localPoint.x / container.rect.width;
			normalizedPosition = Mathf.Clamp(normalizedPosition, -0.5f, 0.5f);
			float anchorPosition = normalizedPosition + 0.5f;
			float handleWidth = dragHandleWidth / container.rect.width;
			float anchorMinX = content.anchorMin.x;
			if (anchorPosition >= anchorMinX && anchorMinX + handleWidth >= anchorPosition)
			{
				dragMode = ((val2 > val1) ? DragMode.Start : DragMode.End);
				return;
			}
			float anchorMaxX = content.anchorMax.x;
			if (anchorMaxX >= anchorPosition && anchorPosition >= anchorMaxX - handleWidth)
			{
				dragMode = ((val2 > val1) ? DragMode.End : DragMode.Start);
				return;
			}
			anchorMinX = content.anchorMin.x;
			anchorMaxX = content.anchorMax.x;
			if (anchorPosition >= anchorMinX && anchorMaxX >= anchorPosition)
			{
				dragMode = DragMode.Body;
				startDragDistanceToLeft = anchorPosition - anchorMinX;
				startDragDistanceToRight = anchorMaxX - anchorPosition;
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
	
}