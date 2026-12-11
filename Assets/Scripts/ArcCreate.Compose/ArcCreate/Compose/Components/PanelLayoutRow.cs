using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>UI row in the custom panel-layout picker that selects or deletes a saved layout owned by PanelLayoutManager.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class PanelLayoutRow : MonoBehaviour
	{
		[SerializeField]
		private Button mainButton;
	
		[SerializeField]
		private Button removeButton;
	
		[SerializeField]
		private TMP_Text label;
	
		/// <summary>Serialized DynamicPanels canvas state restored when this row's main button is clicked.</summary>
		private byte[] data;
	
		private PanelLayoutManager manager;
	
		public string Label => label.text;
	
		public void SetData(PanelLayoutManager manager, byte[] data, string label)
		{
			this.manager = manager;
			this.data = data;
			this.label.text = label;
		}
	
		private void Awake()
		{
			mainButton.onClick.AddListener(Select);
			removeButton.onClick.AddListener(Remove);
		}
	
		private void OnDestroy()
		{
			mainButton.onClick.RemoveListener(Select);
			removeButton.onClick.RemoveListener(Remove);
		}
	
		/// <summary>Asks the owning PanelLayoutManager to delete this row's layout by name and destroy the matching row.</summary>
		private void Remove()
		{
			PanelLayoutManager panelLayoutManager = manager;
			string layoutName = label.text;
			panelLayoutManager.Remove(layoutName);
		}
	
		private void Select()
		{
			manager.Select(data);
		}
	}
	
}