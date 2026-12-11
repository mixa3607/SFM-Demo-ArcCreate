using System;
using ArcCreate.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice
{
	/// <summary>Practice-mode waveform timeline that draws audio samples into a RawImage via shader properties and seeks playback when the user clicks or drags it.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class PracticeTimeline : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IDragHandler
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		/// <summary>Camera used to convert screen pointer positions into the timeline's local rectangle coordinates.</summary>
		[SerializeField]
		private Camera viewCamera;
	
		[SerializeField]
		private RawImage image;
	
		[SerializeField]
		private RectTransform rect;
	
		private readonly int timingShaderId;
	
		private readonly int lengthShaderId;
	
		private readonly int repeatFromShaderId;
	
		private readonly int repeatToShaderId;
	
		public void OnPointerClick(PointerEventData eventData)
		{
			OnDrag(eventData);
		}
	
		/// <summary>Maps the pointer x position onto a clamped [0, 1] audio position and resumes playback from that timing.</summary>
		public void OnDrag(PointerEventData eventData)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, viewCamera, out Vector2 localPoint);
			Rect rectBounds = rect.rect;
			float normalizedPosition = localPoint.x / rectBounds.width;
			if (-0.5f > normalizedPosition)
			{
				normalizedPosition = -0.5f;
			}
			else if (normalizedPosition > 0.5f)
			{
				normalizedPosition = 0.5f;
			}
	
			int audioLength = Services.Audio.AudioLength;
			float position = normalizedPosition + 0.5f;
			float timing = audioLength * position;
			int timingInt = (int)Math.Round(timing);
			Services.Audio.AudioTiming = timingInt;
			Services.Audio.SetResumeAt(timingInt);
		}
	
		/// <summary>Encodes the clip into a waveform texture and updates the length shader property in samples.</summary>
		public void LoadWaveformFor(AudioClip clip)
		{
			if (image.texture != null)
			{
				Destroy(image.texture);
			}
	
			Texture2D texture = WaveformGenerator.EncodeTexture(clip);
			image.texture = texture;
	
			Material material = image.material;
			material.mainTexture = texture;
	
			image.enabled = true;
	
			Material lengthMaterial = image.material;
			int lengthInSamples = WaveformGenerator.SecondToSample(clip.length, clip);
			lengthMaterial.SetFloat(lengthShaderId, lengthInSamples);
		}
	
		/// <summary>Pushes the repeat range (in milliseconds, or -1 when repeat is off) to the shader as sample offsets.</summary>
		public void SetRepeatRange(bool repeatOn, int repeatFromTiming, int repeatToTiming)
		{
			int fromTiming = repeatOn ? repeatFromTiming : -1;
			int toTiming = repeatOn ? repeatToTiming : -1;
	
			Material material = image.material;
			AudioClip clip = gameplayData.AudioClip.Value;
			int fromSample = WaveformGenerator.SecondToSample(fromTiming / 1000f, clip);
			material.SetFloat(repeatFromShaderId, fromSample);
	
			Material toMaterial = image.material;
			int toSample = WaveformGenerator.SecondToSample(toTiming / 1000f, clip);
			toMaterial.SetFloat(repeatToShaderId, toSample);
		}
	
		/// <summary>Feeds the current playback timing into the shader each frame so the playhead marker tracks audio.</summary>
		private void Update()
		{
			Material material = image.material;
			AudioClip clip = gameplayData.AudioClip.Value;
			int currentSample = WaveformGenerator.SecondToSample(Services.Audio.AudioTiming / 1000f, clip);
			material.SetFloat(timingShaderId, currentSample);
		}
	
		public PracticeTimeline()
		{
			timingShaderId = Shader.PropertyToID("_CurrentSample");
			lengthShaderId = Shader.PropertyToID("_AudioLength");
			repeatFromShaderId = Shader.PropertyToID("_RepeatSampleFrom");
			repeatToShaderId = Shader.PropertyToID("_RepeatSampleTo");
		}
	}
	
}