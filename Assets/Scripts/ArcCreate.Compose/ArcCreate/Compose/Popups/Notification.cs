using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Toast-style popup displayed by PopupsService.Notify, fading out after a delay and expanding to full text on pointer hover.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class Notification : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private GameObject infoIcon;
	
		[SerializeField]
		private Color infoColor;
	
		[SerializeField]
		private GameObject warningIcon;
	
		[SerializeField]
		private Color warningColor;
	
		[SerializeField]
		private GameObject errorIcon;
	
		[SerializeField]
		private Color errorColor;
	
		[SerializeField]
		private Image background;
	
		[SerializeField]
		private Image hoverBackground;
	
		[SerializeField]
		private TMP_Text mainText;
	
		[SerializeField]
		private TMP_Text fullText;
	
		/// <summary>Vertical padding added above and below the estimated full text height.</summary>
		[SerializeField]
		private float padding = 3f;
	
		/// <summary>Upper bound on the hover popup height, clamping long notification text.</summary>
		[SerializeField]
		private float maxHeight = 400f;
	
		[SerializeField]
		private RectTransform showOnHover;
	
		[SerializeField]
		private CanvasGroup canvasGroup;
	
		private const float FadeDuration = 1f;
	
		/// <summary>Seconds of idle time before the notification begins fading out.</summary>
		private const float FadeDelay = 10f;
	
		private RectTransform mainTextRect;
	
		private bool Overflow
		{
			get
			{
				if (mainText.preferredWidth > mainTextRect.rect.width)
				{
					return true;
				}
				return mainText.preferredHeight > mainTextRect.rect.height;
			}
		}
	
		private Severity Severity
		{
			set
			{
				infoIcon.SetActive(value: false);
				warningIcon.SetActive(value: false);
				errorIcon.SetActive(value: false);
				switch (value)
				{
				case Severity.Info:
					infoIcon.SetActive(value: true);
					background.color = infoColor;
					hoverBackground.color = infoColor;
					break;
				case Severity.Warning:
					warningIcon.SetActive(value: true);
					background.color = warningColor;
					hoverBackground.color = warningColor;
					break;
				case Severity.Error:
					errorIcon.SetActive(value: true);
					background.color = errorColor;
					hoverBackground.color = errorColor;
					break;
				}
			}
		}
	
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!(mainText.preferredWidth > mainTextRect.rect.width) && !(mainText.preferredHeight > mainTextRect.rect.height))
			{
				return;
			}
			showOnHover.gameObject.SetActive(value: true);
			canvasGroup.alpha = 1f;
			canvasGroup.DOKill();
		}
	
		public void OnPointerExit(PointerEventData eventData)
		{
			showOnHover.gameObject.SetActive(value: false);
			canvasGroup.alpha = 1f;
			canvasGroup.DOKill();
			canvasGroup.DOFade(0f, 1f).SetDelay(10f);
		}
	
		/// <summary>Shows the notification with the given severity, sizes the hover panel to the text, and restarts the fade-out sequence.</summary>
		public void SetContent(Severity severity, string content)
		{
			base.gameObject.SetActive(value: true);
			Severity = severity;
			mainText.text = content;
			fullText.text = content;
			showOnHover.gameObject.SetActive(value: true);
			float width = showOnHover.sizeDelta.x;
			float height = Mathf.Min(padding + padding + fullText.preferredHeight, maxHeight);
			showOnHover.sizeDelta = new Vector2(width, height);
			showOnHover.gameObject.SetActive(value: false);
			canvasGroup.alpha = 1f;
			canvasGroup.DOKill();
			canvasGroup.DOFade(0f, 1f).SetDelay(10f).OnComplete(OnFadeComplete);
		}
	
		private void OnFadeComplete()
		{
			base.gameObject.SetActive(value: false);
		}
	
		private void Awake()
		{
			base.gameObject.SetActive(value: false);
			mainText.text = string.Empty;
			fullText.text = string.Empty;
			mainTextRect = mainText.GetComponent<RectTransform>();
			EasterEggs.AddAffectedByColor(background);
		}
	}
	
}