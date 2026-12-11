using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Horizontal hint row that lays out the keystroke displays for one Keybind followed by its localized action name; pooled and positioned by KeybindHintList.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class KeybindDisplay : MonoBehaviour
	{
		/// <summary>Fixed horizontal padding added to the measured text and keystroke widths when computing the row size.</summary>
		private const float TotalPadding = 22f;
	
		private readonly List<KeystrokeDisplay> keystrokes = new List<KeystrokeDisplay>();
	
		/// <summary>Parent transform under which pooled keystroke displays are placed, so their widths can be measured.</summary>
		[SerializeField]
		private Transform keyHint;
	
		/// <summary>Pool of keystroke displays, resolved from Pools by name in Awake and shared with KeybindHintList's registration.</summary>
		[SerializeField]
		private Pool<KeystrokeDisplay> keystrokePool;
	
		[SerializeField]
		private RectTransform actionTextRect;
	
		[SerializeField]
		private TMP_Text actionText;
	
		[SerializeField]
		private RectTransform rectTransform;
	
		/// <summary>Full row width (keystroke widths + action text width + TotalPadding) as measured by the last SetKeybind call.</summary>
		public float Size { get; set; }
	
		/// <summary>Current horizontal anchored position, read by KeybindHintList when shifting already-placed rows.</summary>
		public float Position => rectTransform.anchoredPosition.x;
	
		/// <summary>Moves the row horizontally while preserving its vertical anchored position.</summary>
		public void SetPosition(float x)
		{
			rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
		}
	
		/// <summary>Recycles previous keystroke displays, builds one display per keystroke laid out left to right, and resizes the row to fit the localized action name.</summary>
		public void SetKeybind(Keybind keybind)
		{
			foreach (KeystrokeDisplay keystroke in keystrokes)
			{
				keystrokePool.Return(keystroke);
			}
			keystrokes.Clear();
			float offset = 0f;
			for (int i = 0; i < keybind.Keystrokes.Length; i++)
			{
				Keystroke keystroke = keybind.Keystrokes[i];
				KeystrokeDisplay keystrokeDisplay = keystrokePool.Get(keyHint);
				keystrokeDisplay.SetKeystroke(keystroke);
				keystrokeDisplay.SetPosition(offset);
				keystrokes.Add(keystrokeDisplay);
				offset += keystrokeDisplay.Size;
			}
			actionText.text = I18n.S(keybind.Action.I18nName);
			Size = actionText.preferredWidth + offset + TotalPadding;
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Size);
		}
	
		private void Awake()
		{
			keystrokePool = Pools.Get<KeystrokeDisplay>("KeystrokeDisplayPool");
		}
	}
	
}