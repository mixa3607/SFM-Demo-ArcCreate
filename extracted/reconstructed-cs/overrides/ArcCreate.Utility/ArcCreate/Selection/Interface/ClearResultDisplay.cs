using System;
using ArcCreate.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Selection.Interface;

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

	[SerializeField]
	private ClearResultSprite[] resultSprites;

	public void Display(ClearResult result)
	{
		Image component = GetComponent<Image>();
		ClearResultSprite[] array = resultSprites;
		if (array.Length <= 0)
		{
			return;
		}
		int num = array.Length;
		int num2 = 0;
		while (array[num2].Result != result)
		{
			num2++;
			if (num2 >= num)
			{
				return;
			}
		}
		Sprite sprite = array[num2].Sprite;
		component.sprite = sprite;
	}
}
