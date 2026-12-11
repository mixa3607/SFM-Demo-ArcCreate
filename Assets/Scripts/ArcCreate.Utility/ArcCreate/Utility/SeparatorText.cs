using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>I18n label that keeps a trailing divider line pinned to the left of the localized text after every locale change.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class SeparatorText : I18nText
	{
		/// <summary>Divider rect whose right edge (offsetMax.x) is shifted left by the text width plus spacing.</summary>
		[SerializeField]
		private RectTransform divideLine;
	
		/// <summary>Gap in canvas units between the localized text and the divider line.</summary>
		[SerializeField]
		private float spacing;
	
		/// <summary>Refreshes the localized text, then repositions the divider to follow the new preferred width.</summary>
		public override void ApplyLocale()
		{
			base.ApplyLocale();
			float preferredWidth = Text.preferredWidth;
			Vector2 offsetMax = divideLine.offsetMax;
			offsetMax.x = 0f - preferredWidth - spacing;
			divideLine.offsetMax = offsetMax;
		}
	}
	
}