using System.IO;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public abstract class GamemodeNoteSkinOption : ScriptableObject, INoteSkinProvider
{
	public string Name;

	[SerializeField]
	private Texture arcTapSfxSkin;

	public Color ConnectionLineColor;

	public ExternalTexture ArcTapSfxTexture { get; private set; }

	public abstract (Texture, Color) GetTapSkin(Tap note);

	public abstract Texture GetHoldSkin(Hold note);

	public abstract Texture GetArcTapSkin(ArcTap note);

	public abstract Texture GetArcCapSprite(Arc arc);

	internal virtual void RegisterExternalSkin()
	{
		ArcTapSfxTexture = new ExternalTexture(arcTapSfxSkin, Path.Combine("Note", "SfxTap"));
	}

	internal virtual async UniTask LoadExternalSkin()
	{
		await ArcTapSfxTexture.Load();
	}

	internal virtual void UnloadExternalSkin()
	{
		ArcTapSfxTexture.Unload();
	}
}
