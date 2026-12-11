using ArcCreate.Gameplay.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Skin asset that dispatches note-sprite lookups to a per-gamemode skin, choosing JoyconSkin for controller input modes and TouchSkin otherwise.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[CreateAssetMenu(fileName = "NoteSkin", menuName = "Skin Option/Note")]
	public class NoteSkinOption : ScriptableObject, INoteSkinProvider
	{
		/// <summary>Identifier matched against the requested note-skin name by SkinService.</summary>
		public string Name;
	
		/// <summary>Gamemode skin used for touch and other non-controller input modes.</summary>
		public GamemodeNoteSkinOption TouchSkin;
	
		/// <summary>Gamemode skin used for Controller and AutoController input modes.</summary>
		public GamemodeNoteSkinOption JoyconSkin;
	
		/// <summary>Input mode from the current settings, used to select which gamemode skin serves note lookups.</summary>
		private InputMode CurrentMode => (InputMode)Settings.InputMode.Value;
	
		public (Texture, Color) GetTapSkin(Tap note)
		{
			GamemodeNoteSkinOption option = (CurrentMode == InputMode.Controller || CurrentMode == InputMode.AutoController)
				? JoyconSkin
				: TouchSkin;
			return option.GetTapSkin(note);
		}
	
		public Texture GetHoldSkin(Hold note)
		{
			GamemodeNoteSkinOption option = (CurrentMode == InputMode.Controller || CurrentMode == InputMode.AutoController)
				? JoyconSkin
				: TouchSkin;
			return option.GetHoldSkin(note);
		}
	
		public Texture GetArcTapSkin(ArcTap note)
		{
			GamemodeNoteSkinOption option = (CurrentMode == InputMode.Controller || CurrentMode == InputMode.AutoController)
				? JoyconSkin
				: TouchSkin;
			return option.GetArcTapSkin(note);
		}
	
		public Texture GetArcCapSprite(Arc arc)
		{
			GamemodeNoteSkinOption option = (CurrentMode == InputMode.Controller || CurrentMode == InputMode.AutoController)
				? JoyconSkin
				: TouchSkin;
			return option.GetArcCapSprite(arc);
		}
	
		internal void RegisterExternalSkin()
		{
			TouchSkin.RegisterExternalSkin();
			JoyconSkin.RegisterExternalSkin();
		}
	
		internal async UniTask LoadExternalSkin()
		{
			await TouchSkin.LoadExternalSkin();
			await JoyconSkin.LoadExternalSkin();
		}
	
		internal void UnloadExternalSkin()
		{
			TouchSkin.UnloadExternalSkin();
			JoyconSkin.UnloadExternalSkin();
		}
	}
	
}