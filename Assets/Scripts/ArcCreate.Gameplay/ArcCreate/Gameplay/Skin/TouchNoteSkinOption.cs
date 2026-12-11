using System.IO;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Gamemode note skin option for Touch mode, loading its sprites from the "Note/Touch" external-asset subdirectory.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[CreateAssetMenu(fileName = "GamemodeNoteSkin", menuName = "Skin Option/NoteGamemode/Joycon")]
	public class TouchNoteSkinOption : GamemodeNoteSkinOption
	{
		[SerializeField]
		private Texture tapSkin;
	
		[SerializeField]
		private Texture holdSkin;
	
		[SerializeField]
		private Texture arcTapSkin;
	
		[SerializeField]
		private Texture arcCapSprite;
	
		public ExternalTexture TapSkin { get; private set; }
	
		public ExternalTexture HoldSkin { get; private set; }
	
		public ExternalTexture ArcCapSprite { get; private set; }
	
		public ExternalTexture ArcTapSkinTexture { get; private set; }
	
		/// <summary>Uses the dedicated ArcTap SFX texture when the note has a non-empty SFX other than "none", otherwise falls back to the regular arc-tap skin.</summary>
		public override Texture GetArcTapSkin(ArcTap note)
		{
			ExternalTexture externalTexture;
			if (note.Sfx != "none" && !string.IsNullOrEmpty(note.Sfx))
			{
				externalTexture = base.ArcTapSfxTexture;
			}
			else
			{
				externalTexture = ArcTapSkinTexture;
			}
	
			return externalTexture.Value;
		}
	
		public override Texture GetHoldSkin(Hold note)
		{
			return HoldSkin.Value;
		}
	
		public override (Texture, Color) GetTapSkin(Tap note)
		{
			return (TapSkin.Value, ConnectionLineColor);
		}
	
		public override Texture GetArcCapSprite(Arc arc)
		{
			return ArcCapSprite.Value;
		}
	
		/// <summary>Wraps the serialized textures in ExternalTexture instances rooted at the shared "Note/Touch" subdirectory.</summary>
		internal override void RegisterExternalSkin()
		{
			base.RegisterExternalSkin();
			string subDirectory = Path.Combine("Note", "Touch");
			TapSkin = new ExternalTexture(tapSkin, subDirectory);
			HoldSkin = new ExternalTexture(holdSkin, subDirectory);
			ArcCapSprite = new ExternalTexture(arcCapSprite, subDirectory);
			ArcTapSkinTexture = new ExternalTexture(arcTapSkin, subDirectory);
		}
	
		internal override async UniTask LoadExternalSkin()
		{
			await base.LoadExternalSkin();
			await TapSkin.Load();
			await HoldSkin.Load();
			await ArcCapSprite.Load();
			await ArcTapSkinTexture.Load();
		}
	
		internal override void UnloadExternalSkin()
		{
			base.UnloadExternalSkin();
			TapSkin.Unload();
			HoldSkin.Unload();
			ArcCapSprite.Unload();
			ArcTapSkinTexture.Unload();
		}
	}
	
}