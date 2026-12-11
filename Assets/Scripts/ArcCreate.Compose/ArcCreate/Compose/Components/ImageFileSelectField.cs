using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>File select field that loads the selected image into a RawImage preview, showing a hint and hiding the preview when the path is invalid.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-23-20-773Z-c11a53af", Notes = 1)]
	public class ImageFileSelectField : FileSelectField
	{
		/// <summary>RawImage that renders the texture downloaded from the currently selected image file.</summary>
		[SerializeField]
		private RawImage previewImage;
	
		/// <summary>Placeholder object shown while no valid image is selected or the selected path is invalid.</summary>
		[SerializeField]
		private GameObject hint;
	
		protected override void OnInvalidFilePath()
		{
			previewImage.gameObject.SetActive(value: false);
			hint.SetActive(value: true);
		}
	
		protected override void OnValidFilePath(FilePath path)
		{
			if (previewImage.texture != null)
			{
				UnityEngine.Object.Destroy(previewImage.texture);
			}
			previewImage.gameObject.SetActive(value: true);
			StartLoadingImage(path.FullPath).Forget();
			hint.SetActive(value: false);
		}
	
		protected new void Awake()
		{
			base.Awake();
			previewImage.texture = null;
			previewImage.gameObject.SetActive(value: false);
			hint.SetActive(value: true);
		}
	
		private async UniTask StartLoadingImage(string path)
		{
			string uri = Uri.EscapeUriString("file:///" + path.Replace("\\", "/"));
			using UnityWebRequest request = UnityWebRequestTexture.GetTexture(uri);
			await new UnityWebRequestAsyncOperationAwaitable(request.SendWebRequest());
			if (string.IsNullOrEmpty(request.error))
			{
				previewImage.texture = DownloadHandlerTexture.GetContent(request);
			}
			else
			{
				Dictionary<string, object> args = new Dictionary<string, object>();
				args.Add("Path", path);
				args.Add("Error", request.error);
				throw new IOException(I18n.S("Compose.Exception.LoadImage", args));
			}
		}
	
		private readonly struct UnityWebRequestAsyncOperationAwaitable : ICriticalNotifyCompletion
		{
			private readonly UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter;
	
			public UnityWebRequestAsyncOperationAwaitable(UnityWebRequestAsyncOperation operation)
			{
				awaiter = UnityAsyncExtensions.GetAwaiter(operation);
			}
	
			public bool IsCompleted
			{
				get
				{
					return awaiter.IsCompleted;
				}
			}
	
			public UnityWebRequestAsyncOperationAwaitable GetAwaiter()
			{
				return this;
			}
	
			public void OnCompleted(Action continuation)
			{
				awaiter.OnCompleted(continuation);
			}
	
			public void UnsafeOnCompleted(Action continuation)
			{
				awaiter.UnsafeOnCompleted(continuation);
			}
	
			public UnityWebRequest GetResult()
			{
				return awaiter.GetResult();
			}
		}
	}
	
}