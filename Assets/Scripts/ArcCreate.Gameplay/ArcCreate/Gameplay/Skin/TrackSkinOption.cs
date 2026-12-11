using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>ScriptableObject skin option providing the main track sprite and the extra left/right edge sprites consumed by SkinService.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[CreateAssetMenu(fileName = "Track", menuName = "Skin Option/Track")]
	public class TrackSkinOption : ScriptableObject
	{
		public string Name;
	
		/// <summary>Serialized source sprite assigned to the track and track-extra-edge renderers.</summary>
		[SerializeField]
		private Sprite trackSkin;
	
		/// <summary>Serialized source sprite assigned to the left and right track extra renderers.</summary>
		[SerializeField]
		private Sprite trackExtraSkin;
	
		/// <summary>Loaded external sprite for the main track surface and its edges.</summary>
		public ExternalSprite TrackSkin { get; private set; }
	
		/// <summary>Loaded external sprite for the decorative left and right track extras.</summary>
		public ExternalSprite TrackExtraSkin { get; private set; }
	
		/// <summary>Wraps the serialized sprites in ExternalSprite instances resolved from the skin's 'Track' asset subdirectory.</summary>
		internal void RegisterExternalSkin()
		{
			TrackSkin = new ExternalSprite(trackSkin, "Track", fullRect: true);
			TrackExtraSkin = new ExternalSprite(trackExtraSkin, "Track", fullRect: true);
		}
	
		/// <summary>Asynchronously loads the registered track sprites before they are applied to the scene.</summary>
		internal async UniTask LoadExternalSkin()
		{
			await TrackSkin.Load();
			await TrackExtraSkin.Load();
		}
	
		/// <summary>Releases the loaded track sprites when the skin is torn down.</summary>
		internal void UnloadExternalSkin()
		{
			TrackSkin.Unload();
			TrackExtraSkin.Unload();
		}
	}
	
}