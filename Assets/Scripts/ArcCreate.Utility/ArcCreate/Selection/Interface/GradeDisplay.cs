using System;
using ArcCreate.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Selection.Interface
{
	/// <summary>Swaps the Image sprite to the entry in gradeSprites matching the assigned Grade.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[RequireComponent(typeof(Image))]
	public class GradeDisplay : MonoBehaviour
	{
		[Serializable]
		private struct GradeSprite
		{
			public Grade Grade;
	
			public Sprite Sprite;
		}
	
		[SerializeField]
		private GradeSprite[] gradeSprites;
	
		/// <summary>Sets the Image sprite matching grade, or leaves it unchanged when gradeSprites is empty or has no matching entry.</summary>
		public void Display(Grade grade)
		{
			Image component = GetComponent<Image>();
			GradeSprite[] sprites = gradeSprites;
			if (sprites.Length <= 0)
			{
				return;
			}
			int spriteCount = sprites.Length;
			int spriteIndex = 0;
			while (sprites[spriteIndex].Grade != grade)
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