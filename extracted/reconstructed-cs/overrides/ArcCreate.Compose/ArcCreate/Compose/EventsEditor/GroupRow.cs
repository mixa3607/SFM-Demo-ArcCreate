using System;
using System.Collections.Generic;
using ArcCreate.ChartFormat;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class GroupRow : Row<TimingGroup>, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private GameObject highlight;

	[SerializeField]
	private GameObject clickBlocker;

	[SerializeField]
	private TMP_InputField nameField;

	[SerializeField]
	private TMP_Text fileText;

	[SerializeField]
	private TMP_InputField propertiesField;

	[SerializeField]
	private Toggle visibilityButton;

	private string previousNameDisplay;

	public override bool Highlighted
	{
		get
		{
			return highlight.activeSelf;
		}
		set
		{
			highlight.SetActive(value);
			clickBlocker.SetActive(!value);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (base.Reference != null)
		{
			base.Table.Selected = base.Reference;
			Values.EditingTimingGroup.Value = base.Reference.GroupNumber;
		}
	}

	public override void RemoveReference()
	{
		base.Reference = null;
		nameField.gameObject.SetActive(false);
		fileText.gameObject.SetActive(false);
		propertiesField.gameObject.SetActive(false);
		visibilityButton.gameObject.SetActive(false);
		highlight.SetActive(false);
	}

	public override void SetInteractable(bool interactable)
	{
		nameField.interactable = interactable;
		propertiesField.interactable = interactable;
		visibilityButton.interactable = interactable;
		if (base.Reference != null)
		{
			if (base.Reference.GroupNumber == 0 || !base.Reference.GroupProperties.Editable)
			{
				nameField.interactable = false;
				propertiesField.interactable = false;
			}
		}
		if (!interactable)
		{
			highlight.SetActive(false);
		}
	}

	public override void SetReference(TimingGroup datum)
	{
		base.Reference = datum;
		propertiesField.text = datum.GroupProperties.ToRaw().ToStringWithoutName();
		nameField.gameObject.SetActive(true);
		fileText.gameObject.SetActive(true);
		propertiesField.gameObject.SetActive(true);
		visibilityButton.gameObject.SetActive(true);
		visibilityButton.isOn = base.Reference.IsVisible;
		highlight.SetActive(base.Reference.GroupNumber == Values.EditingTimingGroup.Value);
		if (base.Reference.GroupNumber != 0)
		{
			if (!string.IsNullOrEmpty(base.Reference.GroupProperties.Name))
			{
				nameField.text = string.Format("{0} ({1})", base.Reference.GroupProperties.Name, base.Reference.GroupNumber);
			}
			else
			{
				nameField.text = string.Format("Group {0}", base.Reference.GroupNumber);
			}
		}
		else
		{
			nameField.text = "Base group";
			propertiesField.gameObject.SetActive(false);
		}
		previousNameDisplay = nameField.text;
		fileText.text = base.Reference.GroupProperties.FileName;
	}

	private void Awake()
	{
		nameField.onEndEdit.AddListener(OnName);
		propertiesField.onEndEdit.AddListener(OnProperties);
		visibilityButton.onValueChanged.AddListener(OnVisiblity);
		nameField.onSelect.AddListener(OnNameSelect);
	}

	private void OnDestroy()
	{
		nameField.onEndEdit.RemoveListener(OnName);
		propertiesField.onEndEdit.RemoveListener(OnProperties);
		visibilityButton.onValueChanged.RemoveListener(OnVisiblity);
		nameField.onSelect.RemoveListener(OnNameSelect);
	}

	private void OnNameSelect(string arg)
	{
		nameField.text = base.Reference.GroupProperties.Name ?? string.Empty;
	}

	private void OnName(string value)
	{
		if (value == previousNameDisplay)
		{
			return;
		}
		Values.ProjectModified = true;
		string text = value.Trim().Replace("=", string.Empty).Replace(",", string.Empty).Replace("\"", string.Empty);
		RawTimingGroup raw = base.Reference.GroupProperties.ToRaw();
		GroupProperties groupProperties = new GroupProperties(raw);
		if (!string.IsNullOrEmpty(text))
		{
			groupProperties.Name = text;
			nameField.text = string.Format("{0} ({1})", base.Reference.GroupProperties.Name, base.Reference.GroupNumber);
		}
		else
		{
			groupProperties.Name = null;
			nameField.text = string.Format("Group {0}", base.Reference.GroupNumber);
		}
		previousNameDisplay = nameField.text;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Number", base.Reference.GroupNumber);
		string text2 = I18n.S("Compose.Notify.GroupTable.EditGroup", dictionary);
		EditTimingGroupProperitesCommand command = new EditTimingGroupProperitesCommand(text2, base.Reference, groupProperties);
		Services.History.AddCommand(command);
		((GroupTable)base.Table).UpdateEditingGroupField();
	}

	private void OnProperties(string value)
	{
		Result<RawTimingGroup, ChartError> result = RawTimingGroup.Parse(value);
		Func<ChartError, RawTimingGroup> errorHandler = (ChartError e) =>
		{
			propertiesField.text = base.Reference.GroupProperties.ToRaw().ToStringWithoutName();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Message", e);
			throw new ComposeException(I18n.S("Compose.Exception.InvalidGroupProperties", dictionary));
		};
		RawTimingGroup rawTimingGroup = result.UnwrapOrElse(errorHandler);
		rawTimingGroup.File = base.Reference.GroupProperties.FileName;
		rawTimingGroup.Name = base.Reference.GroupProperties.Name;
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2.Add("Number", base.Reference.GroupNumber);
		string text = I18n.S("Compose.Notify.GroupTable.EditGroup", dictionary2);
		GroupProperties properties = new GroupProperties(rawTimingGroup);
		EditTimingGroupProperitesCommand command = new EditTimingGroupProperitesCommand(text, base.Reference, properties);
		Services.History.AddCommand(command);
		Values.ProjectModified = true;
		Values.OnEditAction?.Invoke();
		propertiesField.text = base.Reference.GroupProperties.ToRaw().ToStringWithoutName();
	}

	private void OnVisiblity(bool vis)
	{
		base.Reference.IsVisible = vis;
	}
}
