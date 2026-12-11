using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class ContextMenuButton : MonoBehaviour
{
	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private Button button;

	[SerializeField]
	private RectTransform rect;

	private IAction action;

	private ContextMenu menu;

	public float Width { get; private set; }

	public RectTransform Rect => rect;

	public void Setup(IAction action, ContextMenu menu)
	{
		this.action = action;
		this.menu = menu;
		string i18nName = action.I18nName;
		string localizedName = I18n.S(i18nName);
		text.text = localizedName;
		Width = text.GetPreferredValues(localizedName).x;
	}

	private void OnClick()
	{
		if (Services.Navigation.ShouldExecute(action))
		{
			action.Execute();
			menu.CloseContextMenu();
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
}
