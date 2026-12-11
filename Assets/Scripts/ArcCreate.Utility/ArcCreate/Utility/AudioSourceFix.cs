using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>Reapplies a 512-sample DSP buffer and optionally restarts playback whenever Unity's audio device configuration changes, working around audio dropouts caused by device switching.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[RequireComponent(typeof(AudioSource))]
	public class AudioSourceFix : MonoBehaviour
	{
		/// <summary>Tracks the realtime timestamp of the last configuration reset so multiple device-change events in the same frame don't reset the audio system repeatedly.</summary>
		private static double lastResetAt = double.MinValue;
	
		/// <summary>When enabled, playback is restarted on the attached AudioSource after any audio configuration change.</summary>
		[SerializeField]
		private bool reactivateAudio = true;
	
		private AudioSource audioSource;
	
		private void Awake()
		{
			audioSource = GetComponent<AudioSource>();
			AudioSettings.OnAudioConfigurationChanged += OnAudioConfig;
		}
	
		private void OnDestroy()
		{
			AudioSettings.OnAudioConfigurationChanged -= OnAudioConfig;
		}
	
		/// <summary>Handles Unity's audio configuration change event, resetting the configuration (if the output device changed) and resuming playback to recover audio output.</summary>
		private void OnAudioConfig(bool deviceWasChanged)
		{
			if (deviceWasChanged && Time.realtimeSinceStartup > lastResetAt)
			{
				AudioConfiguration config = AudioSettings.GetConfiguration();
				config.dspBufferSize = 512;
				AudioSettings.Reset(config);
				lastResetAt = Time.realtimeSinceStartup;
			}
	
			if (reactivateAudio)
			{
				audioSource.Play();
			}
		}
	}
	
}