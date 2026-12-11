using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using ArcCreate.Compose.Components;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.SceneTransition;
using Cysharp.Threading.Tasks;
using Unity.Collections;
using UnityEngine;

namespace ArcCreate.Compose.Rendering
{
	/// <summary>Captures gameplay cameras frame by frame and streams raw ARGB pixels into an ffmpeg process to export a video, restoring camera targets and time scale afterwards.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class FrameRenderer : IDisposable
	{
		public delegate void RenderStatusDelegate(TimeSpan passed, TimeSpan remaining);
	
		private readonly RenderTexture renderTexture;
	
		private readonly Texture2D texture2D;
	
		private readonly Camera[] cameras;
	
		private readonly RenderTexture[] defaultRenderTextures;
	
		private readonly string outputPath;
	
		private readonly float startRenderingTime;
	
		private readonly float endRenderingTime;
	
		private readonly AudioRenderer audioRenderer;
	
		private readonly GameplayViewport gameplayViewport;
	
		private readonly RenderSetting settings;
	
		private readonly bool showShutter;
	
		private readonly TransitionSequence transitionSequence;
	
		private byte[] cachedByteArray;
	
		public Texture2D Texture2D => texture2D;
	
		public FrameRenderer(string outputPath, Camera[] cameras, RenderSetting settings, int from, int to, AudioRenderer audioRenderer, bool showShutter, GameplayViewport gameplayViewport, TransitionSequence transitionSequence)
		{
			this.audioRenderer = audioRenderer;
			this.showShutter = showShutter;
			this.gameplayViewport = gameplayViewport;
			this.settings = settings;
			this.cameras = cameras;
			this.outputPath = outputPath;
			this.transitionSequence = transitionSequence;
			startRenderingTime = (float)from / 1000f;
			endRenderingTime = (float)to / 1000f;
			renderTexture = new RenderTexture(settings.Width, settings.Height, 24, RenderTextureFormat.ARGB32);
			texture2D = new Texture2D(settings.Width, settings.Height, TextureFormat.ARGB32, mipChain: false, linear: true);
			defaultRenderTextures = new RenderTexture[cameras.Length];
			for (int i = 0; i < cameras.Length; i++)
			{
				defaultRenderTextures[i] = cameras[i].targetTexture;
			}
		}
	
		public void Dispose()
		{
			UnityEngine.Object.Destroy(renderTexture);
			UnityEngine.Object.Destroy(texture2D);
		}
	
		/// <summary>Runs the capture loop, writing each rendered frame to ffmpeg and reporting elapsed/remaining render time through the ETA callback.</summary>
		public async UniTask RenderVideo(CancellationToken token, RenderStatusDelegate onETA)
		{
			if (!TestFfmpeg())
			{
				return;
			}
			RenderTexture activeRT = RenderTexture.active;
			gameplayViewport.enabled = false;
			Services.Gameplay.SetCameraViewportRect(new Rect(0f, 0f, 1f, 1f));
			Services.Gameplay.SetCameraEnabled(true);
			Camera[] renderCameras = cameras;
			foreach (Camera renderCamera in renderCameras)
			{
				renderCamera.targetTexture = renderTexture;
			}
			Process ffmpegProcess = null;
			BinaryWriter ffmpegWriter = null;
			try
			{
				ffmpegProcess = GetFFmpegProcess(outputPath, audioRenderer.SfxAudioList);
				ffmpegWriter = new BinaryWriter(ffmpegProcess.StandardInput.BaseStream);
			}
			catch (Exception startException)
			{
				UnityEngine.Debug.LogError(I18n.S("Compose.Exception.Render.FFmpeg.Start", new Dictionary<string, object>
				{
					{ "Message", startException.Message },
					{ "StackTrace", startException.StackTrace }
				}));
				ffmpegProcess?.Dispose();
				ffmpegWriter?.Close();
			}
			try
			{
				DateTime startAt = DateTime.Now;
				Time.captureFramerate = Mathf.RoundToInt(settings.Fps);
				Services.Gameplay.Audio.AudioTiming = Mathf.RoundToInt(startRenderingTime * 1000f);
				Services.Gameplay.Audio.IsRendering = true;
				Services.Grid.IsGridEnabled = false;
				Services.Cursor.EnableLaneCursor = false;
				await Services.Gameplay.Audio.PrepareVideoPlayback();
				await UniTask.Delay(500);
				bool shouldUpdateTiming = false;
				float unityStartTime = Time.time;
				float bonusDuration = 0f;
				if (showShutter)
				{
					transitionSequence.Show().ContinueWith(() => UniTask.Delay(transitionSequence.WaitDurationMs)).ContinueWith(transitionSequence.Hide)
						.ContinueWith(delegate
						{
							shouldUpdateTiming = true;
						})
						.AttachExternalCancellation(token)
						.Forget();
					unityStartTime += transitionSequence.FullSequenceSeconds;
					bonusDuration = transitionSequence.FullSequenceSeconds;
				}
				else
				{
					shouldUpdateTiming = true;
				}
				while (!token.IsCancellationRequested && !ffmpegProcess.HasExited)
				{
					Time.timeScale = 1f;
					await UniTask.Yield(PlayerLoopTiming.PostLateUpdate);
					Camera[] frameCameras = cameras;
					foreach (Camera frameCamera in frameCameras)
					{
						frameCamera.targetTexture = renderTexture;
						RenderTexture.active = frameCamera.targetTexture;
						frameCamera.Render();
					}
					texture2D.ReadPixels(new Rect(0f, 0f, settings.Width, settings.Height), 0, 0);
					texture2D.Apply();
					NativeArray<byte> rawTextureData = texture2D.GetRawTextureData<byte>();
					if (cachedByteArray == null || cachedByteArray.Length != rawTextureData.Length)
					{
						cachedByteArray = new byte[rawTextureData.Length];
					}
					rawTextureData.CopyTo(cachedByteArray);
					ffmpegWriter.Write(cachedByteArray);
					float elapsed = Time.time - unityStartTime;
					float currentTiming = elapsed + startRenderingTime;
					bool shouldStop = currentTiming * 1000f > (float)Services.Gameplay.Audio.AudioLength || currentTiming > endRenderingTime;
					if (shouldStop && shouldUpdateTiming)
					{
						break;
					}
					if (shouldUpdateTiming)
					{
						Services.Gameplay.Audio.SetAudioTimingSilent(Mathf.RoundToInt(currentTiming * 1000f + (float)Settings.GlobalAudioOffset.Value));
					}
					Time.timeScale = 0f;
					DateTime now = DateTime.Now;
					TimeSpan passed = now - startAt;
					double progressRatio = (currentTiming - startRenderingTime + bonusDuration) / passed.TotalSeconds;
					if (progressRatio > Mathf.Epsilon)
					{
						TimeSpan remaining = TimeSpan.FromSeconds((endRenderingTime - currentTiming + bonusDuration) / progressRatio);
						onETA(passed, remaining);
					}
				}
			}
			catch (Exception writeException)
			{
				UnityEngine.Debug.LogError(I18n.S("Compose.Exception.Render.FFmpeg.Write", new Dictionary<string, object>
				{
					{ "Message", writeException.Message },
					{ "StackTrace", writeException.StackTrace }
				}));
			}
			finally
			{
				ffmpegProcess?.StandardInput.BaseStream.Close();
				ffmpegProcess?.WaitForExit();
				ffmpegProcess?.Dispose();
				ffmpegWriter?.Close();
				await UniTask.DelayFrame(60);
				RenderTexture.active = activeRT;
				for (int j = 0; j < cameras.Length; j++)
				{
					cameras[j].targetTexture = defaultRenderTextures[j];
				}
				Time.captureFramerate = 0;
				Time.timeScale = 1f;
				transitionSequence.DisableGameObject();
				gameplayViewport.enabled = true;
				Services.Gameplay.Audio.IsRendering = false;
				Directory.Delete(GetPath(), recursive: true);
			}
		}
	
		private bool TestFfmpeg()
		{
			try
			{
				Process process = new Process();
				ProcessStartInfo processStartInfo = new ProcessStartInfo();
				processStartInfo.FileName = Settings.FFmpegPath.Value;
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				process.StartInfo = processStartInfo;
				process.Start();
				return true;
			}
			catch (Exception)
			{
				UnityEngine.Debug.LogError(I18n.S("Compose.Exception.Render.FFmpeg.NotFound", new object[1] { Settings.FFmpegPath.Value }));
				return false;
			}
		}
	
		/// <summary>Builds and starts the ffmpeg command that mixes the raw video pipe with the song and per-SFX audio tracks, returning the running process.</summary>
		private Process GetFFmpegProcess(string videoPath, List<string> sfxAudioList)
		{
			string path = GetPath();
			int width = settings.Width - settings.Width % 2;
			if (width <= 2)
			{
				width = 2;
			}
			int height = settings.Height - settings.Height % 2;
			if (height <= 2)
			{
				height = 2;
			}
			string escapedPath = videoPath.Replace("\"", "\\\"");
			if (!escapedPath.ToLower().EndsWith(".mp4"))
			{
				escapedPath += ".mp4";
			}
			UnityEngine.Debug.Log("Writing to " + escapedPath);
			string sfxArguments = "";
			List<string>.Enumerator sfxEnumerator = sfxAudioList.GetEnumerator();
			while (sfxEnumerator.MoveNext())
			{
				string sfxFileName = "sfx_" + sfxEnumerator.Current + ".wav";
				string sfxPath = Path.Combine(path, sfxFileName);
				sfxArguments = sfxArguments + "-i \"" + sfxPath + "\" ";
			}
			sfxEnumerator.Dispose();
			string rawVideoArguments = string.Format(" -f rawvideo -pixel_format argb -video_size {0}x{1} -framerate {2} -i pipe: ", settings.Width, settings.Height, settings.Fps);
			string sfxAudioPath = Path.Combine(path, "sfx.wav");
			string songAudioPath = Path.Combine(path, "song.wav");
			string mixArguments = string.Format("-filter_complex amix=inputs={0}:duration=longest ", sfxAudioList.Count + 2);
			string crfArguments = string.Format("-crf {0} ", settings.Crf);
			string scaleArguments = string.Format("-vf vflip,scale={0}x{1} ", width, height);
			string arguments = rawVideoArguments + "-i \"" + sfxAudioPath + "\" -i \"" + songAudioPath + "\" " + sfxArguments + mixArguments + "-c:v libx264 -c:a aac -pix_fmt yuv420p " + crfArguments + scaleArguments + "-b:a 384k -bf 2 -flags +cgop -movflags +faststart -preset ultrafast -y -- \"" + escapedPath + "\"";
			Process process = new Process();
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = Settings.FFmpegPath.Value;
			processStartInfo.Arguments = arguments;
			processStartInfo.UseShellExecute = false;
			processStartInfo.RedirectStandardInput = true;
			processStartInfo.RedirectStandardError = true;
			processStartInfo.CreateNoWindow = true;
			process.StartInfo = processStartInfo;
			process.EnableRaisingEvents = true;
			process.Start();
			process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs eventArgs)
			{
				UnityEngine.Debug.Log(eventArgs.Data);
			};
			process.BeginErrorReadLine();
			process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs eventArgs)
			{
				UnityEngine.Debug.Log(eventArgs.Data);
			};
			process.BeginOutputReadLine();
			return process;
		}
	
		/// <summary>Resolves a file path inside the project's .rendering directory, creating that directory when it does not yet exist.</summary>
		private string GetPath(string fileName = "")
		{
			ProjectSettings currentProject = Services.Project.CurrentProject;
			string projectDirectory = Path.GetDirectoryName(currentProject.Path);
			string renderPath = Path.Combine(projectDirectory, ".rendering", fileName);
			string renderDirectory = Path.GetDirectoryName(renderPath);
			if (!Directory.Exists(renderDirectory))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(renderPath));
			}
			return renderPath;
		}
	}
	
}