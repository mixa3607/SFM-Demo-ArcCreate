using System;
using System.IO;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay;
using ArcCreate.SceneTransition;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Compose
{
	/// <summary>Compose scene entry point that loads the additive Gameplay scene, wires it into Services.Gameplay, and forwards Unity log messages to Services.Popups.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ComposeManager : SceneRepresentative
	{
		public override void OnUnloadScene()
		{
			Application.logMessageReceived -= OnLog;
		}
	
		protected override void OnSceneLoad()
		{
			Application.logMessageReceived += OnLog;
			LoadGameplayScene();
		}
	
		private void LoadGameplayScene()
		{
			GameplayManager gameplayManager = UnityEngine.Object.FindObjectOfType<GameplayManager>();
			if (gameplayManager != null)
			{
				UseGameplay(gameplayManager);
				return;
			}
	
			if (SceneTransitionManager.Instance == null)
			{
				return;
			}
	
			SceneTransitionManager.Instance.LoadSceneAdditive("Gameplay", (SceneRepresentative rep) =>
			{
				IGameplayControl gameplay = rep as IGameplayControl;
				UseGameplay(gameplay);
				StartCheckingStartupArgs();
			}).Forget();
		}
	
		private void UseGameplay(IGameplayControl gameplay)
		{
			if (gameplay == null)
			{
				throw new Exception("Could not load gameplay scene");
			}
	
			Services.Gameplay = gameplay;
			gameplay.EnablePauseMenu = false;
			gameplay.ShouldNotifyOnAudioEnd = false;
	
			TransitionScene transitionScene = TransitionScene.Instance;
			ICameraControl camera = gameplay.Camera;
			transitionScene.SetTargetCamera(camera.UICamera, "Topmost", 99);
			TransitionScene.Instance.TriangleTileGameObject.SetActive(value: false);
			TransitionScene.Instance.UpdateCameraStatus();
		}
	
		/// <summary>Opens a project passed as the first command-line argument when it exists and has a .arcproj extension.</summary>
		private void StartCheckingStartupArgs()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			if (commandLineArgs.Length >= 2 && File.Exists(commandLineArgs[1]) && commandLineArgs[1].EndsWith(".arcproj"))
			{
				Services.Project.OpenProject(commandLineArgs[1]);
			}
		}
	
		/// <summary>Maps Unity log types to Popups severity, appending the stack trace for errors, exceptions, and warnings.</summary>
		private void OnLog(string condition, string stackTrace, LogType type)
		{
			Severity severity;
			bool appendStackTrace;
			switch (type)
			{
			case LogType.Error:
			case LogType.Exception:
				severity = Severity.Error;
				appendStackTrace = true;
				break;
			case LogType.Warning:
				severity = Severity.Warning;
				appendStackTrace = true;
				break;
			default:
				severity = Severity.Info;
				appendStackTrace = false;
				break;
			}
	
			if (appendStackTrace)
			{
				condition = condition + "\n" + stackTrace;
			}
	
			Services.Popups.Notify(severity, condition);
		}
	}
	
}