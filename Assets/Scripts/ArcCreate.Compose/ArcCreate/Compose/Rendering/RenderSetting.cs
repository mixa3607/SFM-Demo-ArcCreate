using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace ArcCreate.Compose.Rendering
{
	/// <summary>Video export configuration preset (CRF, FPS, resolution, music/effect volume) persisted in PlayerPrefs and consumed by the render service.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class RenderSetting
	{
		private const string SettingsPrefKey = "Compose.RenderSettings.DefaultSettings";
	
		private const string LastPrefKey = "Compose.RenderSettings.LastUsedSetting";
	
		private static Dictionary<string, RenderSetting> settings;
	
		/// <summary>Key of the active preset within settings; falls back to "hd" when the stored key is missing.</summary>
		private static string currentSelected;
	
		/// <summary>Built-in presets keyed by "4k", "hd", and "sd", used as fallback when no saved settings exist and as the reset source.</summary>
		public static Dictionary<string, RenderSetting> DefaultSettings
		{
			get
			{
				Dictionary<string, RenderSetting> presets = new Dictionary<string, RenderSetting>();
				RenderSetting renderSetting = new RenderSetting
				{
					Crf = 20,
					Fps = 60f,
					Width = 3840,
					Height = 2160,
					MusicVolume = 1f,
					EffectVolume = 0.2f
				};
				presets.Add("4k", renderSetting);
				RenderSetting renderSetting2 = new RenderSetting
				{
					Crf = 20,
					Fps = 60f,
					Width = 1920,
					Height = 1080,
					MusicVolume = 1f,
					EffectVolume = 0.2f
				};
				presets.Add("hd", renderSetting2);
				RenderSetting renderSetting3 = new RenderSetting
				{
					Crf = 30,
					Fps = 60f,
					Width = 1280,
					Height = 720,
					MusicVolume = 1f,
					EffectVolume = 0.2f
				};
				presets.Add("sd", renderSetting3);
				return presets;
			}
		}
	
		public static RenderSetting Current => settings[currentSelected];
	
		public int Crf { get; set; }
	
		public float Fps { get; set; }
	
		public int Width { get; set; }
	
		public int Height { get; set; }
	
		public float MusicVolume { get; set; }
	
		public float EffectVolume { get; set; }
	
		public static string SelectedSetting => currentSelected;
	
		/// <summary>Loads serialized presets and the last selected preset key from PlayerPrefs, seeding defaults when the data is absent or empty.</summary>
		public static void LoadSettings()
		{
			string serializedSettings = PlayerPrefs.GetString(SettingsPrefKey, null);
			if (serializedSettings != null)
			{
				settings = JsonConvert.DeserializeObject<Dictionary<string, RenderSetting>>(serializedSettings);
			}
			else
			{
				settings = DefaultSettings;
			}
			if (settings == null || settings.Count == 0)
			{
				settings = DefaultSettings;
			}
			currentSelected = PlayerPrefs.GetString(LastPrefKey, "hd");
			if (!settings.ContainsKey(currentSelected))
			{
				currentSelected = "hd";
			}
		}
	
		public static void SaveSettings()
		{
			string value = JsonConvert.SerializeObject(settings);
			PlayerPrefs.SetString(SettingsPrefKey, value);
			PlayerPrefs.SetString(LastPrefKey, currentSelected);
		}
	
		public static void SetSelectedSetting(string key)
		{
			currentSelected = key;
		}
	
		public static void ResetSelectedSetting()
		{
			if (settings.ContainsKey(currentSelected))
			{
				if (DefaultSettings.ContainsKey(currentSelected))
				{
					settings[currentSelected] = DefaultSettings[currentSelected];
				}
			}
		}
	
		static RenderSetting()
		{
			settings = DefaultSettings;
			currentSelected = "hd";
		}
	}
	
}