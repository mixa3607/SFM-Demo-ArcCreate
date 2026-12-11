using ArcCreate.SceneTransition;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Wires the show/hide buttons to a lazily built Info/Decoration/TriangleTile transition sequence and swaps button visibility to reflect the current shutter state.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class ShutterPreview : MonoBehaviour
	{
		[SerializeField]
		private Button showButton;
	
		[SerializeField]
		private Button hideButton;
	
		private TransitionSequence transition;
	
		private TransitionSequence Transition
		{
			get
			{
				if (transition == null)
				{
					transition = new TransitionSequence()
						.OnBoth()
						.AddTransition(new InfoTransition())
						.AddTransition(new DecorationTransition())
						.AddTransition(new TriangleTileTransition());
				}
	
				return transition;
			}
		}
	
		private void Awake()
		{
			showButton.onClick.AddListener(ShowShutter);
			hideButton.onClick.AddListener(HideShutter);
			hideButton.gameObject.SetActive(false);
		}
	
		private void OnDestroy()
		{
			showButton.onClick.RemoveListener(ShowShutter);
			hideButton.onClick.RemoveListener(HideShutter);
		}
	
		private void ShowShutter()
		{
			Transition.Show().Forget();
			showButton.gameObject.SetActive(false);
			hideButton.gameObject.SetActive(true);
		}
	
		private void HideShutter()
		{
			Transition.Hide().Forget();
			showButton.gameObject.SetActive(true);
			hideButton.gameObject.SetActive(false);
		}
	}
	
}