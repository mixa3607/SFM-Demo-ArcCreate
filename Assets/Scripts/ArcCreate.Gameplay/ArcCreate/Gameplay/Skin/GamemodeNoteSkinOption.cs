using System.IO;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Base ScriptableObject providing note/arc skin textures for one input mode (touch or joycon); NoteSkinOption selects between concrete subclasses at runtime.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public abstract class GamemodeNoteSkinOption : ScriptableObject, INoteSkinProvider
	{
		public string Name;
	
		/// <summary>Source texture used for arc taps whose Sfx field names a custom sound effect.</summary>
		[SerializeField]
		private Texture arcTapSfxSkin;
	
		/// <summary>Color applied to tap connection lines, returned alongside tap skin from GetTapSkin.</summary>
		public Color ConnectionLineColor;
	
		/// <summary>External texture wrapper loaded from the Note/SfxTap directory during skin registration.</summary>
		public ExternalTexture ArcTapSfxTexture { get; private set; }
	
		public abstract (Texture, Color) GetTapSkin(Tap note);
	
		public abstract Texture GetHoldSkin(Hold note);
	
		public abstract Texture GetArcTapSkin(ArcTap note);
	
		public abstract Texture GetArcCapSprite(Arc arc);
	
		/// <summary>Wraps the serialized Sfx texture into an ExternalTexture resolved under Note/SfxTap; subclasses extend this to register their own textures.</summary>
		internal virtual void RegisterExternalSkin()
		{
			ArcTapSfxTexture = new ExternalTexture(arcTapSfxSkin, Path.Combine("Note", "SfxTap"));
		}
	
		/// <summary>Loads the Sfx arc tap texture; overrides should await base before loading their own textures.</summary>
		internal virtual async UniTask LoadExternalSkin()
		{
			await ArcTapSfxTexture.Load();
		}
	
		internal virtual void UnloadExternalSkin()
		{
			ArcTapSfxTexture.Unload();
		}
	}
	
}