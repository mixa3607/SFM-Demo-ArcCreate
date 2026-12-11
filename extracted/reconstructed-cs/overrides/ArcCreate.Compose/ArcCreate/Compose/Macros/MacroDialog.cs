using System.Collections.Generic;
using ArcCreate.Compose.Components;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros;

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

	[SerializeField]
	private float maxHeight;

	[SerializeField]
	private float fieldPaddingTotal;

	[SerializeField]
	private VerticalLayoutGroup fieldLayoutGroup;

	private readonly List<BaseField> currentFields = new List<BaseField>();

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
