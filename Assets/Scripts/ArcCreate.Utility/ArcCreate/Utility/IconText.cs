using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>I18n text that resizes its parent RectTransform width to the rendered text width plus a fixed spacing whenever the locale is applied.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class IconText : I18nText
	{
		/// <summary>RectTransform whose width is driven by the text's preferred width plus spacing.</summary>
		[SerializeField]
		private RectTransform parent;
	
		/// <summary>Extra horizontal padding reserved beyond the text's preferred width.</summary>
		[SerializeField]
		private float spacing;
	
		public override void ApplyLocale()
		{
			base.ApplyLocale();
			float preferredWidth = Text.preferredWidth;
			Vector2 sizeDelta = parent.sizeDelta;
			parent.sizeDelta = new Vector2(spacing + preferredWidth, sizeDelta.y);
		}
	
		/// <summary>Recomputes the parent width from the current text preferred width and spacing without changing the locale.</summary>
		public void UpdateSize()
		{
			float preferredWidth = Text.preferredWidth;
			Vector2 sizeDelta = parent.sizeDelta;
			parent.sizeDelta = new Vector2(spacing + preferredWidth, sizeDelta.y);
		}
	}
	
}