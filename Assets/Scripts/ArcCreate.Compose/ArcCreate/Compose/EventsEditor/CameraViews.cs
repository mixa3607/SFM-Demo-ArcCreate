using ArcCreate.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Owns the camera-view preset list for the events editor: spawns a CameraViewRow per preset, applies a chosen preset to the editor camera, and toggles the preset picker.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class CameraViews : MonoBehaviour
	{
		[SerializeField]
		private Button togglePickerButton;
	
		/// <summary>Preset panel whose active state is toggled by togglePickerButton.</summary>
		[SerializeField]
		private GameObject picker;
	
		[SerializeField]
		private Button defaultViewButton;
	
		/// <summary>Preset entries offered in the picker; Awake instantiates one CameraViewRow for each.</summary>
		[SerializeField]
		private CameraViewProperty[] views;
	
		/// <summary>Label showing the localized name of the currently active camera view.</summary>
		[SerializeField]
		private TMP_Text currentViewText;
	
		[SerializeField]
		private GameObject viewRowPrefab;
	
		[SerializeField]
		private Transform viewRowParent;
	
		/// <summary>Copies the preset's transform and projection onto the editor camera and updates the current-view label.</summary>
		internal void Select(CameraViewProperty data)
		{
			Services.Gameplay.Camera.IsEditorCamera = true;
			Services.Gameplay.Camera.EditorCameraPosition = data.Position;
			Services.Gameplay.Camera.EditorCameraRotation = data.Rotation;
			Services.Gameplay.Camera.IsOrthographic = data.Orthographic;
			Services.Gameplay.Camera.OrthographicSize = data.OrthographicSize;
			currentViewText.text = I18n.S(data.Name);
		}
	
		private void Awake()
		{
			defaultViewButton.onClick.AddListener(SetDefaultView);
			togglePickerButton.onClick.AddListener(TogglePicker);
			foreach (CameraViewProperty data in views)
			{
				CameraViewRow row = Object.Instantiate(viewRowPrefab, viewRowParent).GetComponent<CameraViewRow>();
				row.SetData(this, data);
			}
		}
	
		private void OnDestroy()
		{
			defaultViewButton.onClick.RemoveListener(SetDefaultView);
			togglePickerButton.onClick.RemoveListener(TogglePicker);
		}
	
		private void TogglePicker()
		{
			picker.SetActive(!picker.activeSelf);
		}
	
		/// <summary>Switches back to the gameplay camera and shows the localized default view label.</summary>
		private void SetDefaultView()
		{
			Services.Gameplay.Camera.IsEditorCamera = false;
			Services.Gameplay.Camera.IsOrthographic = false;
			currentViewText.text = I18n.S("Compose.Dialog.CameraViews.Default");
		}
	}
	
}