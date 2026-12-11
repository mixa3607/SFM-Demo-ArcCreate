using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class PauseButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	private const float MaxDoubleClickDuration = 0.2f;

	private const float MinLongPressDuration = 0.5f;

	[SerializeField]
	private Image image;

	private IPauseButtonHandler pauseButtonHandler;

	public UnityEvent OnActivation { get; } = new UnityEvent();

	public bool Interactable { get; set; } = true;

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

	private void OnHideSettings(bool val)
	{
		float alpha = (val ? 0.01f : 1f);
		image.color = new Color(1f, 1f, 1f, alpha);
	}

	private void OnModeSettings(int val)
	{
		switch ((PauseButtonMode)val)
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
