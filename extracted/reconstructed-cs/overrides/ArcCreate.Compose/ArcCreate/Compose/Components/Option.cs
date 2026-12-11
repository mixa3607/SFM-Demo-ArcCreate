using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class Option : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private string value;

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
