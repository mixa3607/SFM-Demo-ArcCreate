using System;
using System.Runtime.CompilerServices;
using ArcCreate.Compose.Popups;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>UI widget that previews a color, opens the shared color picker when clicked, and raises OnValueChange for edits (but not for programmatic syncs).</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 1)]
	public class ColorInputField : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		/// <summary>Swatch showing the color with alpha forced to fully opaque.</summary>
		[SerializeField]
		private Image colorPreview;
	
		/// <summary>Swatch showing the color including its alpha channel.</summary>
		[SerializeField]
		private Image colorWithAlphaPreview;
	
		/// <summary>Selected color exposed through Value and used to seed the color picker.</summary>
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
	
		/// <summary>Opens the popups service color picker at the pointer position and wires its changes back into SetValue.</summary>
		public void OnPointerDown(PointerEventData eventData)
		{
			ColorPickerWindow colorPickerWindow = Services.Popups.OpenColorPicker(eventData.position, currentColor);
			colorPickerWindow.OnColorChanged = SetValue;
		}
	
		/// <summary>Applies the color to the previews and notifies OnValueChange subscribers.</summary>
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
	
		/// <summary>Applies the color and previews without raising OnValueChange, for syncing UI from chart data.</summary>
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
	
}