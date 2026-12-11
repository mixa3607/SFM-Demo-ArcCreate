using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class ContextMenuCategory : MonoBehaviour
{
	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private float baseHeight;

	[SerializeField]
	private RectTransform rect;

	public float BaseHeight => baseHeight;

	public void ResetSize()
	{
		rect.sizeDelta = new Vector2(0f, baseHeight);
	}

	public void ConfigureButton(ContextMenuButton button)
	{
		button.Rect.anchoredPosition = new Vector2(rect.rect.height, 0f);
		rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rect.rect.height + button.Rect.rect.height);
	}

	public void SetText(string i18nName)
	{
		text.text = I18n.S(i18nName);
	}
}
