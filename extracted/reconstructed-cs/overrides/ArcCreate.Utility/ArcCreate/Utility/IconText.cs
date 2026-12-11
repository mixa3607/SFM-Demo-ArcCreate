using UnityEngine;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class IconText : I18nText
{
	[SerializeField]
	private RectTransform parent;

	[SerializeField]
	private float spacing;

	public override void ApplyLocale()
	{
		base.ApplyLocale();
		float preferredWidth = Text.preferredWidth;
		Vector2 sizeDelta = parent.sizeDelta;
		parent.sizeDelta = new Vector2(spacing + preferredWidth, sizeDelta.y);
	}

	public void UpdateSize()
	{
		float preferredWidth = Text.preferredWidth;
		Vector2 sizeDelta = parent.sizeDelta;
		parent.sizeDelta = new Vector2(spacing + preferredWidth, sizeDelta.y);
	}
}
