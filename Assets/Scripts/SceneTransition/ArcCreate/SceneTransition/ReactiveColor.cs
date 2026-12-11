using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.SceneTransition
{
	/// <summary>Keeps a required Graphic's color synced to a shared ColorSO asset, applying the current value on Awake and each subsequent OnValueChange event.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	[RequireComponent(typeof(Graphic))]
	public class ReactiveColor : MonoBehaviour
	{
		/// <summary>Color source asset whose OnValueChange event drives the target Graphic; null leaves the Graphic color untouched.</summary>
		[SerializeField]
		private ColorSO colorSO;
	
		/// <summary>Graphic on the same GameObject, cached on Awake because RequireComponent guarantees its presence.</summary>
		private Graphic cachedGraphic;
	
		private void Awake()
		{
			cachedGraphic = GetComponent<Graphic>();
			if (colorSO != null)
			{
				colorSO.OnValueChange.AddListener(OnColorChange);
				cachedGraphic.color = colorSO.Value;
			}
		}
	
		private void OnDestroy()
		{
			if (colorSO != null)
			{
				colorSO.OnValueChange.RemoveListener(OnColorChange);
			}
		}
	
		private void OnColorChange(Color color)
		{
			cachedGraphic.color = color;
		}
	}
	
}