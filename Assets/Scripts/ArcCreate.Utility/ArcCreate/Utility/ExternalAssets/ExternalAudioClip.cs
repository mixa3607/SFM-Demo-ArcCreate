using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Utility.ExternalAssets
{
	/// <summary>Wraps an original AudioClip and lazily substitutes a WAV override loaded from the external Skin folder.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
	public class ExternalAudioClip
	{
		private static readonly string[] Extensions = new string[1] { ".wav" };
	
		/// <summary>Loaded override clips keyed by full file path, shared across instances to avoid re-decoding.</summary>
		private static readonly Dictionary<string, AudioClip> Cache = new Dictionary<string, AudioClip>();
	
		private readonly AudioClip original;
	
		/// <summary>Optional subfolder under SkinFolderPath where this clip's override is searched for.</summary>
		private readonly string subDirectory;
	
		private AudioClip external;
	
		/// <summary>Returns the loaded external override, falling back to the original clip when none is available.</summary>
		public AudioClip Value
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
	
		public ExternalAudioClip(AudioClip original, string subDirectory)
		{
			this.original = original;
			this.subDirectory = subDirectory;
		}
	
		public static void ClearCache()
		{
			Cache.Clear();
		}
	
		/// <summary>Looks up a .wav override in the Skin folder (using the cache when possible) and loads it asynchronously, logging a warning on failure.</summary>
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
				if (Cache.TryGetValue(path, out AudioClip cached))
				{
					external = cached;
					return;
				}
				string uri = Uri.EscapeUriString("file:///" + path.Replace("\\", "/"));
				using UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.WAV);
				UnityWebRequestAsyncOperation operation = req.SendWebRequest();
				UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = operation.GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					// Complete asynchronously, then propagate any UnityWebRequestException from GetResult.
					UniTaskCompletionSource completion = new UniTaskCompletionSource();
					awaiter.UnsafeOnCompleted(() => completion.TrySetResult());
					await completion.Task;
				}
				awaiter.GetResult();
				if (string.IsNullOrWhiteSpace(req.error))
				{
					AudioClip content = DownloadHandlerAudioClip.GetContent(req);
					Cache.Add(path, content);
					external = content;
				}
				else
				{
					Dictionary<string, object> args = new Dictionary<string, object>
					{
						{ "Path", path },
						{ "Error", req.error }
					};
					Debug.LogWarning(I18n.S("Gameplay.Exception.Skin", args));
				}
				return;
			}
		}
	
		/// <summary>Destroys the loaded external clip (if any) and reverts Value to the original clip.</summary>
		public void Unload()
		{
			if (external != null)
			{
				UnityEngine.Object.Destroy(external);
				external = null;
			}
		}
	}
	
}