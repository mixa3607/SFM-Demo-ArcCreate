using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Skin alignment preset bundling default note, particle, track, single-line, and accent options together with the HUD sprites that SkinService applies when the alignment is selected.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[CreateAssetMenu(fileName = "Alignment", menuName = "Skin Option/Alignment")]
	public class AlignmentOption : ScriptableObject
	{
		public string Name;
	
		public NoteSkinOption DefaultNoteOption;
	
		public ParticleSkinOption DefaultParticleOption;
	
		public TrackSkinOption DefaultTrackOption;
	
		public SingleLineOption DefaultSingleLineOption;
	
		public AccentOption DefaultAccentOption;
	
		/// <summary>Serialized background sprite wrapped into DefaultBackground and loaded from the external "DefaultBackgrounds" folder.</summary>
		[SerializeField]
		public Sprite defaultBackground;
	
		/// <summary>Serialized info panel sprite wrapped into InfoPanelSprite and loaded from the external "HUD" folder.</summary>
		[SerializeField]
		public Sprite infoPanelSprite;
	
		/// <summary>Serialized pause button sprite wrapped into PauseButtonSprite and loaded from the external "HUD" folder.</summary>
		[SerializeField]
		public Sprite pauseButtonSprite;
	
		public ExternalSprite DefaultBackground { get; private set; }
	
		public ExternalSprite InfoPanelSprite { get; private set; }
	
		public ExternalSprite PauseButtonSprite { get; private set; }
	
		/// <summary>Wraps the serialized HUD sprites into ExternalSprite instances bound to their external asset folders; called by SkinService before loading.</summary>
		internal void RegisterExternalSkin()
		{
			DefaultBackground = new ExternalSprite(defaultBackground, "DefaultBackgrounds");
			InfoPanelSprite = new ExternalSprite(infoPanelSprite, "HUD");
			PauseButtonSprite = new ExternalSprite(pauseButtonSprite, "HUD");
		}
	
		internal async UniTask LoadExternalSkin()
		{
			await DefaultBackground.Load();
			await InfoPanelSprite.Load();
			await PauseButtonSprite.Load();
		}
	
		internal void UnloadExternalSkin()
		{
			DefaultBackground.Unload();
			InfoPanelSprite.Unload();
			PauseButtonSprite.Unload();
		}
	}
	
}