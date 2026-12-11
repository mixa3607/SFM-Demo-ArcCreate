using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Data;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Owns the active skin configuration: registers/loads external skin assets and exposes note, arc, track, and accent skin lookups to the rest of gameplay.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 1)]
	public class SkinService : MonoBehaviour, ISkinService, ISkinControl
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		[Header("Objects")]
		private SpriteRenderer singleLineL;
	
		[SerializeField]
		private SpriteRenderer singleLineR;
	
		[SerializeField]
		private TMP_Text comboText;
	
		[SerializeField]
		private ThemeGroup themeGroup;
	
		[SerializeField]
		private SpriteRenderer trackExtraL;
	
		[SerializeField]
		private SpriteRenderer trackExtraR;
	
		[SerializeField]
		private SpriteRenderer track;
	
		[SerializeField]
		private SpriteRenderer trackExtraEdgeL;
	
		[SerializeField]
		private SpriteRenderer trackExtraEdgeR;
	
		[SerializeField]
		private SpriteRenderer[] criticalLines;
	
		[SerializeField]
		private SpriteRenderer videoBackgroundRenderer;
	
		[SerializeField]
		private Image infoPanel;
	
		[SerializeField]
		private Image pauseButton;
	
		[SerializeField]
		private VideoPlayer videoBackground;
	
		[SerializeField]
		[Header("Skin Options")]
		private List<AlignmentOption> alignmentOptions;
	
		[SerializeField]
		private List<NoteSkinOption> noteSkinOptions;
	
		[SerializeField]
		private List<ParticleSkinOption> particleSkinOptions;
	
		[SerializeField]
		private List<TrackSkinOption> trackSkinOptions;
	
		[SerializeField]
		private List<AccentOption> accentOptions;
	
		[SerializeField]
		private List<SingleLineOption> singleLineOptions;
	
		[Header("Colors")]
		[SerializeField]
		private Color defaultTraceColor;
	
		[SerializeField]
		private Color defaultShadowColor;
	
		[SerializeField]
		private List<Color> defaultArcColors;
	
		[SerializeField]
		private List<Color> defaultArcLowColors;
	
		[SerializeField]
		private List<Color> defaultArcColorblindColors;
	
		[SerializeField]
		private List<Color> defaultArcLowColorblindColors;
	
		[SerializeField]
		private Color unknownArcColor;
	
		[SerializeField]
		private Color unknownArcLowColor;
	
		[SerializeField]
		[Header("Arcs")]
		private Material arcMaterial;
	
		[SerializeField]
		private Material traceMaterial;
	
		[SerializeField]
		private Material shadowMaterial;
	
		[SerializeField]
		private Texture defaultHeightIndicator;
	
		[SerializeField]
		private Texture defaultArctapShadow;
	
		private readonly List<Color> arcColors;
	
		private readonly List<Color> arcLowColors;
	
		private readonly List<Color> arcLowDesaturatedColors;
	
		private readonly List<float> redArcValues;
	
		private float unknownRedArcValue;
	
		private ExternalTexture arcTexture;
	
		private ExternalTexture arctapShadowTexture;
	
		private ExternalTexture heightIndicatorTexture;
	
		private AlignmentOption currentAlignment;
	
		private NoteSkinOption currentNoteSkin;
	
		private string currentNoteOption;
	
		private string currentParticleOption;
	
		private string currentTrackOption;
	
		private string currentAccentOption;
	
		private string currentSingleLineOption;
	
		private int traceColorShaderId;
	
		private int shadowColorShaderId;
	
		private Color currentComboColor;
	
		public string AlignmentSkin
		{
			get
			{
				return currentAlignment.Name;
			}
			set
			{
				AlignmentOption alignmentOption = alignmentOptions.FirstOrDefault((AlignmentOption opt) => opt.Name == value);
				if (alignmentOption == null)
				{
					alignmentOption = alignmentOptions[0];
				}
				currentAlignment = alignmentOption;
				NoteSkin = currentNoteOption;
				ParticleSkin = currentParticleOption;
				TrackSkin = currentTrackOption;
				SingleLineSkin = currentSingleLineOption;
				AccentSkin = currentAccentOption;
				infoPanel.sprite = alignmentOption.InfoPanelSprite.Value;
				pauseButton.sprite = alignmentOption.PauseButtonSprite.Value;
				gameplayData.NotifySkinValuesChange();
			}
		}
	
		public string NoteSkin
		{
			get
			{
				return currentNoteOption;
			}
			set
			{
				string optionName = value;
				currentNoteOption = value;
				NoteSkinOption noteSkinOption = noteSkinOptions.FirstOrDefault((NoteSkinOption opt) => opt.Name == optionName);
				if (noteSkinOption == null)
				{
					noteSkinOption = currentAlignment.DefaultNoteOption;
				}
				currentNoteSkin = noteSkinOption;
				if (Services.Chart != null)
				{
					Services.Chart.ReloadSkin();
				}
				gameplayData.NotifySkinValuesChange();
			}
		}
	
		public string ParticleSkin
		{
			get
			{
				return currentParticleOption;
			}
			set
			{
				string optionName = value;
				currentParticleOption = value;
				ParticleSkinOption particleSkinOption = particleSkinOptions.FirstOrDefault((ParticleSkinOption opt) => opt.Name == optionName);
				if (particleSkinOption == null)
				{
					particleSkinOption = currentAlignment.DefaultParticleOption;
				}
				Services.Particle.SetTapParticleSkin(particleSkinOption.ParticleSkin.Value);
				Services.Particle.SetTapSfxParticleSkin(particleSkinOption.SfxParticleSkin.Value);
				Services.Particle.SetHoldParticleSkin(particleSkinOption.HoldEffectColorMin, particleSkinOption.HoldEffectColorMax, particleSkinOption.HoldEffectFromGradient, particleSkinOption.HoldEffectToGradient, particleSkinOption.HoldEffectColorGrid);
				gameplayData.NotifySkinValuesChange();
			}
		}
	
		public string TrackSkin
		{
			get
			{
				return currentTrackOption;
			}
			set
			{
				string optionName = value;
				currentTrackOption = value;
				TrackSkinOption trackSkinOption = trackSkinOptions.FirstOrDefault((TrackSkinOption opt) => opt.Name == optionName);
				if (trackSkinOption == null)
				{
					trackSkinOption = currentAlignment.DefaultTrackOption;
				}
				track.sprite = trackSkinOption.TrackSkin.Value;
				trackExtraEdgeL.sprite = trackSkinOption.TrackSkin.Value;
				trackExtraEdgeR.sprite = trackSkinOption.TrackSkin.Value;
				trackExtraL.sprite = trackSkinOption.TrackExtraSkin.Value;
				trackExtraR.sprite = trackSkinOption.TrackExtraSkin.Value;
				gameplayData.NotifySkinValuesChange();
			}
		}
	
		public string SingleLineSkin
		{
			get
			{
				return currentSingleLineOption;
			}
			set
			{
				string optionName = value;
				currentSingleLineOption = value;
				SingleLineOption singleLineOption = singleLineOptions.FirstOrDefault((SingleLineOption opt) => opt.Name == optionName);
				if (singleLineOption == null)
				{
					singleLineOption = currentAlignment.DefaultSingleLineOption;
				}
				singleLineL.sprite = singleLineOption.SingleLineSkin.Value;
				singleLineL.enabled = singleLineOption.Enable;
				singleLineR.sprite = singleLineOption.SingleLineSkin.Value;
				singleLineR.enabled = singleLineOption.Enable;
				gameplayData.NotifySkinValuesChange();
			}
		}
	
		public string AccentSkin
		{
			get
			{
				return currentAccentOption;
			}
			set
			{
				string optionName = value;
				currentAccentOption = value;
				AccentOption accentOption = accentOptions.FirstOrDefault((AccentOption opt) => opt.Name == optionName);
				if (accentOption == null)
				{
					accentOption = currentAlignment.DefaultAccentOption;
				}
				for (int i = 0; i < criticalLines.Length; i++)
				{
					criticalLines[i].sprite = accentOption.CriticalLineSkin.Value;
				}
				comboText.color = accentOption.ComboColor;
				comboText.outlineColor = accentOption.ComboColor;
				Color comboColor = accentOption.ComboColor;
				comboText.gameObject.SetActive(value: false);
				comboText.fontSharedMaterial.SetColor("_OutlineColor", new Color(comboColor.r, comboColor.g, comboColor.b, 0.5f));
				comboText.gameObject.SetActive(value: true);
				currentComboColor = accentOption.ComboColor;
				gameplayData.NotifySkinValuesChange();
			}
		}
	
		public Color ComboColor => currentComboColor;
	
		public Color DefaultTraceColor => defaultTraceColor;
	
		public Color DefaultShadowColor => defaultShadowColor;
	
		public List<Color> DefaultArcColors => defaultArcColors;
	
		public List<Color> DefaultArcLowColors => defaultArcLowColors;
	
		public Color UnknownArcColor => unknownArcColor;
	
		public Color UnknownArcLowColor => unknownArcLowColor;
	
		public Sprite DefaultBackground => currentAlignment.DefaultBackground.Value;
	
		public (Texture, Color) GetTapSkin(Tap note)
		{
			GroupProperties groupProperties = note.TimingGroupInstance.GroupProperties;
			NoteSkinOption noteSkinOption;
			switch (groupProperties.SkinOverride)
			{
			case NoteSkinOverride.Light:
				noteSkinOption = noteSkinOptions[0];
				break;
			case NoteSkinOverride.Conflict:
				noteSkinOption = noteSkinOptions[1];
				break;
			default:
				noteSkinOption = currentNoteSkin;
				break;
			}
			return noteSkinOption.GetTapSkin(note);
		}
	
		public Texture GetHoldSkin(Hold note)
		{
			GroupProperties groupProperties = note.TimingGroupInstance.GroupProperties;
			NoteSkinOption noteSkinOption;
			switch (groupProperties.SkinOverride)
			{
			case NoteSkinOverride.Light:
				noteSkinOption = noteSkinOptions[0];
				break;
			case NoteSkinOverride.Conflict:
				noteSkinOption = noteSkinOptions[1];
				break;
			default:
				noteSkinOption = currentNoteSkin;
				break;
			}
			return noteSkinOption.GetHoldSkin(note);
		}
	
		public Texture GetArcTapSkin(ArcTap note)
		{
			GroupProperties groupProperties = note.TimingGroupInstance.GroupProperties;
			NoteSkinOption noteSkinOption;
			switch (groupProperties.SkinOverride)
			{
			case NoteSkinOverride.Light:
				noteSkinOption = noteSkinOptions[0];
				break;
			case NoteSkinOverride.Conflict:
				noteSkinOption = noteSkinOptions[1];
				break;
			default:
				noteSkinOption = currentNoteSkin;
				break;
			}
			return noteSkinOption.GetArcTapSkin(note);
		}
	
		public (Texture, Color) GetArcSkin(Arc note)
		{
			NoteSkinOption noteSkinOption = currentNoteSkin;
			GamemodeNoteSkinOption gamemodeNoteSkinOption;
			if (Settings.InputMode.Value == 3 || Settings.InputMode.Value == 1)
			{
				gamemodeNoteSkinOption = noteSkinOption.JoyconSkin;
			}
			else
			{
				gamemodeNoteSkinOption = noteSkinOption.TouchSkin;
			}
			Texture arcCapSprite = gamemodeNoteSkinOption.GetArcCapSprite(note);
			Color color;
			if (note.IsTrace)
			{
				color = default(Color);
			}
			else if (note.Color >= 0 && note.Color < arcColors.Count)
			{
				color = arcColors[note.Color];
			}
			else
			{
				color = unknownArcColor;
			}
			return (arcCapSprite, color);
		}
	
		public float GetRedArcValue(int color)
		{
			if (color >= 0 && color < redArcValues.Count)
			{
				return redArcValues[color];
			}
			return unknownRedArcValue;
		}
	
		public (Sprite, Sprite) GetTrackSprite(string name)
		{
			TrackSkinOption trackSkinOption = trackSkinOptions.FirstOrDefault((TrackSkinOption opt) => opt.Name == name);
			if (trackSkinOption == null)
			{
				trackSkinOption = trackSkinOptions.First();
			}
			return (trackSkinOption.TrackSkin.Value, trackSkinOption.TrackExtraSkin.Value);
		}
	
		public void SetTraceColor(Color color)
		{
			traceMaterial.SetColor(traceColorShaderId, color);
			Services.Render.SetTraceMaterial(traceMaterial);
		}
	
		public void SetArcColors(List<Color> arcs, List<Color> arcLows)
		{
			arcColors.Clear();
			arcLowColors.Clear();
			arcLowDesaturatedColors.Clear();
			redArcValues.Clear();
			int count = Math.Min(arcs.Count, arcLows.Count);
			for (int i = 0; i < count; i++)
			{
				if (Settings.EnableColorblind.Value && i < defaultArcColorblindColors.Count && arcs[i] == defaultArcColors[i] && arcLows[i] == defaultArcLowColors[i])
				{
					arcColors.Add(defaultArcColorblindColors[i]);
					arcLowColors.Add(defaultArcLowColorblindColors[i]);
					arcLowDesaturatedColors.Add(Desaturate(defaultArcLowColorblindColors[i]));
				}
				else
				{
					arcColors.Add(arcs[i]);
					arcLowColors.Add(arcLows[i]);
					arcLowDesaturatedColors.Add(Desaturate(arcLows[i]));
				}
				redArcValues.Add(0f);
			}
		}
	
		public void SetShadowColor(Color color)
		{
			shadowMaterial.SetColor(shadowColorShaderId, color);
			Services.Render.SetShadowMaterial(shadowMaterial);
		}
	
		public void ResetTraceColors()
		{
			traceMaterial.SetColor(traceColorShaderId, defaultTraceColor);
			Services.Render.SetTraceMaterial(traceMaterial);
		}
	
		public void ResetArcColors()
		{
			SetArcColors(defaultArcColors, defaultArcLowColors);
		}
	
		public void ResetShadowColor()
		{
			shadowMaterial.SetColor(shadowColorShaderId, defaultShadowColor);
			Services.Render.SetShadowMaterial(shadowMaterial);
		}
	
		public void ApplyRedArcValue(int color, float value)
		{
			if (color >= 0 && color < redArcValues.Count)
			{
				redArcValues[color] = value;
			}
			else
			{
				unknownRedArcValue = value;
			}
		}
	
		public (Color, Color) GetArcColor(int colorId)
		{
			int index;
			if (colorId < 0)
			{
				index = 0;
			}
			else if (colorId >= arcColors.Count)
			{
				index = arcColors.Count - 1;
			}
			else
			{
				index = colorId;
			}
			return (arcColors[index], arcLowColors[index]);
		}
	
		public (Color, Color) GetArcParticleColor(int colorId)
		{
			int index;
			if (colorId < 0)
			{
				index = 0;
			}
			else if (colorId >= arcColors.Count)
			{
				index = arcColors.Count - 1;
			}
			else
			{
				index = colorId;
			}
			return (arcLowDesaturatedColors[index], arcLowColors[index]);
		}
	
		/// <summary>Enables the video background only for a non-empty path with advanced graphics on, then assigns the escaped URI or local file URL to the player.</summary>
		public void SetVideoBackground(string path, bool isUri)
		{
			bool videoEnabled = !string.IsNullOrEmpty(path) && !Settings.DisableAdvancedGraphics.Value;
			videoBackground.enabled = videoEnabled;
			videoBackgroundRenderer.enabled = videoEnabled;
			if (!videoEnabled)
			{
				return;
			}
			string normalizedPath = path.Replace("\\", "/");
			string videoUrl;
			string url;
			if (isUri)
			{
				videoUrl = Uri.EscapeUriString(normalizedPath);
				url = videoUrl;
			}
			else
			{
				videoUrl = "file://" + normalizedPath;
				url = normalizedPath;
			}
			videoBackground.url = videoUrl;
			if (Application.platform == RuntimePlatform.Android && Constants.AndroidVersionCode >= 29)
			{
				videoBackground.url = url;
			}
		}
	
		private void Awake()
		{
			traceColorShaderId = Shader.PropertyToID("_TraceColor");
			shadowColorShaderId = Shader.PropertyToID("_ShadowColor");
			Settings.InputMode.OnValueChanged.AddListener(ReloadNoteSkin);
			Settings.EnableColorblind.OnValueChanged.AddListener(OnColorBlindSetting);
			arcMaterial = UnityEngine.Object.Instantiate(arcMaterial);
			traceMaterial = UnityEngine.Object.Instantiate(traceMaterial);
			shadowMaterial = UnityEngine.Object.Instantiate(shadowMaterial);
			currentAlignment = alignmentOptions[0];
			currentNoteSkin = currentAlignment.DefaultNoteOption;
			currentComboColor = currentAlignment.DefaultAccentOption.ComboColor;
			RegisterExternalSkin();
			LoadExternalSkin().Forget();
		}
	
		private void RegisterExternalSkin()
		{
			// External asset subdirectories used by the skin options:
			// "DefaultBackgrounds", "HUD", "Particles", "Track", "CriticalLine", "SingleLine".
			foreach (AlignmentOption option in alignmentOptions)
			{
				option.RegisterExternalSkin();
			}
			foreach (NoteSkinOption option in noteSkinOptions)
			{
				option.RegisterExternalSkin();
			}
			foreach (ParticleSkinOption option in particleSkinOptions)
			{
				option.RegisterExternalSkin();
			}
			foreach (TrackSkinOption option in trackSkinOptions)
			{
				option.RegisterExternalSkin();
			}
			foreach (AccentOption option in accentOptions)
			{
				option.RegisterExternalSkin();
			}
			foreach (SingleLineOption option in singleLineOptions)
			{
				option.RegisterExternalSkin();
			}
			arcTexture = new ExternalTexture(arcMaterial.mainTexture, "Note");
			arctapShadowTexture = new ExternalTexture(defaultArctapShadow, "Note");
			heightIndicatorTexture = new ExternalTexture(defaultHeightIndicator, "Note");
		}
	
		private async UniTask LoadExternalSkin()
		{
			foreach (AlignmentOption option in alignmentOptions)
			{
				await option.LoadExternalSkin();
			}
			foreach (NoteSkinOption option in noteSkinOptions)
			{
				await option.LoadExternalSkin();
			}
			foreach (ParticleSkinOption option in particleSkinOptions)
			{
				await option.LoadExternalSkin();
			}
			foreach (TrackSkinOption option in trackSkinOptions)
			{
				await option.LoadExternalSkin();
			}
			foreach (AccentOption option in accentOptions)
			{
				await option.LoadExternalSkin();
			}
			foreach (SingleLineOption option in singleLineOptions)
			{
				await option.LoadExternalSkin();
			}
			await arcTexture.Load();
			await arctapShadowTexture.Load();
			await heightIndicatorTexture.Load();
			traceMaterial.mainTexture = arcTexture.Value;
			arcMaterial.mainTexture = arcTexture.Value;
			Services.Render.SetTextures(heightIndicatorTexture.Value, arctapShadowTexture.Value);
			Services.Render.SetArcMaterial(arcMaterial);
			traceMaterial.SetColor(traceColorShaderId, defaultTraceColor);
			Services.Render.SetTraceMaterial(traceMaterial);
			SetArcColors(defaultArcColors, defaultArcLowColors);
			shadowMaterial.SetColor(shadowColorShaderId, defaultShadowColor);
			Services.Render.SetShadowMaterial(shadowMaterial);
			ReapplySkin();
		}
	
		private void ReapplySkin()
		{
			AlignmentSkin = currentAlignment.Name;
			NoteSkin = currentNoteOption;
			ParticleSkin = currentParticleOption;
			TrackSkin = currentTrackOption;
			SingleLineSkin = currentSingleLineOption;
			AccentSkin = currentAccentOption;
		}
	
		private void OnDestroy()
		{
			Settings.InputMode.OnValueChanged.RemoveListener(ReloadNoteSkin);
			Settings.EnableColorblind.OnValueChanged.RemoveListener(OnColorBlindSetting);
			UnityEngine.Object.Destroy(arcMaterial);
			UnityEngine.Object.Destroy(traceMaterial);
			UnityEngine.Object.Destroy(shadowMaterial);
			foreach (AlignmentOption option in alignmentOptions)
			{
				option.DefaultBackground.Unload();
				option.InfoPanelSprite.Unload();
				option.PauseButtonSprite.Unload();
			}
			foreach (NoteSkinOption option in noteSkinOptions)
			{
				option.TouchSkin.UnloadExternalSkin();
				option.JoyconSkin.UnloadExternalSkin();
			}
			foreach (ParticleSkinOption option in particleSkinOptions)
			{
				option.ParticleSkin.Unload();
				option.SfxParticleSkin.Unload();
			}
			foreach (TrackSkinOption option in trackSkinOptions)
			{
				option.TrackSkin.Unload();
				option.TrackExtraSkin.Unload();
			}
			foreach (AccentOption option in accentOptions)
			{
				option.CriticalLineSkin.Unload();
				option.CriticalLineExtraSkin.Unload();
			}
			foreach (SingleLineOption option in singleLineOptions)
			{
				option.SingleLineSkin.Unload();
			}
			arcTexture.Unload();
			arctapShadowTexture.Unload();
			heightIndicatorTexture.Unload();
		}
	
		private void OnColorBlindSetting(bool on)
		{
			int count = Math.Min(defaultArcColorblindColors.Count, arcColors.Count);
			for (int i = 0; i < count; i++)
			{
				if (on)
				{
					if (arcColors[i] == defaultArcColors[i] && arcLowColors[i] == defaultArcLowColors[i])
					{
						arcColors[i] = defaultArcColorblindColors[i];
						arcLowColors[i] = defaultArcLowColorblindColors[i];
						arcLowDesaturatedColors[i] = Desaturate(defaultArcLowColorblindColors[i]);
					}
				}
				else if (arcColors[i] == defaultArcColorblindColors[i] && arcLowColors[i] == defaultArcLowColorblindColors[i])
				{
					arcColors[i] = defaultArcColors[i];
					arcLowColors[i] = defaultArcLowColors[i];
					arcLowDesaturatedColors[i] = Desaturate(defaultArcLowColors[i]);
				}
			}
			if (Services.Chart != null)
			{
				Services.Chart.ReloadSkin();
			}
		}
	
		private void ReloadNoteSkin(int inputMode)
		{
			if (Services.Chart != null)
			{
				Services.Chart.ReloadSkin();
			}
		}
	
		/// <summary>Halves the HSV saturation while preserving alpha, producing the muted palette used for low arc particle colors.</summary>
		private Color Desaturate(Color color)
		{
			Color.RGBToHSV(color, out float H, out float S, out float V);
			Color result = Color.HSVToRGB(H, S * 0.5f, V, hdr: true);
			result.a = color.a;
			return result;
		}
	
		public SkinService()
		{
			criticalLines = new SpriteRenderer[4];
			arcColors = new List<Color>();
			arcLowColors = new List<Color>();
			arcLowDesaturatedColors = new List<Color>();
			redArcValues = new List<float>();
		}
	}
	
}