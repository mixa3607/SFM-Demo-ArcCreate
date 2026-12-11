using System.Threading;
using ArcCreate.Utility.InfiniteScroll;
using Cysharp.Threading.Tasks;
using Google.MaterialDesign.Icons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class MacroCell : Cell
{
	[SerializeField]
	private MaterialIcon icon;

	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private RectTransform rect;

	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private Button button;

	[SerializeField]
	private string folderIcon;

	[SerializeField]
	private float indentWidth;

	[SerializeField]
	private float offsetMinWithIcon;

	[SerializeField]
	private float offsetMinWithoutIcon;

	private string macroId;

	private bool isFolder;

	public override UniTask LoadCellFully(CellData cellData, CancellationToken cancellationToken)
	{
		return default;
	}

	public override void SetCellData(CellData cellData)
	{
		MacroDefinition macro = (MacroDefinition)cellData;
		macroId = macro.Id;
		text.text = macro.Name;
		isFolder = macro.Callback == null;
		string iconUnicode;
		bool showIcon;
		if (macro.Icon != null)
		{
			iconUnicode = macro.Icon;
			showIcon = true;
		}
		else
		{
			iconUnicode = folderIcon;
			showIcon = isFolder;
		}
		icon.iconUnicode = iconUnicode;
		icon.gameObject.SetActive(showIcon);
		float offsetMinX = (showIcon ? offsetMinWithIcon : offsetMinWithoutIcon);
		rect.offsetMin = new Vector2(offsetMinX, rect.offsetMin.y);
		content.anchorMin = Vector2.zero;
		content.anchorMax = Vector2.one;
		content.offsetMin = new Vector2(HierarchyData.IndentDepth * indentWidth, 0f);
		content.offsetMax = Vector2.zero;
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
		if (isFolder)
		{
			ToggleCollapse();
			MacroDefinition.ToggleCollapseByDefault(macroId);
		}
		else
		{
			Services.Macros.RunMacro(macroId);
		}
	}
}
