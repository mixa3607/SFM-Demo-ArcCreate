using System;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Inspector widget that previews the current ArcLineType and opens an ArcTypePickerWindow popup when clicked.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ArcTypeSelector : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		[SerializeField]
		private Image image;
	
		[SerializeField]
		private TMP_Text text;
	
		[SerializeField]
		private Sprite[] sprites;
	
		/// <summary>Currently displayed line type; ArcLineType.Unknown means the inspected arcs have mixed types.</summary>
		private ArcLineType value;
	
		private ArcTypePickerWindow window;
	
		public ArcLineType Value => value;
	
		public event Action<ArcLineType> OnTypeChanged;
	
		/// <summary>Updates the preview to the given type without raising OnTypeChanged.</summary>
		public void SetValueWithoutNotify(ArcLineType type)
		{
			value = type;
			SetPreview(type);
		}
	
		/// <summary>Updates the preview and raises OnTypeChanged so listeners can persist the new type.</summary>
		public void SetValue(ArcLineType type)
		{
			value = type;
			SetPreview(type);
			if (OnTypeChanged != null)
			{
				OnTypeChanged(type);
			}
		}
	
		/// <summary>Opens the arc type picker at the pointer and routes its selections through OnWindow.</summary>
		public void OnPointerDown(PointerEventData eventData)
		{
			Vector2 screenPosition = eventData.position;
			ArcTypePickerWindow picker = Services.Popups.OpenArcTypePicker(screenPosition, value, this);
			window = picker;
			picker.OnTypeChanged = OnWindow;
		}
	
		/// <summary>Applies a type chosen in the picker and notifies OnTypeChanged listeners.</summary>
		private void OnWindow(ArcLineType type)
		{
			value = type;
			SetPreview(type);
			if (OnTypeChanged != null)
			{
				OnTypeChanged(type);
			}
		}
	
		/// <summary>Refreshes the icon/text preview and mirrors the type into the picker window owned by this selector.</summary>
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
	
}