using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Utility.ExternalAssets
{
	/// <summary>Wraps a built-in sprite that can be replaced by a same-named image file under the Skin folder, caching loaded textures across instances.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
	public class ExternalSprite
	{
		/// <summary>Supported image extensions, probed in order so earlier formats win when duplicates exist.</summary>
		private static readonly string[] Extensions = new string[2] { ".jpg", ".png" };
	
		/// <summary>Maps resolved file paths to loaded sprites so repeated loads share one texture; cleared by ClearCache.</summary>
		private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
	
		private readonly Sprite original;
	
		private readonly string subDirectory;
	
		/// <summary>Whether the replacement sprite uses FullRect mesh generation instead of the default tight packing.</summary>
		private readonly bool fullRect;
	
		private Sprite external;
	
		/// <summary>Returns the loaded external sprite when available, otherwise falls back to the original built-in sprite.</summary>
		public Sprite Value
		{
			get
			{
				if (external != null)
				{
					return external;
				}
				return original;
			}
		}
	
		public ExternalSprite(Sprite original, string subDirectory, bool fullRect = false)
		{
			this.original = original;
			this.subDirectory = subDirectory;
			this.fullRect = fullRect;
		}
	
		public static void ClearCache()
		{
			Cache.Clear();
		}
	
		/// <summary>Searches the Skin folder for a matching extension, loading and caching a texture that preserves the original sprite's wrap mode, pivot, and pixels-per-unit.</summary>
		public async UniTask Load()
		{
			foreach (string extension in Extensions)
			{
				string path = (string.IsNullOrEmpty(subDirectory)
					? Path.Combine(ExternalAssetsCommon.SkinFolderPath, original.name + extension)
					: Path.Combine(ExternalAssetsCommon.SkinFolderPath, subDirectory, original.name + extension));
				if (!File.Exists(path))
				{
					continue;
				}
				if (Cache.TryGetValue(path, out var value))
				{
					external = value;
					return;
				}
				string uri = Uri.EscapeUriString("file:///" + path.Replace("\\", "/"));
				using (UnityWebRequest req = UnityWebRequestTexture.GetTexture(uri))
				{
					UnityWebRequestAsyncOperation asyncOperation = req.SendWebRequest();
					UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = UnityAsyncExtensions.GetAwaiter(asyncOperation);
					if (!awaiter.IsCompleted)
					{
						UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
						awaiter.UnsafeOnCompleted(() => completionSource.TrySetResult());
						await completionSource.Task;
					}
					UnityWebRequest result = awaiter.GetResult();
					if (string.IsNullOrWhiteSpace(result.error))
					{
						Texture2D content = DownloadHandlerTexture.GetContent(result);
						content.wrapMode = original.texture.wrapMode;
						Vector2 pivot = new Vector2(original.pivot.x / original.rect.width, original.pivot.y / original.rect.height);
						Sprite sprite;
						if (fullRect)
						{
							sprite = Sprite.Create(content, new Rect(0f, 0f, content.width, content.height), pivot, original.pixelsPerUnit, 1u, SpriteMeshType.FullRect);
						}
						else
						{
							sprite = Sprite.Create(content, new Rect(0f, 0f, content.width, content.height), pivot);
						}
						Cache.Add(path, sprite);
						external = sprite;
					}
					else
					{
						Dictionary<string, object> args = new Dictionary<string, object>
						{
							{ "Path", path },
							{ "Error", result.error }
						};
						Debug.LogWarning(I18n.S("Gameplay.Exception.Skin", args));
					}
				}
				return;
			}
		}
	
		/// <summary>Destroys the externally loaded texture and sprite, reverting Value to the original sprite.</summary>
		public void Unload()
		{
			if (external != null)
			{
				UnityEngine.Object.Destroy(external.texture);
				UnityEngine.Object.Destroy(external);
				external = null;
			}
		}
	}
	
}