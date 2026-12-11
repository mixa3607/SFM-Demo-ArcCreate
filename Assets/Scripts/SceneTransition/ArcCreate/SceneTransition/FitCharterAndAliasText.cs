using ArcCreate.Utility.Animation;
using TMPro;
using UnityEngine;

namespace ArcCreate.SceneTransition
{
	/// <summary>Resizes a charter/alias label rect to fit the current StringSO values whenever either source changes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class FitCharterAndAliasText : MonoBehaviour
	{
		[SerializeField]
		private Vector2 padding;
	
		/// <summary>Upper clamp bounds on the fitted rect's width and height.</summary>
		[SerializeField]
		private Vector2 maxSize;
	
		/// <summary>Lower clamp bounds on the fitted rect's width and height.</summary>
		[SerializeField]
		private Vector2 minSize;
	
		/// <summary>Extra vertical space reserved for the alias label above the charter text.</summary>
		[SerializeField]
		private float aliasLabelHeight;
	
		[SerializeField]
		private RectTransform rect;
	
		[SerializeField]
		private RectSizeAnimator animator;
	
		[SerializeField]
		private StringSO charterSO;
	
		[SerializeField]
		private StringSO aliasSO;
	
		[SerializeField]
		private TMP_Text charterText;
	
		[SerializeField]
		private TMP_Text aliasText;
	
		[SerializeField]
		private RectTransform charterRect;
	
		[SerializeField]
		private RectTransform aliasRect;
	
		/// <summary>Recomputes the rect size from the current charter and alias StringSO values; the callback argument is unused.</summary>
		protected void OnTextChange(string changedValue)
		{
			if (!string.IsNullOrEmpty(charterSO.Value))
			{
				rect.gameObject.SetActive(value: true);
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxSize.x);
				charterText.text = charterSO.Value;
				float charterWidth = Mathf.Min(charterText.preferredWidth, maxSize.x - padding.x);
				float aliasWidth;
				if (!string.IsNullOrEmpty(aliasSO.Value))
				{
					aliasRect.gameObject.SetActive(value: true);
					aliasText.text = aliasSO.Value;
					aliasWidth = Mathf.Min(aliasText.preferredWidth, maxSize.x - padding.x);
				}
				else
				{
					aliasRect.gameObject.SetActive(value: false);
					aliasWidth = 0f;
				}
				float width = Mathf.Max(charterWidth, aliasWidth);
				width = Mathf.Clamp(width, minSize.x, maxSize.x);
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
				charterText.text = charterSO.Value;
				aliasText.text = aliasSO.Value ?? string.Empty;
				float height = charterText.preferredHeight;
				float aliasHeight = 0f;
				if (!string.IsNullOrEmpty(aliasSO.Value))
				{
					aliasHeight = aliasText.preferredHeight + aliasLabelHeight;
				}
				height = height + aliasHeight + padding.y;
				height = Mathf.Clamp(height, minSize.y, maxSize.y);
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
				aliasRect.offsetMax = new Vector2(aliasRect.offsetMax.x, 0f - charterText.preferredHeight);
				if (animator != null)
				{
					animator.SetDefaultSize(new Vector2(width, height));
				}
			}
			else
			{
				rect.gameObject.SetActive(value: false);
			}
		}
	
		private void Awake()
		{
			charterSO.OnValueChange.AddListener(OnTextChange);
			aliasSO.OnValueChange.AddListener(OnTextChange);
			OnTextChange(string.Empty);
		}
	
		private void OnDestroy()
		{
			charterSO.OnValueChange.RemoveListener(OnTextChange);
			aliasSO.OnValueChange.RemoveListener(OnTextChange);
		}
	}
	
}