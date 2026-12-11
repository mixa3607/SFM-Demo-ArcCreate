using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[CreateAssetMenu(fileName = "Track", menuName = "Skin Option/Track")]
public class TrackSkinOption : ScriptableObject
{
	public string Name;

	[SerializeField]
	private Sprite trackSkin;

	[SerializeField]
	private Sprite trackExtraSkin;

	public ExternalSprite TrackSkin { get; private set; }

	public ExternalSprite TrackExtraSkin { get; private set; }

	internal void RegisterExternalSkin()
	{
		TrackSkin = new ExternalSprite(trackSkin, "Track", fullRect: true);
		TrackExtraSkin = new ExternalSprite(trackExtraSkin, "Track", fullRect: true);
	}

	internal async UniTask LoadExternalSkin()
	{
		await TrackSkin.Load();
		await TrackExtraSkin.Load();
	}

	internal void UnloadExternalSkin()
	{
		TrackSkin.Unload();
		TrackExtraSkin.Unload();
	}
}
