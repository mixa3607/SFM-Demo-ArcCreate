using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Components;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Floating table popup for picking a timing group by number or name, notifying listeners of selection changes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class TimingGroupPicker : Table<TimingGroup>
	{
		[SerializeField]
		private Button closeButton;
	
		[SerializeField]
		private GameObject window;
	
		[SerializeField]
		private RectTransform canvasRect;
	
		[SerializeField]
		private float minDistanceFromBorder;
	
		[SerializeField]
		private TMP_InputField numberField;
	
		[SerializeField]
		private TMP_Text title;
	
		[SerializeField]
		private GameObject titleFrame;
	
		private RectTransform rect;
	
		public Action<TimingGroup> OnValueChanged { get; set; }
	
		public Action<TimingGroup> OnEndEdit { get; set; }
	
		public TimingGroup Value { get; private set; }
	
		public object Owner { get; private set; }
	
		public bool IsCursorHovering
		{
			get
			{
				GameObject gameObject = base.gameObject;
				bool activeInHierarchy = gameObject.activeInHierarchy;
				if (!activeInHierarchy)
				{
					return activeInHierarchy;
				}
				return RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, null);
			}
		}
	
		public void OpenAt(Vector2 screenPosition, int? defaultTg, string title, object caller)
		{
			window.SetActive(value: true);
			Owner = caller;
			closeButton.gameObject.SetActive(value: true);
			EventSystem.current.SetSelectedGameObject(base.gameObject);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out var localPoint);
			titleFrame.SetActive(!string.IsNullOrEmpty(title));
			this.title.text = title;
			float canvasWidth = canvasRect.rect.width;
			float canvasHeight = canvasRect.rect.height;
			float windowWidth = rect.rect.width;
			float windowHeight = rect.rect.height;
			Vector2 pivot = rect.pivot;
			float minX = (0f - canvasWidth * 0.5f) + minDistanceFromBorder + pivot.x * windowWidth;
			float maxX = canvasWidth * 0.5f - minDistanceFromBorder - (1f - pivot.x) * windowWidth;
			float minY = (0f - canvasHeight * 0.5f) + minDistanceFromBorder + pivot.y * windowHeight;
			float maxY = canvasHeight * 0.5f - minDistanceFromBorder - (1f - pivot.y) * windowHeight;
			Vector2 anchoredPosition = default(Vector2);
			if (minX > localPoint.x)
			{
				anchoredPosition.x = minX;
			}
			else if (localPoint.x > maxX)
			{
				anchoredPosition.x = maxX;
			}
			else
			{
				anchoredPosition.x = localPoint.x;
			}
			if (minY > localPoint.y)
			{
				anchoredPosition.y = minY;
			}
			else if (localPoint.y > maxY)
			{
				anchoredPosition.y = maxY;
			}
			else
			{
				anchoredPosition.y = localPoint.y;
			}
			rect.anchoredPosition = anchoredPosition;
			if (defaultTg.HasValue)
			{
				TimingGroup timingGroup = Services.Gameplay.Chart.GetTimingGroup(defaultTg.Value);
				if (!timingGroup.GroupProperties.Editable)
				{
					timingGroup = Services.Gameplay.Chart.GetTimingGroup(0);
				}
				Value = timingGroup;
				numberField.text = timingGroup.GroupNumber.ToString();
				BuildTable(numberField.text);
			}
			EventSystem.current.SetSelectedGameObject(numberField.gameObject);
		}
	
		public void SetValue(TimingGroup value)
		{
			Value = value;
			numberField.text = value.GroupNumber.ToString();
			BuildTable(numberField.text);
			OnValueChanged?.Invoke(Selected);
			OnEndEdit?.Invoke(Selected);
		}
	
		public void SetValueWithoutNotify(TimingGroup value)
		{
			Value = value;
			numberField.text = value.GroupNumber.ToString();
			BuildTable(numberField.text);
		}
	
		public void CloseWindow()
		{
			window.SetActive(value: false);
		}
	
		protected override void Awake()
		{
			base.Awake();
			numberField.onValueChanged.AddListener(OnNumberFieldChange);
			numberField.onSubmit.AddListener(OnNumberFieldSubmit);
			numberField.onDeselect.AddListener(OnNumberFieldDeselect);
			numberField.onEndEdit.AddListener(OnNumberFieldEndEdit);
			(rect = window.GetComponent<RectTransform>()).anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			closeButton.onClick.AddListener(CloseWindow);
		}
	
		protected override void OnDestroy()
		{
			base.OnDestroy();
			numberField.onValueChanged.RemoveListener(OnNumberFieldChange);
			numberField.onSubmit.RemoveListener(OnNumberFieldSubmit);
			numberField.onDeselect.RemoveListener(OnNumberFieldDeselect);
			numberField.onEndEdit.RemoveListener(OnNumberFieldEndEdit);
			closeButton.onClick.RemoveListener(CloseWindow);
		}
	
		/// <summary>Closes the window on deselect unless the pointer is still over the popup.</summary>
		private void OnNumberFieldDeselect(string inputText)
		{
			GameObject gameObject = base.gameObject;
			if (gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, null))
			{
				return;
			}
			window.SetActive(value: false);
			if (Selected != null)
			{
				OnEndEdit?.Invoke(Selected);
			}
		}
	
		private void OnNumberFieldEndEdit(string inputText)
		{
			window.SetActive(value: false);
		}
	
		private void OnNumberFieldChange(string inputText)
		{
			BuildTable(inputText);
			if (Selected != null)
			{
				OnValueChanged?.Invoke(Selected);
			}
		}
	
		private void OnNumberFieldSubmit(string inputText)
		{
			window.SetActive(value: false);
			if (Selected != null)
			{
				OnEndEdit?.Invoke(Selected);
			}
		}
	
		/// <summary>Filters editable timing groups by numeric group number or name substring, then syncs the selection.</summary>
		private void BuildTable(string query)
		{
			if (Evaluator.TryInt(query, out var value))
			{
				List<TimingGroup> editableGroups = Services.Gameplay.Chart.TimingGroups.Where((TimingGroup tg) => tg.GroupProperties.Editable).ToList();
				SetData(editableGroups);
				foreach (TimingGroup timingGroup in Data)
				{
					if (timingGroup.GroupNumber == value)
					{
						Selected = timingGroup;
						Value = Selected;
					}
				}
			}
			else
			{
				List<TimingGroup> matchingGroups = Services.Gameplay.Chart.TimingGroups.Where((TimingGroup tg) => tg.GroupProperties.Editable && tg.GroupProperties.Name != null && tg.GroupProperties.Name.Contains(query)).ToList();
				SetData(matchingGroups);
			}
			if (!Data.Contains(Value))
			{
				Selected = ((Data.Count > 0) ? Data[0] : null);
				Value = Selected;
			}
			else
			{
				Selected = Value;
			}
			if (Selected != null)
			{
				JumpTo(IndexOf(Selected));
			}
		}
	}
	
}