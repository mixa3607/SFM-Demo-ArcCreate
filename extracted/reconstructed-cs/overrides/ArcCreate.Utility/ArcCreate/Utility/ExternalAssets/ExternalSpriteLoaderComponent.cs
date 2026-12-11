using System;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Utility.ExternalAssets;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class ExternalSpriteLoaderComponent : MonoBehaviour
{
	[SerializeField]
	private string[] subdirectories;

	[SerializeField]
	private bool loadFullRect;

	private SpriteRenderer spriteRenderer;

	private Image image;

	private ExternalSprite externalSprite;

	private void Awake()
	{
		bool hasSpriteRenderer = TryGetComponent<SpriteRenderer>(out spriteRenderer);
		bool hasImage = TryGetComponent<Image>(out image);
		if (!hasSpriteRenderer && !hasImage)
		{
			throw new Exception("Must attach either an image component or a sprite renderer component to this object");
		}
		string subDirectory = Path.Combine(subdirectories);
		Sprite original = hasSpriteRenderer ? spriteRenderer.sprite : image.sprite;
		externalSprite = new ExternalSprite(original, subDirectory, loadFullRect);
		StartLoading().Forget();
	}

	private async UniTask StartLoading()
	{
		await externalSprite.Load();
		if (spriteRenderer != null)
		{
			spriteRenderer.sprite = externalSprite.Value;
		}
		if (image != null)
		{
			image.sprite = externalSprite.Value;
		}
	}

	private void OnDestroy()
	{
		externalSprite.Unload();
		if (spriteRenderer != null)
		{
			spriteRenderer.sprite = externalSprite.Value;
		}
		if (image != null)
		{
			image.sprite = externalSprite.Value;
		}
	}
}
