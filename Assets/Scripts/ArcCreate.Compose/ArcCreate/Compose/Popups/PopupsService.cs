using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Central popup facade registered as Services.Popups, owning the dialog, picker, notification and hint prefabs and forwarding calls to them.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class PopupsService : MonoBehaviour, IPopupsService
	{
		[SerializeField]
		private GameObject textDialogPrefab;
	
		[SerializeField]
		private Transform textDialogParent;
	
		[SerializeField]
		private Notification notification;
	
		[SerializeField]
		private ColorPickerWindow colorPickerWindow;
	
		[SerializeField]
		private ArcTypePickerWindow arcTypePickerWindow;
	
		[SerializeField]
		private ArcColorPickerWindow arcColorPickerWindow;
	
		[SerializeField]
		private TimingGroupPicker timingGroupPickerWindow;
	
		[SerializeField]
		private Hint hint;
	
		[SerializeField]
		private AudioClip vineboom;
	
		public void CreateTextDialog(string title, string content, params ButtonSetting[] buttonSettings)
		{
			GameObject gameObject = Object.Instantiate(textDialogPrefab, textDialogParent);
			TextDialog component = gameObject.GetComponent<TextDialog>();
			component.Setup(title, content, buttonSettings);
		}
	
		public void Notify(Severity severity, string content)
		{
			notification.SetContent(severity, content);
		}
	
		public ArcTypePickerWindow OpenArcTypePicker(Vector2 screenPosition, ArcLineType? defaultType, object caller)
		{
			arcTypePickerWindow.OpenAt(screenPosition, defaultType, caller);
			return arcTypePickerWindow;
		}
	
		public ArcColorPickerWindow OpenArcColorPicker(Vector2 screenPosition, int? defaultColor, object caller)
		{
			arcColorPickerWindow.OpenAt(screenPosition, defaultColor, caller);
			return arcColorPickerWindow;
		}
	
		public ColorPickerWindow OpenColorPicker(Vector2 screenPosition, Color defaultColor)
		{
			colorPickerWindow.OpenAt(screenPosition, defaultColor);
			return colorPickerWindow;
		}
	
		public TimingGroupPicker OpenTimingGroupPicker(Vector2 screenPosition, int? defaultTg, string title, object caller)
		{
			timingGroupPickerWindow.OpenAt(screenPosition, defaultTg, title, caller);
			return timingGroupPickerWindow;
		}
	
		public void PlayVineBoom()
		{
			AudioClip clip = vineboom;
			AudioSource.PlayClipAtPoint(clip, Vector3.zero);
		}
	
		/// <summary>Shows a severity-colored hint near the screen position, following the owner rect until the cursor leaves it.</summary>
		public void ShowHint(Vector2 screenPosition, Severity severity, string hintText, RectTransform rect, Camera camera)
		{
			hint.SetContent(screenPosition, severity, hintText, rect, camera);
		}
	}
	
}