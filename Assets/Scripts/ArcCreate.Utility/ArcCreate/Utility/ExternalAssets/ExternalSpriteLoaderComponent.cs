using System;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Utility.ExternalAssets
{
	/// <summary>MonoBehaviour that replaces the attached SpriteRenderer or Image sprite with an external skin-folder override and restores the original on destroy.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class ExternalSpriteLoaderComponent : MonoBehaviour
	{
		/// <summary>Path segments combined into the subfolder under the skin folder where the override image is looked up.</summary>
		[SerializeField]
		private string[] subdirectories;
	
		/// <summary>Passed to ExternalSprite; when true the loaded override sprite is created with a FullRect mesh.</summary>
		[SerializeField]
		private bool loadFullRect;
	
		/// <summary>Optional world-space sprite renderer cached in Awake and updated when loading completes.</summary>
		private SpriteRenderer spriteRenderer;
	
		/// <summary>Optional UI image cached in Awake and updated when loading completes.</summary>
		private Image image;
	
		/// <summary>Wrapper holding the original sprite and its lazily loaded external override.</summary>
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
	
}