using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Cursor-anchored popup that groups navigation actions by category, executes the clicked one, and pauses note creation while open.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EditorScope("ContextMenu")]
	public class ContextMenu : MonoBehaviour
	{
		[SerializeField]
		private Transform parent;
	
		[SerializeField]
		private RectTransform canvasRect;
	
		[SerializeField]
		private GameObject contextButtonPrefab;
	
		[SerializeField]
		private GameObject contextCategoryPrefab;
	
		/// <summary>Lower bound for the popup's width, in canvas units.</summary>
		[SerializeField]
		private float minWidth = 100f;
	
		/// <summary>Horizontal padding added on each side of the widest button when sizing the popup.</summary>
		[SerializeField]
		private float padding = 5f;
	
		/// <summary>Minimum gap kept between the popup and each canvas edge when clamped to the cursor, in canvas units.</summary>
		[SerializeField]
		private float minDistanceFromBorder = 50f;
	
		private RectTransform rect;
	
		private Pool<ContextMenuCategory> categoryPool;
	
		private Pool<ContextMenuButton> buttonPool;
	
		private readonly Dictionary<string, ContextMenuCategory> categories = new Dictionary<string, ContextMenuCategory>();
	
		/// <summary>Rebuilds the popup from the currently executable actions, awaits the Close sub-action, and restores the previous note-creation mode.</summary>
		[EditorAction("Open", false, new string[] { "<mouse2>" })]
		[KeybindHint(null, Exclude = true)]
		[SubAction("Close", false, new string[] { "<u-mouse1>", "<mouse2><u-mouse2>", "<u-mouse3>", "<esc>" })]
		[WhitelistScopes(true)]
		public async UniTask OpenContextMenu(EditorAction action)
		{
			if (Settings.InputMode.Value == 2 || Settings.InputMode.Value == 4)
			{
				return;
			}
	
			SubAction close = action.GetSubAction("Close");
	
			buttonPool.ReturnAll();
			categoryPool.ReturnAll();
			categories.Clear();
	
			List<IAction> executableActions = Services.Navigation.GetExecutableActions(
				calledByAction: true,
				navAction => navAction.ShouldDisplayOnContextMenu);
	
			float totalHeight = 0f;
			bool hasActions = false;
	
			foreach (IAction current in executableActions)
			{
				ContextMenuButton button;
				if (categories.TryGetValue(current.CategoryI18nName, out ContextMenuCategory category))
				{
					button = buttonPool.Get(category.transform);
				}
				else
				{
					category = categoryPool.Get();
					category.transform.SetAsLastSibling();
					category.ResetSize();
					category.SetText(current.CategoryI18nName);
					totalHeight += category.BaseHeight;
					categories.Add(current.CategoryI18nName, category);
					button = buttonPool.Get(category.transform);
				}
	
				category.ConfigureButton(button);
				button.Setup(current, this);
	
				rect.SetSizeWithCurrentAnchors(
					RectTransform.Axis.Horizontal,
					Mathf.Max(button.Width + padding + padding, rect.rect.width));
	
				totalHeight += button.Rect.rect.height;
				hasActions = true;
			}
	
			rect.SetSizeWithCurrentAnchors(
				RectTransform.Axis.Horizontal,
				Mathf.Max(minWidth, rect.rect.width));
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, totalHeight);
			AlignToCursor(totalHeight);
	
			CreateNoteMode prevMode = Values.CreateNoteMode.Value;
			Values.CreateNoteMode.Value = CreateNoteMode.Idle;
	
			if (hasActions)
			{
				parent.gameObject.SetActive(true);
	
				await UniTask.WaitUntil(() => close.WasExecuted);
	
				if (EventSystem.current.currentSelectedGameObject == null)
				{
					parent.gameObject.SetActive(false);
				}
			}
	
			Values.CreateNoteMode.Value = prevMode;
		}
	
		public void CloseContextMenu()
		{
			parent.gameObject.SetActive(false);
		}
	
		/// <summary>Converts the screen cursor position to canvas space and clamps it so the popup stays within the border margin.</summary>
		private void AlignToCursor(float rectHeight)
		{
			Vector3 mousePosition = Input.mousePosition;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(
				canvasRect,
				mousePosition,
				null,
				out Vector2 localPoint);
	
			float halfWidth = canvasRect.rect.width * 0.5f;
			float halfHeight = canvasRect.rect.height * 0.5f;
			float menuWidth = rect.rect.width;
			Vector2 pivot = rect.pivot;
	
			float minX = -halfWidth + minDistanceFromBorder + pivot.x * menuWidth;
			float maxX = halfWidth - minDistanceFromBorder - (1f - pivot.x) * menuWidth;
			float minY = -halfHeight + minDistanceFromBorder + pivot.y * rectHeight;
			float maxY = halfHeight - minDistanceFromBorder - (1f - pivot.y) * rectHeight;
	
			localPoint.x = Mathf.Clamp(localPoint.x, minX, maxX);
			localPoint.y = Mathf.Clamp(localPoint.y, minY, maxY);
	
			rect.anchoredPosition = localPoint;
		}
	
		private void Awake()
		{
			buttonPool = Pools.New<ContextMenuButton>(
				contextButtonPrefab.name,
				contextButtonPrefab,
				parent,
				30);
			categoryPool = Pools.New<ContextMenuCategory>(
				contextCategoryPrefab.name,
				contextCategoryPrefab,
				parent,
				10);
	
			rect = GetComponent<RectTransform>();
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
		}
	}
	
}