using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>ScriptableObject skin option describing a single-line track skin, selected by SkinService via the SingleLineSkin name lookup and falling back to AlignmentOption.DefaultSingleLineOption.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[CreateAssetMenu(fileName = "SingleLine", menuName = "Skin Option/SingleLine")]
	public class SingleLineOption : ScriptableObject
	{
	    /// <summary>Lookup key matched against the saved SingleLineSkin option name when SkinService resolves the active skin.</summary>
	    public string Name;
	
	    /// <summary>Controls whether SkinService enables both single-line renderers when this option is applied.</summary>
	    public bool Enable;
	
	    /// <summary>Serialized source sprite that is wrapped into SingleLineSkin and loaded from the "SingleLine" external asset subdirectory.</summary>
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
	
}