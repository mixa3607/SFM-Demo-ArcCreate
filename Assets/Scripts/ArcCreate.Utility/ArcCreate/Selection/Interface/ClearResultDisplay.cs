using System;
using ArcCreate.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Selection.Interface
{
	/// <summary>Selects and assigns the Image sprite matching a ClearResult, leaving the current sprite untouched when no mapping exists.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[RequireComponent(typeof(Image))]
	public class ClearResultDisplay : MonoBehaviour
	{
		[Serializable]
		private struct ClearResultSprite
		{
			public ClearResult Result;
	
			public Sprite Sprite;
		}
	
		/// <summary>Serialized lookup table mapping each ClearResult to the sprite shown on the required Image.</summary>
		[SerializeField]
		private ClearResultSprite[] resultSprites;
	
		public void Display(ClearResult result)
		{
			Image component = GetComponent<Image>();
			ClearResultSprite[] sprites = resultSprites;
			if (sprites.Length <= 0)
			{
				return;
			}
			int spriteCount = sprites.Length;
			int spriteIndex = 0;
			while (sprites[spriteIndex].Result != result)
			{
				spriteIndex++;
				if (spriteIndex >= spriteCount)
				{
					return;
				}
			}
			Sprite sprite = sprites[spriteIndex].Sprite;
			component.sprite = sprite;
		}
	}
	
}