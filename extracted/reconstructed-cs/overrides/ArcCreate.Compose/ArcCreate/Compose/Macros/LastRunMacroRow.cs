using ArcCreate.Compose.Components;
using Google.MaterialDesign.Icons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class LastRunMacroRow : Row<MacroDefinition>
{
	[SerializeField]
	private MaterialIcon icon;

	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private Button button;

	[SerializeField]
	private RectTransform textRect;

	[SerializeField]
	private float offsetMinWithIcon;

	[SerializeField]
	private float offsetMinWithoutIcon;

	private string macroId;

	public override bool Highlighted { get; set; }

	public override void RemoveReference()
	{
		macroId = null;
		text.text = string.Empty;
		icon.gameObject.SetActive(value: false);
	}

	public override void SetInteractable(bool interactable)
	{
		button.interactable = interactable;
	}

	public override void SetReference(MacroDefinition datum)
	{
		macroId = datum.Id;
		text.text = datum.Name;
		if (datum.Icon == null)
		{
			icon.gameObject.SetActive(value: false);
			Vector2 offsetMin = textRect.offsetMin;
			offsetMin.x = offsetMinWithoutIcon;
			textRect.offsetMin = offsetMin;
		}
		else
		{
			icon.iconUnicode = datum.Icon;
			icon.gameObject.SetActive(value: true);
			Vector2 offsetMin = textRect.offsetMin;
			offsetMin.x = offsetMinWithIcon;
			textRect.offsetMin = offsetMin;
		}
	}

	private void Awake()
	{
		button.onClick.AddListener(OnClick);
	}

	private void OnDestroy()
	{
		button.onClick.RemoveListener(OnClick);
	}

	private void OnClick()
	{
		Services.Macros.RunMacro(macroId);
	}
}
