using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace ArcCreate.Compose.Rendering;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class RenderSetting
{
	private const string SettingsPrefKey = "Compose.RenderSettings.DefaultSettings";

	private const string LastPrefKey = "Compose.RenderSettings.LastUsedSetting";

	private static Dictionary<string, RenderSetting> settings;

	private static string currentSelected;

	public static Dictionary<string, RenderSetting> DefaultSettings
	{
		get
		{
			Dictionary<string, RenderSetting> dictionary = new Dictionary<string, RenderSetting>();
			RenderSetting renderSetting = new RenderSetting
			{
				Crf = 20,
				Fps = 60f,
				Width = 3840,
				Height = 2160,
				MusicVolume = 1f,
				EffectVolume = 0.2f
			};
			dictionary.Add("4k", renderSetting);
			RenderSetting renderSetting2 = new RenderSetting
			{
				Crf = 20,
				Fps = 60f,
				Width = 1920,
				Height = 1080,
				MusicVolume = 1f,
				EffectVolume = 0.2f
			};
			dictionary.Add("hd", renderSetting2);
			RenderSetting renderSetting3 = new RenderSetting
			{
				Crf = 30,
				Fps = 60f,
				Width = 1280,
				Height = 720,
				MusicVolume = 1f,
				EffectVolume = 0.2f
			};
			dictionary.Add("sd", renderSetting3);
			return dictionary;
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

	public static void LoadSettings()
	{
		string text = PlayerPrefs.GetString(SettingsPrefKey, null);
		if (text != null)
		{
			settings = JsonConvert.DeserializeObject<Dictionary<string, RenderSetting>>(text);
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
