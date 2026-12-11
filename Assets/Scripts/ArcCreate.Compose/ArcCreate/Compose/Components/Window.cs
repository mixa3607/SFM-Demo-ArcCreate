using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Draggable, toggleable in-app window that clamps its anchored position within the parent rect's border margins.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class Window : MonoBehaviour
	{
		private RectTransform rect;
	
		private RectTransform parent;
	
		[SerializeField]
		private Button toggleVisibilityButton;
	
		[SerializeField]
		private GameObject hideIndicator;
	
		[SerializeField]
		private GameObject showIndicator;
	
		[SerializeField]
		private GameObject content;
	
		[SerializeField]
		private WindowDragHandler dragHandler;
	
		/// <summary>Horizontal margin kept from the parent's left/right edges when clamping while dragging.</summary>
		[SerializeField]
		private float minDistanceFromBorderX = 10f;
	
		/// <summary>Vertical margin kept from the parent's top/bottom edges; larger than the X margin to keep the title bar onscreen.</summary>
		[SerializeField]
		private float minDistanceFromBorderY = 50f;
	
		/// <summary>Whether the window content is shown; toggled by the visibility button.</summary>
		private bool isVisible;
	
		private Vector2 mouseStartDragAt;
	
		private Vector2 positionStartDragAt;
	
		public bool IsVisible
		{
			get
			{
				return isVisible;
			}
			set
			{
				isVisible = value;
				AlignPivotDependingOnYPos();
				hideIndicator.SetActive(isVisible);
				showIndicator.SetActive(!isVisible);
				content.SetActive(isVisible);
				StartAligningSelfToScreen().Forget();
			}
		}
	
		/// <summary>Switches the rect pivot to the top or bottom edge depending on whether the window sits above or below the anchor point, so later height changes grow away from that border.</summary>
		private void AlignPivotDependingOnYPos()
		{
			Vector2 anchoredPosition = rect.anchoredPosition;
			float y = anchoredPosition.y;
			float height = rect.rect.height;
			Vector2 pivot = rect.pivot;
			float halfHeight = height * 0.5f;
			float distanceFromCenter = halfHeight + y;
			float pivotOffset = pivot.y * height;
			float topOverflow = distanceFromCenter - pivotOffset;
			if (topOverflow >= 0f)
			{
				float sizeDeltaY = rect.sizeDelta.y;
				rect.pivot = new Vector2(pivot.x, 1f);
				y -= (pivot.y - 1f) * sizeDeltaY;
			}
			else
			{
				float sizeDeltaY2 = rect.sizeDelta.y;
				rect.pivot = new Vector2(pivot.x, 0f);
				y -= sizeDeltaY2 * pivot.y;
			}
			rect.anchoredPosition = new Vector2(anchoredPosition.x, y);
		}
	
		private void Awake()
		{
			rect = GetComponent<RectTransform>();
			parent = transform.parent.GetComponent<RectTransform>();
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			dragHandler.OnBeginDrag += OnBeginDrag;
			dragHandler.OnDrag += OnDrag;
			toggleVisibilityButton.onClick.AddListener(ToggleVisibility);
			IsVisible = true;
		}
	
		private void OnDestroy()
		{
			dragHandler.OnBeginDrag += OnBeginDrag;
			dragHandler.OnDrag += OnDrag;
			toggleVisibilityButton.onClick.AddListener(ToggleVisibility);
		}
	
		private void OnDrag(Vector2 pos)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, pos, null, out Vector2 localPoint);
			float x = localPoint.x + positionStartDragAt.x - mouseStartDragAt.x;
			float y = localPoint.y + positionStartDragAt.y - mouseStartDragAt.y;
			AlignSelfToScreen(new Vector2(x, y));
		}
	
		private void OnBeginDrag(Vector2 pos)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, pos, null, out mouseStartDragAt);
			positionStartDragAt = rect.anchoredPosition;
		}
	
		private void ToggleVisibility()
		{
			IsVisible = !isVisible;
		}
	
		private async UniTask StartAligningSelfToScreen()
		{
			await UniTask.NextFrame();
			AlignSelfToScreen(rect.anchoredPosition);
		}
	
		/// <summary>Clamps the requested anchored position so the window stays within the configured border margins of the parent rect.</summary>
		private void AlignSelfToScreen(Vector2 position)
		{
			float parentWidth = parent.rect.width;
			float parentHeight = parent.rect.height;
			float selfWidth = rect.rect.width;
			float selfHeight = rect.rect.height;
			Vector2 pivot = rect.pivot;
			float parentHalfWidth = parentWidth * 0.5f;
			float leftBorder = (0f - parentHalfWidth) + minDistanceFromBorderX;
			float rightBorder = parentHalfWidth - minDistanceFromBorderX;
			float pivotLeftOffset = pivot.x * selfWidth;
			float pivotRightOffset = (1f - pivot.x) * selfWidth;
			float minX = leftBorder + pivotLeftOffset;
			float maxX = rightBorder - pivotRightOffset;
			Vector2 anchoredPosition = default;
			if (minX > position.x)
			{
				anchoredPosition.x = minX;
			}
			else if (!(position.x > maxX))
			{
				anchoredPosition.x = position.x;
			}
			else
			{
				anchoredPosition.x = maxX;
			}
			float parentHalfHeight = parentHeight * 0.5f;
			float bottomBorder = (0f - parentHalfHeight) + minDistanceFromBorderY;
			float topBorder = parentHalfHeight - minDistanceFromBorderY;
			float pivotBottomOffset = pivot.y * selfHeight;
			float pivotTopOffset = (1f - pivot.y) * selfHeight;
			float minY = bottomBorder + pivotBottomOffset;
			float maxY = topBorder - pivotTopOffset;
			if (minY > position.y)
			{
				anchoredPosition.y = minY;
			}
			else if (!(position.y > maxY))
			{
				anchoredPosition.y = position.y;
			}
			else
			{
				anchoredPosition.y = maxY;
			}
			rect.anchoredPosition = anchoredPosition;
		}
	}
	
}