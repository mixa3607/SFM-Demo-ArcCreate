using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Renders a single keystroke's modifier sequence and key icon into a pooled hint, computing its width for KeybindDisplay layout.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class KeystrokeDisplay : MonoBehaviour
	{
		private const float TotalPadding = 10f;
	
		private const float MouseIconWidth = 10f;
	
		private readonly char[] chars = new char[32];
	
		[SerializeField]
		private Image mouseHint;
	
		[SerializeField]
		private TMP_Text keyText;
	
		[SerializeField]
		private KeystrokeSprites sprites;
	
		[SerializeField]
		private RectTransform rectTransform;
	
		public float Size { get; private set; }
	
		public void SetPosition(float x)
		{
			Vector2 position = rectTransform.anchoredPosition;
			position.x = x;
			rectTransform.anchoredPosition = position;
		}
	
		public void SetKeystroke(Keystroke keystroke)
		{
			bool hasCtrl = false;
			bool hasShift = false;
			bool hasAlt = false;
			foreach (KeyCode modifier in keystroke.Modifiers)
			{
				hasCtrl |= modifier == KeyCode.LeftControl || modifier == KeyCode.RightControl;
				hasShift |= modifier == KeyCode.LeftShift || modifier == KeyCode.RightShift;
				hasAlt |= modifier == KeyCode.LeftAlt || modifier == KeyCode.RightAlt;
			}
	
			int length = 0;
			bool hasModifier = false;
			if (hasCtrl)
			{
				length = AddChars("Ctrl", length);
				hasModifier = true;
			}
			if (hasShift)
			{
				if (hasModifier)
				{
					chars[length++] = '+';
				}
				length = AddChars("Shift", length);
				hasModifier = true;
			}
			if (hasAlt)
			{
				if (hasModifier)
				{
					chars[length++] = '+';
				}
				length = AddChars("Alt", length);
				hasModifier = true;
			}
			if (hasModifier)
			{
				chars[length++] = '+';
			}
	
			switch (keystroke.Key)
			{
			case KeyCode.Mouse0:
				mouseHint.sprite = sprites.LeftMouseSprite;
				break;
			case KeyCode.Mouse1:
				mouseHint.sprite = sprites.RightMouseSprite;
				break;
			case KeyCode.Mouse2:
				mouseHint.sprite = sprites.MidMouseSprite;
				break;
			default:
				length = AddChars(KeybindUtils.GetString(keystroke.Key), length);
				break;
			}
	
			bool isMouse = keystroke.Key == KeyCode.Mouse0 || keystroke.Key == KeyCode.Mouse1 || keystroke.Key == KeyCode.Mouse2;
			keyText.SetCharArray(chars, 0, length);
			mouseHint.gameObject.SetActive(isMouse);
			float size = keyText.preferredWidth + TotalPadding + (isMouse ? MouseIconWidth : 0f);
			Size = size;
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		}
	
		/// <summary>Appends characters to the shared buffer at the given offset, stopping at buffer capacity and returning the new write position.</summary>
		private int AddChars(string text, int start)
		{
			int i = 0;
			while (i < text.Length)
			{
				if (i + start >= chars.Length)
				{
					return i + start;
				}
				chars[i + start] = text[i];
				i++;
			}
			return text.Length + start;
		}
	
		private string KeyToString(KeyCode key)
		{
			return KeybindUtils.GetString(key);
		}
	}
	
}