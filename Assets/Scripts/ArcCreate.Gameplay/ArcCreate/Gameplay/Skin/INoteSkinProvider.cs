using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Resolves the sprite/texture and tint used to render each gameplay note element, implemented per gamemode skin and delegated to by NoteSkinOption.</summary>
	public interface INoteSkinProvider
	{
		/// <summary>Returns the tap note's texture together with its color tint.</summary>
		(Texture, Color) GetTapSkin(Tap note);
	
		/// <summary>Returns the texture used for the hold note's body.</summary>
		Texture GetHoldSkin(Hold note);
	
		/// <summary>Returns the texture used for arc tap indicators.</summary>
		Texture GetArcTapSkin(ArcTap note);
	
		/// <summary>Returns the sprite used for the arc's endpoint caps.</summary>
		Texture GetArcCapSprite(Arc arc);
	}
	
}