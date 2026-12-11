using System;
using System.Runtime.CompilerServices;
using ArcCreate.Compose.Popups;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 1)]
public class ColorInputField : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	[SerializeField]
	private Image colorPreview;

	[SerializeField]
	private Image colorWithAlphaPreview;

	[SerializeField]
	private Color currentColor;

	[CompilerGenerated]
	private Action<Color> m_OnValueChange;

	public Color Value => currentColor;

	public event Action<Color> OnValueChange
	{
		[CompilerGenerated]
		add
		{
			m_OnValueChange += value;
		}
		[CompilerGenerated]
		remove
		{
			m_OnValueChange -= value;
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		ColorPickerWindow colorPickerWindow = Services.Popups.OpenColorPicker(eventData.position, currentColor);
		colorPickerWindow.OnColorChanged = SetValue;
	}

	public void SetValue(Color color)
	{
		currentColor = color;
		SetColorPreview(color);
		Action<Color> onValueChange = m_OnValueChange;
		if (onValueChange != null)
		{
			onValueChange(color);
		}
	}

	public void SetValueWithoutNotify(Color color)
	{
		currentColor = color;
		SetColorPreview(color);
	}

	private void Awake()
	{
		SetColorPreview(currentColor);
	}

	private void SetColorPreview(Color color)
	{
		colorWithAlphaPreview.color = color;
		color.a = 1f;
		colorPreview.color = color;
	}
}
