using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Utility.ExternalAssets;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public class ExternalTexture
{
	private static readonly string[] Extensions = new string[2] { ".jpg", ".png" };

	private static readonly Dictionary<string, Texture> Cache = new Dictionary<string, Texture>();

	private readonly Texture original;

	private readonly string subDirectory;

	private Texture external;

	public Texture Value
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

	public ExternalTexture(Texture original, string subDirectory)
	{
		this.original = original;
		this.subDirectory = subDirectory;
	}

	public static void ClearCache()
	{
		Cache.Clear();
	}

	public async UniTask Load()
	{
		foreach (string extension in Extensions)
		{
			string path;
			if (string.IsNullOrEmpty(subDirectory))
			{
				path = Path.Combine(ExternalAssetsCommon.SkinFolderPath, original.name + extension);
			}
			else
			{
				path = Path.Combine(ExternalAssetsCommon.SkinFolderPath, subDirectory, original.name + extension);
			}
			if (!File.Exists(path))
			{
				continue;
			}
			if (Cache.TryGetValue(path, out var cached))
			{
				external = cached;
				return;
			}
			string escapedPath = path.Replace("\\", "/");
			string uri = Uri.EscapeUriString("file:///" + escapedPath);
			using UnityWebRequest req = UnityWebRequestTexture.GetTexture(uri);
			UnityWebRequestAsyncOperation asyncOperation = req.SendWebRequest();
			UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = UnityAsyncExtensions.GetAwaiter(asyncOperation);
			if (!awaiter.IsCompleted)
			{
				awaiter.UnsafeOnCompleted(delegate { });
			}
			await asyncOperation;
			UnityWebRequest webRequest = awaiter.GetResult();
			if (!string.IsNullOrWhiteSpace(webRequest.error))
			{
				Dictionary<string, object> args = new Dictionary<string, object>
				{
					{ "Path", path },
					{ "Error", webRequest.error }
				};
				Debug.LogWarning(I18n.S("Gameplay.Exception.Skin", args));
			}
			else
			{
				Texture2D content = DownloadHandlerTexture.GetContent(webRequest);
				content.wrapMode = original.wrapMode;
				Cache.Add(path, content);
				external = content;
			}
			return;
		}
	}

	public void Unload()
	{
		if (external != null)
		{
			UnityEngine.Object.Destroy(external);
			external = null;
		}
	}
}
