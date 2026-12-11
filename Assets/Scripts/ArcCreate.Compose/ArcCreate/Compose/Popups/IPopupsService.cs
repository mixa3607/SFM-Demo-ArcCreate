using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Contract for compose popups: color/arc-type/timing-group pickers, text dialogs, notifications, and hint labels.</summary>
	public interface IPopupsService
	{
		ColorPickerWindow OpenColorPicker(Vector2 screenPosition, Color defaultColor);
	
		ArcTypePickerWindow OpenArcTypePicker(Vector2 screenPosition, ArcLineType? defaultType, object caller);
	
		ArcColorPickerWindow OpenArcColorPicker(Vector2 screenPosition, int? defaultColor, object caller);
	
		TimingGroupPicker OpenTimingGroupPicker(Vector2 screenPosition, int? defaultTimingGroup, string title, object caller);
	
		void CreateTextDialog(string title, string content, params ButtonSetting[] buttonSettings);
	
		void Notify(Severity severity, string content);
	
		void PlayVineBoom();
	
		/// <summary>Displays a hint label near the given screen position while the cursor stays inside the owner rect.</summary>
		void ShowHint(Vector2 screenPosition, Severity severity, string hintText, RectTransform rect, Camera camera);
	}
	
}