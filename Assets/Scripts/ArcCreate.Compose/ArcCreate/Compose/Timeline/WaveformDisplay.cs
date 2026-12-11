using System;
using ArcCreate.Compose.Components;
using ArcCreate.Gameplay;
using ArcCreate.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>Draws the audio clip waveform in the timeline and pans/zooms its visible second range, sourcing the audio clip from GameplayData and reporting ViewFromTiming/ViewToTiming to TimelineService.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class WaveformDisplay : MonoBehaviour
	{
		[SerializeField]
		private Camera editorCamera;
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private RawImage image;
	
		[SerializeField]
		private RectTransform container;
	
		[SerializeField]
		private TicksDisplay ticksDisplay;
	
		[SerializeField]
		private SliderRange slider;
	
		/// <summary>Minimum visible view length in seconds, used as the per-clip zoom-in limit.</summary>
		[SerializeField]
		private float minViewLength = 0.5f;
	
		/// <summary>Minimum scroll step as a fraction of the view length, keeping scrolling responsive when zoomed in far.</summary>
		[SerializeField]
		private float minScrollDist = 0.2f;
	
		/// <summary>Per-frame lerp factor easing the displayed range toward the target range for smooth pan/zoom.</summary>
		[SerializeField]
		private float scrollDelay = 0.1f;
	
		private float viewFromSecond;
	
		private float viewToSecond;
	
		private float targetViewFromSecond;
	
		private float targetViewToSecond;
	
		/// <summary>Per-clip zoom-in limit cached on audio load as the smaller of the clip length and minViewLength.</summary>
		private float minViewLengthOfClip;
	
		[SerializeField]
		private AudioClip clip;
	
		private readonly int fromSampleShaderId = Shader.PropertyToID("_FromSample");
	
		private readonly int toSampleShaderId = Shader.PropertyToID("_ToSample");
	
		public int ViewFromTiming => Mathf.RoundToInt(viewFromSecond * 1000f);
	
		public int ViewToTiming => Mathf.RoundToInt(viewToSecond * 1000f);
	
		public event Action<float> OnWaveformDrag;
	
		public event Action OnWaveformScroll;
	
		public event Action OnWaveformZoom;
	
		public void OnDrag(BaseEventData eventData)
		{
			PointerEventData pointerEventData = (PointerEventData)eventData;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(container, pointerEventData.position, editorCamera, out var localPoint);
			OnWaveformDrag?.Invoke(localPoint.x);
		}
	
		public void OnPointerDown(BaseEventData eventData)
		{
			PointerEventData pointerEventData = (PointerEventData)eventData;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(container, pointerEventData.position, editorCamera, out var localPoint);
			OnWaveformDrag?.Invoke(localPoint.x);
		}
	
		public void OnScroll(BaseEventData eventData)
		{
			PointerEventData pointerEventData = (PointerEventData)eventData;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(container, pointerEventData.position, editorCamera, out var localPoint);
			float cursorPosition = Mathf.Clamp(localPoint.x / container.rect.width, -0.5f, 0.5f);
			float scroll = pointerEventData.scrollDelta.y;
			float scrollSign = ((scroll < 0f) ? (-1f) : 1f);
			float sensitivity = Settings.ScrollSensitivityTimeline.Value;
			float anchor = cursorPosition + 0.5f;
			int iterationCount = ((!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift)) ? 1 : 5);
			float rightPortion = 1f - anchor;
			float zoomAmount = sensitivity * scrollSign;
			for (int i = 0; i < iterationCount; i++)
			{
				if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
				{
					float pivot = Mathf.Clamp(anchor, 0f, 1f);
					float viewLength = targetViewToSecond - targetViewFromSecond;
					float center = viewLength * pivot + targetViewFromSecond;
					float newLength = Mathf.Max(viewLength * (1f - zoomAmount), minViewLengthOfClip);
					targetViewFromSecond = center - newLength * anchor;
					targetViewToSecond = rightPortion * newLength + center;
					targetViewFromSecond = Mathf.Clamp(targetViewFromSecond, 0f, clip.length);
					targetViewToSecond = Mathf.Clamp(targetViewToSecond, 0f, clip.length);
					if (targetViewFromSecond > targetViewToSecond)
					{
						float swap = targetViewToSecond;
						targetViewToSecond = targetViewFromSecond;
						targetViewFromSecond = swap;
					}
					OnWaveformZoom?.Invoke();
				}
				else
				{
					float viewLength = targetViewToSecond - targetViewFromSecond;
					float scrollDistance = Mathf.Max(Mathf.Abs(sensitivity) * viewLength, minScrollDist);
					float direction = ((sensitivity < 0f) ? (-1f) : 1f);
					float delta = direction * scrollDistance;
					float offset = delta * scrollSign;
					targetViewToSecond -= offset;
					targetViewFromSecond -= offset;
					targetViewToSecond = Mathf.Clamp(targetViewToSecond, 0f, clip.length);
					float fromValue = targetViewFromSecond;
					targetViewFromSecond = Mathf.Clamp(fromValue, 0f, targetViewToSecond - viewLength);
					targetViewFromSecond = Mathf.Clamp(targetViewFromSecond, 0f, clip.length);
					targetViewToSecond = Mathf.Clamp(targetViewToSecond, targetViewFromSecond + viewLength, clip.length);
					OnWaveformScroll?.Invoke();
				}
			}
			ApplyViewRangeToWaveform();
		}
	
		public void FocusOnTiming(float seconds)
		{
			float viewLength = targetViewToSecond - targetViewFromSecond;
			float maxFrom = clip.length - viewLength;
			float from = Mathf.Clamp(seconds - viewLength * 0.5f, 0f, maxFrom);
			viewFromSecond = from;
			targetViewFromSecond = from;
			float to = from + viewLength;
			viewToSecond = to;
			targetViewToSecond = to;
			ApplyViewRangeToWaveform();
		}
	
		public void GenerateWaveform()
		{
			viewFromSecond = 0f;
			viewToSecond = clip.length;
			if (image.texture != null)
			{
				Destroy(image.texture);
			}
			Texture2D texture = WaveformGenerator.EncodeTexture(clip);
			image.texture = texture;
			image.material.mainTexture = texture;
			image.enabled = true;
			ApplyViewRangeToWaveform();
		}
	
		private void ApplyViewRangeToWaveform()
		{
			image.material.SetInt(fromSampleShaderId, WaveformGenerator.SecondToSample(viewFromSecond, clip));
			image.material.SetInt(toSampleShaderId, WaveformGenerator.SecondToSample(viewToSecond, clip));
			if (clip != null)
			{
				slider.SetValueWithoutNotify(viewFromSecond / clip.length, viewToSecond / clip.length);
			}
			ticksDisplay.UpdateTicks();
		}
	
		private void OnSlider(float from, float to)
		{
			if (clip == null)
			{
				return;
			}
			viewFromSecond = clip.length * from;
			viewToSecond = clip.length * to;
			viewFromSecond = Mathf.Clamp(viewFromSecond, 0f, viewToSecond - minViewLengthOfClip);
			viewToSecond = Mathf.Clamp(viewToSecond, viewFromSecond + minViewLengthOfClip, clip.length);
			targetViewFromSecond = viewFromSecond;
			targetViewToSecond = viewToSecond;
			ApplyViewRangeToWaveform();
		}
	
		private void Awake()
		{
			viewFromSecond = 0f;
			viewToSecond = 0f;
			image.enabled = false;
			gameplayData.AudioClip.OnValueChange += OnClipLoad;
			slider.OnValueChanged += OnSlider;
		}
	
		private void OnDestroy()
		{
			gameplayData.AudioClip.OnValueChange -= OnClipLoad;
			slider.OnValueChanged -= OnSlider;
		}
	
		private void Update()
		{
			viewFromSecond += (targetViewFromSecond - viewFromSecond) * scrollDelay;
			viewToSecond += (targetViewToSecond - viewToSecond) * scrollDelay;
			ApplyViewRangeToWaveform();
		}
	
		private void OnClipLoad(AudioClip clip)
		{
			this.clip = clip;
			viewFromSecond = 0f;
			targetViewFromSecond = viewFromSecond;
			viewToSecond = clip.length;
			targetViewToSecond = clip.length;
			minViewLengthOfClip = Mathf.Min(clip.length, minViewLength);
			GenerateWaveform();
		}
	}
	
}