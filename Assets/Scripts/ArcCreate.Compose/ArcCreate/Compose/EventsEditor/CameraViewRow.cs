using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>List row for a single camera preset; forwards clicks to CameraViews.Select and mirrors the preset name with locale updates.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class CameraViewRow : MonoBehaviour
	{
		[SerializeField]
		private Button mainButton;
	
		[SerializeField]
		private TMP_Text label;
	
		/// <summary>Camera preset applied when this row is clicked.</summary>
		private CameraViewProperty data;
	
		/// <summary>Owning picker that receives the selection from this row.</summary>
		private CameraViews manager;
	
		/// <summary>Binds this row to its owning manager and preset, displaying the localized preset name.</summary>
		public void SetData(CameraViews manager, CameraViewProperty data)
		{
			this.manager = manager;
			this.data = data;
			label.text = I18n.S(this.data.Name);
		}
	
		private void OnLocale()
		{
			label.text = I18n.S(data.Name);
		}
	
		private void Awake()
		{
			mainButton.onClick.AddListener(Select);
			I18n.OnLocaleChanged += OnLocale;
		}
	
		private void OnDestroy()
		{
			mainButton.onClick.RemoveListener(Select);
			I18n.OnLocaleChanged -= OnLocale;
		}
	
		private void Select()
		{
			manager.Select(data);
		}
	}
	
}