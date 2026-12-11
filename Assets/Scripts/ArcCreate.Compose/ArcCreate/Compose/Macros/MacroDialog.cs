using System.Collections.Generic;
using ArcCreate.Compose.Components;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Modal dialog that instantiates widgets for a macro's declared DialogFields and completes the pending MacroRequest once the user confirms with all fields valid.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class MacroDialog : Dialog
	{
		[SerializeField]
		private Button confirmButton;
	
		[SerializeField]
		private Button cancelButton;
	
		[SerializeField]
		private RectTransform fieldParent;
	
		[SerializeField]
		private GameObject textFieldPrefab;
	
		[SerializeField]
		private GameObject dropdownFieldPrefab;
	
		[SerializeField]
		private GameObject descriptionFieldPrefab;
	
		[SerializeField]
		private GameObject checkboxFieldPrefab;
	
		[SerializeField]
		private TMP_Text tooltip;
	
		[SerializeField]
		private TMP_Text title;
	
		/// <summary>Maximum dialog height in pixels; the rebuilt layout is clamped to this value so long field lists scroll within the container.</summary>
		[SerializeField]
		private float maxHeight;
	
		/// <summary>Extra vertical padding in pixels added to the field container height when sizing the dialog.</summary>
		[SerializeField]
		private float fieldPaddingTotal;
	
		[SerializeField]
		private VerticalLayoutGroup fieldLayoutGroup;
	
		private readonly List<BaseField> currentFields = new List<BaseField>();
	
		/// <summary>Request awaiting completion; marked complete on confirm so MacroService's waiting caller can resume the Lua macro.</summary>
		private MacroRequest currentRequest;
	
		private RectTransform rect;
	
		public void SetTitle(string dialogTitle)
		{
			title.text = dialogTitle;
		}
	
		public override void Close()
		{
			DestroyFields();
			base.Close();
		}
	
		/// <summary>Destroys existing widgets and instantiates the matching prefab for each declared DialogField, wiring it to the shared tooltip and request.</summary>
		public void CreateFields(IEnumerable<DialogField> fields, MacroRequest request)
		{
			DestroyFields();
			foreach (DialogField field in fields)
			{
				GameObject prefab = null;
				switch (field.FieldType)
				{
					case DialogFieldType.TextField:
						prefab = textFieldPrefab;
						break;
					case DialogFieldType.Dropdown:
						prefab = dropdownFieldPrefab;
						break;
					case DialogFieldType.Checkbox:
						prefab = checkboxFieldPrefab;
						break;
					case DialogFieldType.Description:
						prefab = descriptionFieldPrefab;
						break;
				}
	
				GameObject fieldObject = Instantiate(prefab, fieldParent);
				BaseField component = fieldObject.GetComponent<BaseField>();
				component.SetupField(field, request);
				component.UpdateResult();
				component.Tooltip = tooltip;
				currentFields.Add(component);
			}
	
			RebuildLayout().Forget();
			currentRequest = request;
		}
	
		private void DestroyFields()
		{
			foreach (BaseField field in currentFields)
			{
				Destroy(field.gameObject);
			}
			currentFields.Clear();
		}
	
		private void Awake()
		{
			confirmButton.onClick.AddListener(OnConfirm);
			cancelButton.onClick.AddListener(OnCancel);
		}
	
		private void OnDestroy()
		{
			confirmButton.onClick.RemoveListener(OnConfirm);
			cancelButton.onClick.RemoveListener(OnCancel);
		}
	
		/// <summary>Re-validates every field and, only if all are valid, marks the request complete and closes the dialog.</summary>
		private void OnConfirm()
		{
			bool valid = true;
			foreach (BaseField field in currentFields)
			{
				field.UpdateResult();
				if (!field.IsFieldValid())
				{
					valid = false;
				}
			}
	
			RebuildLayout().Forget();
	
			if (valid)
			{
				currentRequest.Complete = true;
				Close();
			}
		}
	
		/// <summary>Recomputes the field container height from layout spacing and padding, then clamps the dialog to maxHeight.</summary>
		private async UniTask RebuildLayout()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(fieldParent);
			await UniTask.NextFrame();
	
			if (rect == null)
			{
				rect = GetComponent<RectTransform>();
			}
	
			float totalHeight = fieldLayoutGroup.padding.top;
			foreach (BaseField field in currentFields)
			{
				RectTransform fieldRect = field.GetComponent<RectTransform>();
				totalHeight += fieldRect.sizeDelta.y + fieldLayoutGroup.spacing;
			}
			totalHeight += fieldLayoutGroup.padding.bottom - fieldLayoutGroup.spacing;
			fieldParent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, totalHeight);
	
			rect.SetSizeWithCurrentAnchors(
				RectTransform.Axis.Vertical,
				Mathf.Min(maxHeight, fieldParent.sizeDelta.y + fieldPaddingTotal));
		}
	
		private void OnCancel()
		{
			Close();
		}
	}
	
}