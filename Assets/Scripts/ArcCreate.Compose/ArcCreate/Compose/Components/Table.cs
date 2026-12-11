using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Abstract virtualized list view that recycles a pooled set of Row&lt;T&gt; instances to display a slice of data starting at StartPos.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public abstract class Table<T> : MonoBehaviour, IScrollHandler, IEventSystemHandler
	{
		[SerializeField]
		private GameObject rowPrefab;
	
		[SerializeField]
		private RectTransform rowParent;
	
		/// <summary>Hard cap on the number of pooled rows instantiated by RebuildRows, guarding against oversized viewports.</summary>
		[SerializeField]
		private int maxRowCount = 50;
	
		[SerializeField]
		private Scrollbar verticalScrollbar;
	
		[SerializeField]
		private ScrollReceiver scrollReceiver;
	
		[SerializeField]
		private Button deselectButton;
	
		private T selected;
	
		private float prevHeight;
	
		private Pool<Row<T>> rowPool;
	
		private readonly List<Row<T>> rows;
	
		private List<T> data;
	
		private float rowHeight;
	
		public virtual T Selected
		{
			get
			{
				return selected;
			}
			set
			{
				selected = value;
				if (value != null)
				{
					UpdateRowHighlight();
				}
			}
		}
	
		protected List<Row<T>> Rows => rows;
	
		protected List<T> Data => data;
	
		/// <summary>Index of the first data entry shown in the current row window; EndPos is derived as StartPos plus the active row count.</summary>
		protected int StartPos
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		}
	
		protected int EndPos => StartPos + rows.Count;
	
		public void SetData(List<T> data)
		{
			this.data = data;
			ClampStartPos();
			BuildList();
		}
	
		public void JumpTo(int index)
		{
			while (index < StartPos && StartPos > 0)
			{
				StartPos--;
			}
			while (index >= StartPos + rows.Count && StartPos + rows.Count < data.Count)
			{
				StartPos++;
			}
			ClampStartPos();
			UpdateVerticalScrollbar();
			BuildList();
		}
	
		public int IndexOf(T datum)
		{
			for (int i = 0; i < data.Count; i++)
			{
				if ((object)data[i] == (object)datum)
				{
					return i;
				}
			}
			return 0;
		}
	
		public void OnScroll(PointerEventData eventData)
		{
			int direction = (int)Mathf.Sign(eventData.scrollDelta.y * Settings.ScrollSensitivityVertical.Value);
			StartPos -= direction;
			ClampStartPos();
			UpdateVerticalScrollbar();
			BuildList();
			EventSystem.current.SetSelectedGameObject(null);
		}
	
		protected virtual void Update()
		{
			if (rowParent.rect.height != prevHeight)
			{
				RebuildRows();
			}
			prevHeight = rowParent.rect.height;
		}
	
		/// <summary>Rebuilds the pooled row set to fill the rowParent height, then clamps StartPos and repopulates row references.</summary>
		protected void RebuildRows()
		{
			rowPool.ReturnAll();
			rows.Clear();
			float offset = 0f;
			int count = 0;
			while (rowParent.rect.height >= rowHeight + offset)
			{
				Row<T> row = rowPool.Get(null);
				rows.Add(row);
				row.Table = this;
				row.RectTransform.anchoredPosition = new Vector2(row.RectTransform.anchoredPosition.x, 0f - offset);
				Rect rect = row.RectTransform.rect;
				count++;
				if (count > maxRowCount)
				{
					return;
				}
				offset += rect.height;
			}
			ClampStartPos();
			BuildList();
		}
	
		protected virtual void Awake()
		{
			rowPool = Pools.New<Row<T>>(rowPrefab.name, rowPrefab, rowParent, 1);
			verticalScrollbar.onValueChanged.AddListener(OnVerticalScrollbar);
			scrollReceiver.OnScroll += OnScroll;
			RebuildRows();
			rowHeight = rowPrefab.GetComponent<RectTransform>().rect.height;
			if (deselectButton != null)
			{
				deselectButton.onClick.AddListener(DeselectItem);
			}
		}
	
		protected virtual void OnDestroy()
		{
			verticalScrollbar.onValueChanged.RemoveListener(OnVerticalScrollbar);
			scrollReceiver.OnScroll -= OnScroll;
			Pools.Destroy<Row<T>>(rowPrefab.name);
			if (deselectButton != null)
			{
				deselectButton.onClick.RemoveListener(DeselectItem);
			}
		}
	
		protected virtual void UpdateRowHighlight()
		{
			foreach (Row<T> row in rows)
			{
				row.Highlighted = Selected != null && (object)row.Reference == (object)Selected;
			}
		}
	
		/// <summary>Binds the visible data slice to rows, disables surplus rows, and refreshes highlight and scrollbar state.</summary>
		private void BuildList()
		{
			verticalScrollbar.size = (float)rows.Count / (float)Math.Max(rows.Count, data.Count);
			int end = Math.Min(StartPos + rows.Count, data.Count);
			int rowIndex = 0;
			for (int i = StartPos; i < end; i++)
			{
				rows[rowIndex].SetReference(data[i]);
				rows[rowIndex].SetInteractable(true);
				rowIndex++;
			}
			while (rowIndex < rows.Count)
			{
				rows[rowIndex].RemoveReference();
				rows[rowIndex].SetInteractable(false);
				rowIndex++;
			}
			UpdateRowHighlight();
			UpdateVerticalScrollbar();
		}
	
		private void OnVerticalScrollbar(float value)
		{
			int scrollRange = Math.Max(0, data.Count - rows.Count);
			int total = Math.Max(rows.Count, data.Count);
			verticalScrollbar.size = ((total == 0) ? 1f : ((float)rows.Count / (float)total));
			StartPos = Mathf.RoundToInt(verticalScrollbar.value * (float)scrollRange);
			ClampStartPos();
			BuildList();
		}
	
		private void UpdateVerticalScrollbar()
		{
			int scrollRange = Math.Max(0, data.Count - rows.Count);
			int total = Math.Max(rows.Count, data.Count);
			float size = ((total == 0) ? 1f : ((float)rows.Count / (float)total));
			size = Mathf.Max(size, 0.1f);
			verticalScrollbar.size = size;
			verticalScrollbar.value = ((scrollRange > 0) ? ((float)StartPos / (float)scrollRange) : 0f);
			verticalScrollbar.gameObject.SetActive(size < 1f);
		}
	
		private void UnfocusRowFields()
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	
		private void ClampStartPos()
		{
			int maxStartPos = Math.Max(0, data.Count - rows.Count);
			StartPos = Mathf.Clamp(StartPos, 0, maxStartPos);
		}
	
		private void DeselectItem()
		{
			Selected = default;
			foreach (Row<T> row in rows)
			{
				row.Highlighted = false;
			}
		}
	
		protected Table()
		{
			rows = new List<Row<T>>();
			data = new List<T>();
		}
	}
	
}