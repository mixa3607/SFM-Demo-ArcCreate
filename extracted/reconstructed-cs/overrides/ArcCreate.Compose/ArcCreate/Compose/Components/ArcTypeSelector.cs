using System;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class ArcTypeSelector : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private Sprite[] sprites;

	private ArcLineType value;

	private ArcTypePickerWindow window;

	public ArcLineType Value => value;

	public event Action<ArcLineType> OnTypeChanged;

	public void SetValueWithoutNotify(ArcLineType type)
	{
		value = type;
		SetPreview(type);
	}

	public void SetValue(ArcLineType type)
	{
		value = type;
		SetPreview(type);
		if (OnTypeChanged != null)
		{
			OnTypeChanged(type);
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		Vector2 screenPosition = eventData.position;
		ArcTypePickerWindow picker = Services.Popups.OpenArcTypePicker(screenPosition, value, this);
		window = picker;
		picker.OnTypeChanged = OnWindow;
	}

	private void OnWindow(ArcLineType type)
	{
		value = type;
		SetPreview(type);
		if (OnTypeChanged != null)
		{
			OnTypeChanged(type);
		}
	}

	private void SetPreview(ArcLineType type)
	{
		if (type != ArcLineType.Unknown)
		{
			image.sprite = sprites[(int)type];
			image.gameObject.SetActive(true);
			text.text = type.ToString();
		}
		else
		{
			image.sprite = null;
			image.gameObject.SetActive(false);
			text.text = I18n.S("Compose.UI.Inspector.Mixed");
		}

		if (window != null && window.Owner == this)
		{
			window.SetTypeWithoutNotify(type);
		}
	}
}
