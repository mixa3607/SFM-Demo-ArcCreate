using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio
{
	/// <summary>On-screen pause control that forwards pointer down/up to a mode-selected IPauseButtonHandler and raises OnActivation when a pause gesture completes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class PauseButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		/// <summary>Maximum gap in seconds between two taps for DoubleClickPauseHandler to treat them as a double click.</summary>
		private const float MaxDoubleClickDuration = 0.2f;
	
		/// <summary>Minimum hold duration in seconds before HoldPauseHandler registers a long press.</summary>
		private const float MinLongPressDuration = 0.5f;
	
		/// <summary>Button image whose alpha is lowered to 0.01 to hide the button while keeping it interactable.</summary>
		[SerializeField]
		private Image image;
	
		/// <summary>Active pause gesture strategy, rebuilt from Settings.PauseButtonMode on awake and on mode change.</summary>
		private IPauseButtonHandler pauseButtonHandler;
	
		public UnityEvent OnActivation { get; } = new UnityEvent();
	
		public bool Interactable { get; set; } = true;
	
		/// <summary>Raises OnActivation, which PauseMenu listens to in order to open the pause screen.</summary>
		public void Activate()
		{
			OnActivation.Invoke();
		}
	
		public void OnPointerDown(PointerEventData eventData)
		{
			pauseButtonHandler.OnClick();
		}
	
		public void OnPointerUp(PointerEventData eventData)
		{
			pauseButtonHandler.OnRelease();
		}
	
		private void Awake()
		{
			Settings.HidePause.OnValueChanged.AddListener(OnHideSettings);
			Settings.PauseButtonMode.OnValueChanged.AddListener(OnModeSettings);
			float alpha = (Settings.HidePause.Value ? 0.01f : 1f);
			image.color = new Color(1f, 1f, 1f, alpha);
			switch ((PauseButtonMode)Settings.PauseButtonMode.Value)
			{
			case PauseButtonMode.ClickOnce:
				pauseButtonHandler = new SingleClickPauseHandler(this);
				break;
			case PauseButtonMode.DoubleClick:
				pauseButtonHandler = new DoubleClickPauseHandler(this, MaxDoubleClickDuration);
				break;
			case PauseButtonMode.Hold:
				pauseButtonHandler = new HoldPauseHandler(this, MinLongPressDuration);
				break;
			case PauseButtonMode.Disable:
				pauseButtonHandler = new NoOpPauseHandler();
				break;
			}
		}
	
		private void OnDestroy()
		{
			Settings.HidePause.OnValueChanged.RemoveListener(OnHideSettings);
			Settings.PauseButtonMode.OnValueChanged.RemoveListener(OnModeSettings);
		}
	
		private void OnHideSettings(bool hidden)
		{
			float alpha = (hidden ? 0.01f : 1f);
			image.color = new Color(1f, 1f, 1f, alpha);
		}
	
		private void OnModeSettings(int mode)
		{
			switch ((PauseButtonMode)mode)
			{
			case PauseButtonMode.ClickOnce:
				pauseButtonHandler = new SingleClickPauseHandler(this);
				break;
			case PauseButtonMode.DoubleClick:
				pauseButtonHandler = new DoubleClickPauseHandler(this, MaxDoubleClickDuration);
				break;
			case PauseButtonMode.Hold:
				pauseButtonHandler = new HoldPauseHandler(this, MinLongPressDuration);
				break;
			case PauseButtonMode.Disable:
				pauseButtonHandler = new NoOpPauseHandler();
				break;
			}
		}
	}
	
}