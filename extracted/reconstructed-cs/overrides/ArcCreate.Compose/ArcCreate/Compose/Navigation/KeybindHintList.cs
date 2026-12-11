using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class KeybindHintList : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	private const float PaddingLeft = 5f;

	private readonly List<KeybindDisplay> keybindDisplays = new List<KeybindDisplay>();

	[SerializeField]
	private Pool<KeybindDisplay> keybindPool;

	[SerializeField]
	private GameObject keybindPrefab;

	[SerializeField]
	private GameObject keystrokePrefab;

	[SerializeField]
	private GameObject hintDisplay;

	[SerializeField]
	private RectTransform mainDisplayRect;

	[SerializeField]
	private float mainDisplayOffset;

	[SerializeField]
	private float baseScrollSensitivity = 1f;

	private RectTransform rect;

	private bool queueRebuild;

	private float offset;

	private bool enableDisplay = true;

	public bool EnableDisplay
	{
		get
		{
			return enableDisplay;
		}
		set
		{
			hintDisplay.SetActive(value && Settings.EnableKeybindHintDisplay.Value);
			enableDisplay = value;
		}
	}

	public void RebuildList()
	{
		if (gameObject.activeInHierarchy)
		{
			offset = 0f;
			RebuildListCore();
		}
		else
		{
			queueRebuild = true;
		}
	}

	public void OnScroll(PointerEventData eventData)
	{
		float scroll = eventData.scrollDelta.x;
		float y = eventData.scrollDelta.y;
		if (Mathf.Abs(scroll) <= Mathf.Abs(y))
		{
			scroll = y;
		}

		offset += scroll * Settings.ScrollSensitivityHorizontal.Value * baseScrollSensitivity;
		RebuildListCore();
	}

	private void RebuildListCore()
	{
		List<Keybind> keybindsToDisplay = Services.Navigation.GetKeybindsToDisplay();
		keybindPool.ReturnAll();
		keybindDisplays.Clear();

		float width = rect.rect.width;
		bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		bool altHeld = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
		bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

		offset = Mathf.Min(0f, offset);
		float position = offset + PaddingLeft;
		foreach (Keybind keybind in keybindsToDisplay)
		{
			if (shiftHeld && !IsModifier(keybind, KeyCode.LeftShift, KeyCode.RightShift))
			{
				continue;
			}

			if (altHeld && !IsModifier(keybind, KeyCode.LeftAlt, KeyCode.RightAlt))
			{
				continue;
			}

			if (ctrlHeld && !IsModifier(keybind, KeyCode.LeftControl, KeyCode.RightControl))
			{
				continue;
			}

			KeybindDisplay keybindDisplay = keybindPool.Get();
			keybindDisplay.SetKeybind(keybind);
			position += keybindDisplay.Size;
			if (position < 0f)
			{
				keybindPool.Return(keybindDisplay);
				continue;
			}

			keybindDisplay.SetPosition(position - keybindDisplay.Size);
			keybindDisplays.Add(keybindDisplay);
			if (position > width)
			{
				return;
			}
		}

		if (offset < 0f && width > position)
		{
			float shift = width - position;
			offset += shift;
			foreach (KeybindDisplay keybindDisplay in keybindDisplays)
			{
				keybindDisplay.SetPosition(keybindDisplay.Position + shift);
			}
		}
	}

	private void OnEnable()
	{
		if (queueRebuild)
		{
			if (gameObject.activeInHierarchy)
			{
				offset = 0f;
				RebuildListCore();
			}
			else
			{
				queueRebuild = true;
			}
		}
	}

	private void Awake()
	{
		rect = GetComponent<RectTransform>();
		Pools.New<KeystrokeDisplay>("KeystrokeDisplayPool", keystrokePrefab, transform, 32);
		keybindPool = Pools.New<KeybindDisplay>("KeybindDisplayPool", keybindPrefab, transform, 32);

		Settings.EnableKeybindHintDisplay.OnValueChanged.AddListener(OnDisplaySettings);
		bool value = Settings.EnableKeybindHintDisplay.Value;
		gameObject.SetActive(value);
		mainDisplayRect.offsetMin = new Vector2(0f, mainDisplayOffset + (value ? rect.rect.height : 0f));
	}

	private void OnDestroy()
	{
		Settings.EnableKeybindHintDisplay.OnValueChanged.RemoveListener(OnDisplaySettings);
	}

	private void OnDisplaySettings(bool shouldDisplay)
	{
		gameObject.SetActive(shouldDisplay);
		mainDisplayRect.offsetMin = new Vector2(0f, mainDisplayOffset + (shouldDisplay ? rect.rect.height : 0f));
	}

	private bool IsModifier(Keybind keybind, KeyCode leftMod, KeyCode rightMod)
	{
		Keystroke[] keystrokes = keybind.Keystrokes;
		if (keystrokes.Length != 0)
		{
			KeyCode[] modifiers = keystrokes[0].Modifiers;
			for (int i = 0; i < modifiers.Length; i++)
			{
				if (modifiers[i] == leftMod || modifiers[i] == rightMod)
				{
					return true;
				}
			}
		}

		return false;
	}
}
