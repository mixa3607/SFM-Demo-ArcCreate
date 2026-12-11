using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Screen-space tooltip that follows the mouse while it stays inside its owner RectTransform and hides otherwise.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class Hint : MonoBehaviour
	{
		/// <summary>Background tint per Severity, indexed by the enum's int value.</summary>
		[SerializeField]
		private Color[] colors;
	
		[SerializeField]
		private Image background;
	
		[SerializeField]
		private TMP_Text text;
	
		[SerializeField]
		private Vector2 padding;
	
		[SerializeField]
		private RectTransform canvasRect;
	
		[SerializeField]
		private Vector2 offset;
	
		/// <summary>Minimum gap in canvas-local units kept between the hint and the canvas border.</summary>
		[SerializeField]
		private float minDistanceFromBorder;
	
		/// <summary>Upper bound on the hint's text width before text wraps.</summary>
		[SerializeField]
		private float maxWidth;
	
		private RectTransform rect;
	
		private RectTransform owner;
	
		private Camera ownerCamera;
	
		/// <summary>Shows the hint at the given screen position, tinted by severity, and binds it to the owner rect/camera for follow-and-dismiss tracking.</summary>
		public void SetContent(Vector2 screenPosition, Severity severity, string content, RectTransform owner, Camera camera = null)
		{
			gameObject.SetActive(value: true);
			this.owner = owner;
			background.color = colors[(int)severity];
			this.text.text = content;
			this.text.enableWordWrapping = true;
			ownerCamera = camera;
			SetPositionTo(screenPosition);
		}
	
		private void Awake()
		{
			rect = GetComponent<RectTransform>();
		}
	
		private void Update()
		{
			Vector2 mousePosition = Input.mousePosition;
			if (RectTransformUtility.RectangleContainsScreenPoint(owner, mousePosition, ownerCamera))
			{
				SetPositionTo(mousePosition);
				return;
			}
			gameObject.SetActive(value: false);
		}
	
		private void SetPositionTo(Vector2 screenPosition)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out var localPoint);
			localPoint.x += offset.x;
			localPoint.y += offset.y;
			float preferredWidth = text.preferredWidth;
			float preferredHeight = text.preferredHeight;
			float width = Mathf.Min(preferredWidth, maxWidth);
			rect.sizeDelta = new Vector2(padding.x * 2f + width, padding.y * 2f + preferredHeight);
			Rect canvasLocalRect = canvasRect.rect;
			Vector2 pivot = rect.pivot;
			float halfWidth = canvasLocalRect.width * 0.5f;
			float halfHeight = canvasLocalRect.height * 0.5f;
			float minX = 0f - halfWidth + minDistanceFromBorder + pivot.x * width;
			float maxX = halfWidth - minDistanceFromBorder - (1f - pivot.x) * width;
			float minY = 0f - halfHeight + minDistanceFromBorder + pivot.y * preferredHeight;
			float maxY = halfHeight - minDistanceFromBorder - (1f - pivot.y) * preferredHeight;
			float x = localPoint.x;
			if (minX > x)
			{
				x = minX;
			}
			else if (x > maxX)
			{
				x = maxX;
			}
			float y = localPoint.y;
			if (minY > y)
			{
				y = minY;
			}
			else if (y > maxY)
			{
				y = maxY;
			}
			rect.anchoredPosition = new Vector2(x, y);
		}
	}
	
}