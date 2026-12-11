using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Skin option bundling the critical line sprites and combo color that SkinService applies when an accent skin is selected.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[CreateAssetMenu(fileName = "Accent", menuName = "Skin Option/Accent")]
	public class AccentOption : ScriptableObject
	{
		public string Name;
	
		[SerializeField]
		private Sprite criticalLineSkin;
	
		[SerializeField]
		private Sprite criticalLineExtraSkin;
	
		/// <summary>Color assigned to the combo text, its outline, and its outline material by SkinService.AccentSkin.</summary>
		public Color ComboColor;
	
		/// <summary>External sprite applied to every critical line renderer while this accent skin is active.</summary>
		public ExternalSprite CriticalLineSkin { get; private set; }
	
		public ExternalSprite CriticalLineExtraSkin { get; private set; }
	
		internal void RegisterExternalSkin()
		{
			CriticalLineSkin = new ExternalSprite(criticalLineSkin, "CriticalLine");
			CriticalLineExtraSkin = new ExternalSprite(criticalLineExtraSkin, "CriticalLine");
		}
	
		internal async UniTask LoadExternalSkin()
		{
			await CriticalLineSkin.Load();
			await CriticalLineExtraSkin.Load();
		}
	
		internal void UnloadExternalSkin()
		{
			CriticalLineSkin.Unload();
			CriticalLineExtraSkin.Unload();
		}
	}
	
}