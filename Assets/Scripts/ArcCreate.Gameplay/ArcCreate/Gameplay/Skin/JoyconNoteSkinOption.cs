using System.IO;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Note skin option for the Joycon gamemode, mapping notes to mirrored left/right textures based on lane or world X position.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	[CreateAssetMenu(fileName = "GamemodeNoteSkin", menuName = "Skin Option/NoteGamemode/Joycon")]
	public class JoyconNoteSkinOption : GamemodeNoteSkinOption
	{
		[SerializeField]
		private Texture tapSkinLeft;
	
		[SerializeField]
		private Texture tapSkinRight;
	
		[SerializeField]
		private Texture holdSkinLeft;
	
		[SerializeField]
		private Texture holdSkinRight;
	
		/// <summary>Arc cap textures indexed by Arc.Color; the last entry serves as the fallback when the color index is out of range.</summary>
		[SerializeField]
		private Texture[] arcCapSprites;
	
		[SerializeField]
		private Texture arcTapSkinLeft;
	
		[SerializeField]
		private Texture arcTapSkinMiddle;
	
		[SerializeField]
		private Texture arcTapSkinRight;
	
		public ExternalTexture TapSkinLeft
		{
			get;
			private set;
		}
	
		public ExternalTexture TapSkinRight
		{
			get;
			private set;
		}
	
		public ExternalTexture HoldSkinLeft
		{
			get;
			private set;
		}
	
		public ExternalTexture HoldSkinRight
		{
			get;
			private set;
		}
	
		public ExternalTexture[] ArcCapSprites
		{
			get;
			private set;
		}
	
		public ExternalTexture ArcTapSkinLeftTexture
		{
			get;
			private set;
		}
	
		public ExternalTexture ArcTapSkinMiddleTexture
		{
			get;
			private set;
		}
	
		public ExternalTexture ArcTapSkinRightTexture
		{
			get;
			private set;
		}
	
		/// <summary>Uses the Sfx tap texture when the note has an Sfx, otherwise the middle sprite within 0.5 world units or a mirrored left/right sprite by WorldX sign.</summary>
		public override Texture GetArcTapSkin(ArcTap note)
		{
			if (note.Sfx != "none" && !string.IsNullOrEmpty(note.Sfx))
			{
				return base.ArcTapSfxTexture.Value;
			}
	
			ExternalTexture externalTexture;
			if (Mathf.Abs(note.WorldX) <= 0.5f)
			{
				externalTexture = ArcTapSkinMiddleTexture;
			}
			else
			{
				externalTexture = ((note.WorldX > 0f) ? ArcTapSkinLeftTexture : ArcTapSkinRightTexture);
			}
	
			return externalTexture.Value;
		}
	
		public override Texture GetHoldSkin(Hold note)
		{
			ExternalTexture externalTexture = ((note.Lane > 2f) ? HoldSkinRight : HoldSkinLeft);
			return externalTexture.Value;
		}
	
		public override (Texture, Color) GetTapSkin(Tap note)
		{
			ExternalTexture externalTexture = ((note.Lane > 2f) ? TapSkinRight : TapSkinLeft);
			return (externalTexture.Value, ConnectionLineColor);
		}
	
		/// <summary>Selects the arc cap sprite by Arc.Color, falling back to the final sprite when the index exceeds the array bounds.</summary>
		public override Texture GetArcCapSprite(Arc arc)
		{
			if (arc.Color >= 0 && arc.Color <= ArcCapSprites.Length)
			{
				return ArcCapSprites[arc.Color].Value;
			}
	
			return ArcCapSprites[ArcCapSprites.Length - 1].Value;
		}
	
		internal override void RegisterExternalSkin()
		{
			base.RegisterExternalSkin();
			string subDirectory = Path.Combine("Note", "Joycon");
			TapSkinLeft = new ExternalTexture(tapSkinLeft, subDirectory);
			TapSkinRight = new ExternalTexture(tapSkinRight, subDirectory);
			HoldSkinLeft = new ExternalTexture(holdSkinLeft, subDirectory);
			HoldSkinRight = new ExternalTexture(holdSkinRight, subDirectory);
			ArcCapSprites = new ExternalTexture[arcCapSprites.Length];
			for (int i = 0; i < ArcCapSprites.Length; i++)
			{
				ArcCapSprites[i] = new ExternalTexture(arcCapSprites[i], subDirectory);
			}
			ArcTapSkinLeftTexture = new ExternalTexture(arcTapSkinLeft, subDirectory);
			ArcTapSkinMiddleTexture = new ExternalTexture(arcTapSkinMiddle, subDirectory);
			ArcTapSkinRightTexture = new ExternalTexture(arcTapSkinRight, subDirectory);
		}
	
		internal override async UniTask LoadExternalSkin()
		{
			await base.LoadExternalSkin();
			await TapSkinLeft.Load();
			await TapSkinRight.Load();
			await HoldSkinLeft.Load();
			await HoldSkinRight.Load();
			for (int i = 0; i < ArcCapSprites.Length; i++)
			{
				await ArcCapSprites[i].Load();
			}
			await ArcTapSkinLeftTexture.Load();
			await ArcTapSkinMiddleTexture.Load();
			await ArcTapSkinRightTexture.Load();
		}
	
		internal override void UnloadExternalSkin()
		{
			ArcTapSfxTexture.Unload();
			TapSkinLeft.Unload();
			TapSkinRight.Unload();
			HoldSkinLeft.Unload();
			HoldSkinRight.Unload();
			for (int i = 0; i < ArcCapSprites.Length; i++)
			{
				ArcCapSprites[i].Unload();
			}
			ArcTapSkinLeftTexture.Unload();
			ArcTapSkinMiddleTexture.Unload();
			ArcTapSkinRightTexture.Unload();
		}
	}
	
}