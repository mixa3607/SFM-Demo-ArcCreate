using System;
using ArcCreate.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class PracticeTimeline : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IDragHandler
{
	[SerializeField]
	private GameplayData gameplayData;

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
