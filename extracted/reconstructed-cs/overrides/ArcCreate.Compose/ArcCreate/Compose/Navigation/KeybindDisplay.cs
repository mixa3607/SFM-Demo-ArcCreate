using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class KeybindDisplay : MonoBehaviour
{
	private const float TotalPadding = 22f;

	private readonly List<KeystrokeDisplay> keystrokes = new List<KeystrokeDisplay>();

	[SerializeField]
	private Transform keyHint;

	[SerializeField]
	private Pool<KeystrokeDisplay> keystrokePool;

	[SerializeField]
	private RectTransform actionTextRect;

	[SerializeField]
	private TMP_Text actionText;

	[SerializeField]
	private RectTransform rectTransform;

	public float Size { get; set; }

	public float Position => rectTransform.anchoredPosition.x;

	public void SetPosition(float x)
	{
		rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
	}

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
