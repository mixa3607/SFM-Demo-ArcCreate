using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.ChartFormat;
using ArcCreate.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Gameplay
{
	/// <summary>Shared ScriptableObject holding the current chart/skin state and gameplay events, mutated by loaders and dispatched through the internal Notify* methods.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 1)]
	[CreateAssetMenu(fileName = "GameplayData", menuName = "ScriptableObject/GameplayData")]
	public class GameplayData : ScriptableObject
	{
		[SerializeField]
		private Sprite defaultJacket;
	
		/// <summary>True while Background falls back to the skin's default, so a loaded texture is only destroyed when it was not the shared default.</summary>
		private bool isUsingDefaultBackground = true;
	
		/// <summary>True while Jacket falls back to defaultJacket, so a loaded texture is only destroyed when it was not the shared default.</summary>
		private bool isUsingDefaultJacket = true;
	
		public event Action OnChartFileLoad;
	
		public event Action OnSkinValuesChange;
	
		public event Action OnChartTimingEdit;
	
		public event Action OnChartCameraEdit;
	
		public event Action OnChartScenecontrolEdit;
	
		public event Action OnChartEdit;
	
		public event Action<int> OnGameplayUpdate;
	
		public event Action<PlayResult> OnPlayComplete;
	
		public State<Sprite> Background { get; } = new State<Sprite>();
	
		public State<Sprite> Jacket { get; } = new State<Sprite>();
	
		public State<string> Title { get; } = new State<string>();
	
		public State<string> Composer { get; } = new State<string>();
	
		public State<string> Illustrator { get; } = new State<string>();
	
		public State<string> Charter { get; } = new State<string>();
	
		public State<string> Alias { get; } = new State<string>();
	
		public State<string> DifficultyName { get; } = new State<string>();
	
		public State<Color> DifficultyColor { get; } = new State<Color>();
	
		public State<AudioClip> AudioClip { get; } = new State<AudioClip>();
	
		public State<int> AudioOffset { get; } = new State<int>();
	
		public State<float> BaseBpm { get; } = new State<float>();
	
		public State<float> TimingPointDensityFactor { get; } = new State<float>();
	
		public State<string> VideoBackgroundUrl { get; } = new State<string>();
	
		public State<bool> EnablePracticeMode { get; } = new State<bool>(false);
	
		public State<bool> EnableAutoplayMode { get; } = new State<bool>(false);
	
		public State<float> PlaybackSpeed { get; } = new State<float>(1f);
	
		private static Dictionary<string, object> CreateLoadExceptionArgs(object path, string error)
		{
			Dictionary<string, object> args = new Dictionary<string, object>();
			args.Add("Path", path);
			args.Add("Error", error);
			return args;
		}
	
		private static UniTask AwaitRequest(UnityWebRequestAsyncOperation operation)
		{
			UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = UnityAsyncExtensions.GetAwaiter(operation);
			if (awaiter.IsCompleted)
			{
				awaiter.GetResult();
				return UniTask.CompletedTask;
			}
			return AwaitRequestContinuation(awaiter);
		}
	
		private static UniTask AwaitRequestContinuation(UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter)
		{
			UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
			awaiter.UnsafeOnCompleted(delegate
			{
				try
				{
					awaiter.GetResult();
					completionSource.TrySetResult();
				}
				catch (Exception exception)
				{
					completionSource.TrySetException(exception);
				}
			});
			return completionSource.Task;
		}
	
		public void LoadAudio(string path)
		{
			if (AudioClip.Value != null)
			{
				UnityEngine.Object.Destroy(AudioClip.Value);
			}
			StartLoadingAudio(path).Forget();
		}
	
		public void LoadBackground(string path)
		{
			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				if (Background.Value != null && !isUsingDefaultBackground)
				{
					UnityEngine.Object.Destroy(Background.Value.texture);
					UnityEngine.Object.Destroy(Background.Value);
				}
				Texture2D texture = new Texture2D(1, 1);
				texture.wrapMode = TextureWrapMode.Clamp;
				byte[] data = File.ReadAllBytes(path);
				texture.LoadImage(data, markNonReadable: true);
				Background.Value = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
				isUsingDefaultBackground = false;
			}
			else
			{
				Background.Value = Services.Skin.DefaultBackground;
				isUsingDefaultBackground = true;
			}
		}
	
		public void LoadJacket(string path)
		{
			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				if (Jacket.Value != null && !isUsingDefaultJacket)
				{
					UnityEngine.Object.Destroy(Jacket.Value.texture);
					UnityEngine.Object.Destroy(Jacket.Value);
				}
				Texture2D texture = new Texture2D(1, 1);
				texture.wrapMode = TextureWrapMode.Clamp;
				byte[] data = File.ReadAllBytes(path);
				texture.LoadImage(data, markNonReadable: true);
				Jacket.Value = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
				isUsingDefaultJacket = false;
			}
			else
			{
				Jacket.Value = defaultJacket;
				isUsingDefaultJacket = true;
			}
		}
	
		public void LoadChart(ChartReader reader, string sfxParentFolder, IFileAccessWrapper fileAccess = null)
		{
			Services.Chart.LoadChart(reader);
			Services.Hitsound.LoadCustomSfxs(sfxParentFolder, fileAccess).Forget();
			OnChartFileLoad?.Invoke();
		}
	
		public void SetDefaultJacket()
		{
			Jacket.Value = defaultJacket;
			isUsingDefaultJacket = true;
		}
	
		public void SetDefaultBackground()
		{
			Background.Value = Services.Skin.DefaultBackground;
			isUsingDefaultBackground = true;
		}
	
		public async UniTask LoadAudioFromHttp(Uri uri, string ext)
		{
			if (AudioClip.Value != null)
			{
				UnityEngine.Object.Destroy(AudioClip.Value);
			}
			UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, (ext == ".ogg") ? AudioType.OGGVORBIS : AudioType.WAV);
			using (req)
			{
				await AwaitRequest(req.SendWebRequest());
				if (string.IsNullOrWhiteSpace(req.error))
				{
					AudioClip.Value = DownloadHandlerAudioClip.GetContent(req);
				}
				else
				{
					Dictionary<string, object> args = CreateLoadExceptionArgs(uri, req.error);
					throw new IOException(I18n.S("Gameplay.Exception.LoadAudio", args));
				}
			}
		}
	
		public async UniTask LoadJacketFromHttp(Uri uri)
		{
			if (Jacket.Value != null && !isUsingDefaultJacket)
			{
				UnityEngine.Object.Destroy(Jacket.Value.texture);
				UnityEngine.Object.Destroy(Jacket.Value);
			}
			UnityWebRequest req = UnityWebRequestTexture.GetTexture(uri);
			using (req)
			{
				await AwaitRequest(req.SendWebRequest());
				if (string.IsNullOrWhiteSpace(req.error))
				{
					Texture2D texture = DownloadHandlerTexture.GetContent(req);
					Jacket.Value = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
					isUsingDefaultJacket = false;
				}
				else
				{
					Jacket.Value = defaultJacket;
					isUsingDefaultJacket = true;
					Dictionary<string, object> args = CreateLoadExceptionArgs(uri, req.error);
					Debug.LogWarning(I18n.S("Gameplay.Exception.Skin", args));
				}
			}
		}
	
		public async UniTask LoadBackgroundFromHttp(Uri uri)
		{
			if (Background.Value != null && !isUsingDefaultBackground)
			{
				UnityEngine.Object.Destroy(Background.Value.texture);
				UnityEngine.Object.Destroy(Background.Value);
			}
			UnityWebRequest req = UnityWebRequestTexture.GetTexture(uri);
			using (req)
			{
				await AwaitRequest(req.SendWebRequest());
				if (string.IsNullOrWhiteSpace(req.error))
				{
					Texture2D texture = DownloadHandlerTexture.GetContent(req);
					Background.Value = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
					isUsingDefaultBackground = false;
				}
				else
				{
					Background.Value = Services.Skin.DefaultBackground;
					isUsingDefaultBackground = true;
					Dictionary<string, object> args = CreateLoadExceptionArgs(uri, req.error);
					Debug.LogWarning(I18n.S("Gameplay.Exception.Skin", args));
				}
			}
		}
	
		public void LoadVideoBackground(string path, bool isUri)
		{
			Services.Skin.SetVideoBackground(path, isUri);
		}
	
		internal async UniTask StartLoadingAudio(string path)
		{
			Uri uri = new Uri(path);
			AudioType audioType = path.EndsWith("wav") ? AudioType.WAV : AudioType.OGGVORBIS;
			UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, audioType);
			using (req)
			{
				await AwaitRequest(req.SendWebRequest());
				if (string.IsNullOrWhiteSpace(req.error))
				{
					AudioClip.Value = DownloadHandlerAudioClip.GetContent(req);
				}
				else
				{
					Dictionary<string, object> args = CreateLoadExceptionArgs(path, req.error);
					throw new IOException(I18n.S("Gameplay.Exception.LoadAudio", args));
				}
			}
		}
	
		/// <summary>Re-resolves the default background from the active skin and raises OnSkinValuesChange so skin-driven views refresh.</summary>
		internal void NotifySkinValuesChange()
		{
			if (isUsingDefaultBackground)
			{
				Background.Value = Services.Skin.DefaultBackground;
				isUsingDefaultBackground = true;
			}
			OnSkinValuesChange?.Invoke();
		}
	
		internal void NotifyChartTimingEdit()
		{
			OnChartTimingEdit?.Invoke();
		}
	
		internal void NotifyChartCameraEdit()
		{
			OnChartCameraEdit?.Invoke();
		}
	
		internal void NotifyChartScenecontrolEdit()
		{
			OnChartScenecontrolEdit?.Invoke();
		}
	
		internal void NotifyChartEdit()
		{
			OnChartEdit?.Invoke();
		}
	
		/// <summary>Forwards the current chart timing in milliseconds to OnGameplayUpdate; called every frame by GameplayManager.Update.</summary>
		internal void NotifyUpdate(int currentTiming)
		{
			OnGameplayUpdate?.Invoke(currentTiming);
		}
	
		internal void NotifyPlayComplete(PlayResult result)
		{
			OnPlayComplete?.Invoke(result);
		}
	}
	
}