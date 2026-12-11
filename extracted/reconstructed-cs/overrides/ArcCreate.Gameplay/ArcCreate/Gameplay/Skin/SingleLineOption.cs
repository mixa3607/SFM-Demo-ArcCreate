using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[CreateAssetMenu(fileName = "SingleLine", menuName = "Skin Option/SingleLine")]
public class SingleLineOption : ScriptableObject
{
    public string Name;

    public bool Enable;

    [SerializeField]
    private Sprite singleLineSkin;

    public ExternalSprite SingleLineSkin { get; private set; }

    internal void RegisterExternalSkin()
    {
        SingleLineSkin = new ExternalSprite(singleLineSkin, "SingleLine");
    }

    internal async UniTask LoadExternalSkin()
    {
        await SingleLineSkin.Load();
    }

    internal void UnloadExternalSkin()
    {
        SingleLineSkin.Unload();
    }
}
