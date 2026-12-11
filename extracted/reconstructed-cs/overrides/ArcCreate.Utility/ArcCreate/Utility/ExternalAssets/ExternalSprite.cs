using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Utility.ExternalAssets;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public class ExternalSprite
{
	private static readonly string[] Extensions = new string[2] { ".jpg", ".png" };

	private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

	private readonly Sprite original;

	private readonly string subDirectory;

	private readonly bool fullRect;

	private Sprite external;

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
