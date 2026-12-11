using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Utility.InfiniteScroll
{
	/// <summary>Virtualizes a ScrollRect by pooling Cells for only the hierarchy entries currently inside the viewport, optionally preloading them ahead of the scroll velocity.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class InfiniteScroll : MonoBehaviour, IDragHandler, IEventSystemHandler
	{
		private readonly List<CellData> data = new List<CellData>();
	
		private readonly List<HierarchyData> hierarchy = new List<HierarchyData>();
	
		private readonly List<Cell> visibleCells = new List<Cell>();
	
		[SerializeField]
		private ScrollRect scrollRect;
	
		[SerializeField]
		private float marginTop;
	
		[SerializeField]
		private float marginBottom;
	
		[SerializeField]
		private float marginLeft;
	
		[SerializeField]
		private float marginRight;
	
		[SerializeField]
		private float spacing;
	
		[SerializeField]
		private RectTransform.Axis axis;
	
		/// <summary>When set, Update predicts scroll drift and triggers the expensive full cell load before it enters view.</summary>
		[SerializeField]
		private bool useTwoStageLoading;
	
		/// <summary>Upper velocity bound below which second-stage cell loading is allowed to start.</summary>
		[SerializeField]
		private float maxVelocityForSecondStage;
	
		private RectTransform contentRect;
	
		private RectTransform containerRect;
	
		private bool setup;
	
		private Vector2 previousContentRectPosition;
	
		public float Value
		{
			get
			{
				if (IsVertical)
				{
					float height = containerRect.rect.height * 0.5f;
					return height + contentRect.anchoredPosition.y;
				}
				float width = containerRect.rect.width * 0.5f;
				return width - contentRect.anchoredPosition.x;
			}
			set
			{
				if (hierarchy.Count == 0)
				{
					return;
				}
				if (IsVertical)
				{
					float half = containerRect.rect.height * 0.5f;
					float contentHeight = contentRect.rect.height;
					float clamped = ((containerRect.rect.height > contentHeight) ? half : (contentHeight - half));
					if (half > value)
					{
						clamped = half;
					}
					else if (value <= clamped)
					{
						clamped = value;
					}
					Vector2 position = contentRect.anchoredPosition;
					position.y = clamped - half;
					contentRect.anchoredPosition = position;
				}
				else
				{
					float half = containerRect.rect.width * 0.5f;
					float contentWidth = contentRect.rect.width;
					float clamped = ((containerRect.rect.width > contentWidth) ? half : (contentWidth - half));
					if (half > value)
					{
						clamped = half;
					}
					else if (value <= clamped)
					{
						clamped = value;
					}
					Vector2 position = contentRect.anchoredPosition;
					position.x = half - clamped;
					contentRect.anchoredPosition = position;
				}
			}
		}
	
		public List<CellData> Data => data;
	
		public List<HierarchyData> Hierarchy => hierarchy;
	
		private bool IsVertical => axis == RectTransform.Axis.Vertical;
	
		public event Action OnPointerEvent;
	
		public void SetData(List<CellData> data)
		{
			SetDataWithoutRebuild(data);
			Rebuild();
			LoadSecondStage(0f);
		}
	
		public void SetDataWithoutRebuild(List<CellData> data)
		{
			if (!setup)
			{
				Awake();
			}
			this.data.Clear();
			hierarchy.Clear();
			foreach (Cell cell in visibleCells)
			{
				cell.CellData.Pool.Return(cell);
			}
			visibleCells.Clear();
			foreach (CellData cellData in data)
			{
				AddCell(cellData);
			}
			RecalculateCellsState();
		}
	
		public void ToggleCollapse(int cellIndex)
		{
			hierarchy[cellIndex].IsCollapsed = !hierarchy[cellIndex].IsCollapsed;
			RecalculateCellsState();
			Rebuild(checkInbetween: true);
		}
	
		public void OnDrag(PointerEventData eventData)
		{
			OnPointerEvent?.Invoke();
		}
	
		public void OnDrag(BaseEventData eventData)
		{
			OnPointerEvent?.Invoke();
		}
	
		private void AddCell(CellData cellData, int parent = -1, int indent = 0)
		{
			int index = data.Count;
			data.Add(cellData);
			HierarchyData hierarchyData = new HierarchyData(index, cellData.Size, indent, parent);
			hierarchyData.IsCollapsed = cellData.CollapsedByDefault;
			hierarchyData.SecondStageStarted = false;
			hierarchy.Add(hierarchyData);
			if (cellData.Children != null)
			{
				foreach (CellData child in cellData.Children)
				{
					AddCell(child, index, indent + 1);
				}
			}
		}
	
		private void Awake()
		{
			scrollRect.onValueChanged.AddListener(OnScroll);
			contentRect = scrollRect.content;
			containerRect = scrollRect.GetComponent<RectTransform>();
			if (IsVertical)
			{
				contentRect.anchorMin = new Vector2(0f, 1f);
				contentRect.anchorMax = new Vector2(1f, 1f);
			}
			else
			{
				contentRect.anchorMin = new Vector2(0f, 0f);
				contentRect.anchorMax = new Vector2(0f, 1f);
			}
			contentRect.pivot = new Vector2(0f, 1f);
			containerRect.anchoredPosition = Vector2.zero;
			setup = true;
		}
	
		private void OnDestroy()
		{
			scrollRect.onValueChanged.RemoveListener(OnScroll);
		}
	
		private void OnScroll(Vector2 scrollPosition)
		{
			Rebuild();
		}
	
		private void Update()
		{
			if (!useTwoStageLoading)
			{
				return;
			}
			Vector2 position = contentRect.anchoredPosition;
			float deltaTime = Time.deltaTime;
			float verticalVelocity = (position.y - previousContentRectPosition.y) / deltaTime;
			float horizontalVelocity = (position.x - previousContentRectPosition.x) / deltaTime;
			float velocity = (IsVertical ? verticalVelocity : horizontalVelocity);
			LoadSecondStage(velocity);
			previousContentRectPosition = contentRect.anchoredPosition;
		}
	
		private void RecalculateCellsState()
		{
			float position = (IsVertical ? marginTop : marginLeft);
			for (int i = 0; i < hierarchy.Count; i++)
			{
				HierarchyData hierarchyData = hierarchy[i];
				bool visible = IsVisible(i);
				hierarchyData.PositionInRect = position;
				hierarchyData.IsVisible = visible;
				if (visible)
				{
					position += spacing + hierarchyData.Size;
				}
			}
			float margin = (IsVertical ? marginBottom : marginRight);
			contentRect.SetSizeWithCurrentAnchors(axis, position + margin);
			foreach (Cell cell in visibleCells)
			{
				ApplyCellRect(cell, cell.HierarchyData);
			}
		}
	
		private bool IsVisible(int index)
		{
			while (true)
			{
				HierarchyData hierarchyData = hierarchy[index];
				if (hierarchyData.ParentIndex == -1)
				{
					return true;
				}
				if (hierarchy[hierarchyData.ParentIndex].IsCollapsed)
				{
					return false;
				}
				index = hierarchyData.ParentIndex;
			}
		}
	
		public void Rebuild(bool checkInbetween = false)
		{
			float viewStart = (IsVertical ? contentRect.anchoredPosition.y : (0f - contentRect.anchoredPosition.x));
			float viewEnd = (IsVertical
				? (contentRect.anchoredPosition.y + containerRect.rect.height)
				: (containerRect.rect.width - contentRect.anchoredPosition.x));
			if (visibleCells.Count != 0)
			{
				int minIndex = hierarchy.Count;
				int maxIndex = -1;
				for (int i = visibleCells.Count - 1; i >= 0; i--)
				{
					Cell cell = visibleCells[i];
					HierarchyData hierarchyData = cell.HierarchyData;
					bool inRange = hierarchyData.PositionInRect + hierarchyData.Size >= viewStart && viewEnd >= hierarchyData.PositionInRect;
					if (inRange)
					{
						if (minIndex >= hierarchyData.IndexFlat)
						{
							minIndex = hierarchyData.IndexFlat;
						}
						if (maxIndex <= hierarchyData.IndexFlat)
						{
							maxIndex = hierarchyData.IndexFlat;
						}
						if (hierarchyData.IsVisible)
						{
							continue;
						}
					}
					visibleCells.RemoveAt(i);
					cell.CellData.Pool.Return(cell);
					cell.CancelLoadCellFully();
					hierarchyData.SecondStageStarted = false;
				}
				if (checkInbetween)
				{
					for (int j = minIndex; j < maxIndex; j++)
					{
						HierarchyData hierarchyData2 = hierarchy[j];
						bool inRange2 = hierarchyData2.PositionInRect + hierarchyData2.Size >= viewStart && viewEnd >= hierarchyData2.PositionInRect;
						if (!hierarchyData2.IsVisible || !inRange2)
						{
							continue;
						}
						bool alreadyVisible = false;
						foreach (Cell cell2 in visibleCells)
						{
							if (cell2.HierarchyData.IndexFlat == j)
							{
								alreadyVisible = true;
								break;
							}
						}
						if (alreadyVisible)
						{
							continue;
						}
						CellData cellData = data[j];
						Cell cell3 = cellData.Pool.Get(contentRect);
						ApplyCellRect(cell3, hierarchyData2);
						cell3.Scroll = this;
						cell3.HierarchyData = hierarchyData2;
						cell3.CellData = cellData;
						cell3.SetCellData(cellData);
						visibleCells.Add(cell3);
					}
				}
				for (int k = minIndex - 1; k >= 0; k--)
				{
					HierarchyData hierarchyData3 = hierarchy[k];
					if (hierarchyData3.PositionInRect + hierarchyData3.Size < viewStart || viewEnd < hierarchyData3.PositionInRect)
					{
						break;
					}
					if (hierarchyData3.IsVisible)
					{
						CellData cellData2 = data[k];
						Cell cell4 = cellData2.Pool.Get(contentRect);
						ApplyCellRect(cell4, hierarchyData3);
						cell4.Scroll = this;
						cell4.HierarchyData = hierarchyData3;
						cell4.CellData = cellData2;
						cell4.SetCellData(cellData2);
						visibleCells.Add(cell4);
					}
				}
				for (int nextIndex = maxIndex + 1; nextIndex < hierarchy.Count; nextIndex++)
				{
					HierarchyData hierarchyData4 = hierarchy[nextIndex];
					if (hierarchyData4.PositionInRect + hierarchyData4.Size < viewStart || viewEnd < hierarchyData4.PositionInRect)
					{
						return;
					}
					if (hierarchyData4.IsVisible)
					{
						CellData cellData3 = data[nextIndex];
						Cell cell5 = cellData3.Pool.Get(contentRect);
						ApplyCellRect(cell5, hierarchyData4);
						cell5.Scroll = this;
						cell5.HierarchyData = hierarchyData4;
						cell5.CellData = cellData3;
						cell5.SetCellData(cellData3);
						visibleCells.Add(cell5);
					}
				}
				return;
			}
			for (int index = 0; index < hierarchy.Count; index++)
			{
				HierarchyData hierarchyData5 = hierarchy[index];
				bool inRange3 = hierarchyData5.PositionInRect + hierarchyData5.Size >= viewStart && viewEnd >= hierarchyData5.PositionInRect;
				if (inRange3 && hierarchyData5.IsVisible)
				{
					CellData cellData4 = data[index];
					Cell cell6 = cellData4.Pool.Get(contentRect);
					ApplyCellRect(cell6, hierarchyData5);
					cell6.Scroll = this;
					cell6.HierarchyData = hierarchyData5;
					cell6.CellData = cellData4;
					cell6.SetCellData(cellData4);
					visibleCells.Add(cell6);
				}
			}
		}
	
		private void ApplyCell(Cell cell, CellData cellData, HierarchyData hierarchyData)
		{
			ApplyCellRect(cell, hierarchyData);
			cell.Scroll = this;
			cell.HierarchyData = hierarchyData;
			cell.CellData = cellData;
			cell.SetCellData(cellData);
		}
	
		private void ApplyCellRect(Cell cell, HierarchyData hierarchyData)
		{
			RectTransform cellRect = cell.RectTransform;
			if (IsVertical)
			{
				cellRect.anchorMin = new Vector2(0f, 1f);
				cellRect.anchorMax = new Vector2(1f, 1f);
				cellRect.offsetMin = new Vector2(marginLeft, 0f);
				cellRect.offsetMax = new Vector2(marginRight, 0f);
				cellRect.anchoredPosition = new Vector2(0f, 0f - hierarchyData.PositionInRect);
			}
			else
			{
				cellRect.anchorMin = new Vector2(0f, 0f);
				cellRect.anchorMax = new Vector2(0f, 1f);
				cellRect.offsetMin = new Vector2(0f, marginBottom);
				cellRect.offsetMax = new Vector2(0f, marginTop);
				cellRect.anchoredPosition = new Vector2(hierarchyData.PositionInRect, 0f);
			}
			cellRect.SetSizeWithCurrentAnchors(axis, hierarchyData.Size);
		}
	
		private void LoadSecondStage(float velocity)
		{
			if (Mathf.Abs(velocity) > maxVelocityForSecondStage)
			{
				return;
			}
			float viewStart = (IsVertical ? contentRect.anchoredPosition.y : (0f - contentRect.anchoredPosition.x));
			float viewEnd = (IsVertical
				? (contentRect.anchoredPosition.y + containerRect.rect.height)
				: (containerRect.rect.width - contentRect.anchoredPosition.x));
			foreach (Cell cell in visibleCells)
			{
				float predictedStart = velocity * cell.PredictedLoadTime + viewStart;
				float predictedEnd = velocity * cell.PredictedLoadTime + viewEnd;
				HierarchyData hierarchyData = cell.HierarchyData;
				bool inRange = hierarchyData.PositionInRect + hierarchyData.Size >= predictedStart && predictedEnd >= hierarchyData.PositionInRect;
				if (inRange)
				{
					if (!hierarchyData.SecondStageStarted)
					{
						cell.SetCellDataFully(cell.CellData).Forget();
						hierarchyData.SecondStageStarted = true;
					}
				}
				else if (hierarchyData.SecondStageStarted && !hierarchyData.IsFullyLoaded)
				{
					cell.CancelLoadCellFully();
					hierarchyData.SecondStageStarted = false;
				}
			}
		}
	}
	
}