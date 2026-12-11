using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>A selectable entry in an OptionsPanel; clicking it reports itself to its owning panel, which matches entries by Value.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class Option : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		/// <summary>Key string compared against OptionsPanel.Value when selecting or resolving this option.</summary>
		[SerializeField]
		private string value;
	
		/// <summary>Graphic that is enabled only while this option is the panel's selected entry.</summary>
		[SerializeField]
		private Graphic highlight;
	
		private bool highlighted;
	
		public OptionsPanel Panel { get; set; }
	
		public bool Highlighted
		{
			get
			{
				return highlighted;
			}
			set
			{
				highlighted = value;
				highlight.enabled = value;
			}
		}
	
		public string Value => value;
	
		public void OnPointerClick(PointerEventData eventData)
		{
			if (Panel != null)
			{
				Panel.OnOptionSelected(this);
			}
		}
	}
	
}