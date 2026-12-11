using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>A context-menu section that stacks its buttons vertically and grows its height as buttons are added by ContextMenu.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ContextMenuCategory : MonoBehaviour
	{
		/// <summary>Localized header label showing the category name.</summary>
		[SerializeField]
		private TMP_Text text;
	
		/// <summary>Height of the category header before any buttons are attached; also the height restored by ResetSize.</summary>
		[SerializeField]
		private float baseHeight;
	
		/// <summary>RectTransform resized vertically to fit the header plus all stacked buttons.</summary>
		[SerializeField]
		private RectTransform rect;
	
		public float BaseHeight => baseHeight;
	
		/// <summary>Restores the category height to baseHeight with zero width before buttons are re-laid out.</summary>
		public void ResetSize()
		{
			rect.sizeDelta = new Vector2(0f, baseHeight);
		}
	
		/// <summary>Positions the button just below the current content and expands the category rect to include it.</summary>
		public void ConfigureButton(ContextMenuButton button)
		{
			button.Rect.anchoredPosition = new Vector2(rect.rect.height, 0f);
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rect.rect.height + button.Rect.rect.height);
		}
	
		/// <summary>Sets the header text to the localized form of the given i18n key.</summary>
		public void SetText(string i18nName)
		{
			text.text = I18n.S(i18nName);
		}
	}
	
}