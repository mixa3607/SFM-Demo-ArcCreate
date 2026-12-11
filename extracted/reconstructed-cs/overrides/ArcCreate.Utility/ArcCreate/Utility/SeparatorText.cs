using UnityEngine;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class SeparatorText : I18nText
{
	[SerializeField]
	private RectTransform divideLine;

	[SerializeField]
	private float spacing;

	public override void ApplyLocale()
	{
		base.ApplyLocale();
		float preferredWidth = Text.preferredWidth;
		Vector2 offsetMax = divideLine.offsetMax;
		offsetMax.x = 0f - preferredWidth - spacing;
		divideLine.offsetMax = offsetMax;
	}
}
