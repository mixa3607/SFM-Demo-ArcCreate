using System.Diagnostics;
using SFB;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Utility
{
	/// <summary>Static facade over StandaloneFileBrowser file dialogs and OS file-manager launching, shared by ArcCreate UI and localization code.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class Shell
	{
		public static string OpenFileDialog(string filterName, string[] extension, string title = "", string initPath = "")
		{
			return OpenFileDialog(new ExtensionFilter
			{
				Name = filterName,
				Extensions = extension
			}, title, initPath);
		}
	
		public static string SaveFileDialog(string filterName, string[] extension, string title = "", string initPath = "", string defaultName = "")
		{
			return SaveFileDialog(new ExtensionFilter
			{
				Name = filterName,
				Extensions = extension
			}, title, initPath, defaultName);
		}
	
		/// <summary>Opens a single-file picker and returns a local path, decoding any file:// URL emitted by UnityWebRequest; returns null when the dialog is cancelled.</summary>
		public static string OpenFileDialog(ExtensionFilter filter, string title = "", string initPath = "")
		{
			ExtensionFilter[] extensions = new ExtensionFilter[1] { filter };
			string[] paths = StandaloneFileBrowser.OpenFilePanel(title, initPath, extensions, multiselect: false);
			if (paths.Length == 0 || paths[0] == "")
			{
				return null;
			}
			string path = paths[0];
			if (path.StartsWith("file://"))
			{
				path = UnityWebRequest.UnEscapeURL(path.Replace("file://", ""));
			}
			return path;
		}
	
		/// <summary>Reveals selectPath with the native file manager (Explorer, xdg-open, or open); on Windows a null path is forwarded unchanged to Process.Start.</summary>
		public static void OpenExplorer(string selectPath)
		{
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.WindowsEditor || platform == RuntimePlatform.WindowsPlayer)
			{
				if (selectPath != null)
				{
					Process.Start(selectPath.Replace("/", "\\"));
				}
				else
				{
					Process.Start((string)null);
				}
				return;
			}
			Process process = new Process();
			ProcessStartInfo startInfo = process.StartInfo;
			startInfo.FileName = ((platform == RuntimePlatform.LinuxEditor || platform == RuntimePlatform.LinuxPlayer) ? "xdg-open" : "open");
			startInfo.Arguments = "\"" + selectPath + "\"";
			startInfo.UseShellExecute = false;
			process.Start();
			process.WaitForExit();
			process.Close();
		}
	
		/// <summary>Opens a save-file picker and returns the chosen local path, decoding file:// URLs; returns null when the dialog is cancelled.</summary>
		public static string SaveFileDialog(ExtensionFilter filter, string title = "", string initPath = "", string defaultName = "")
		{
			ExtensionFilter[] extensions = new ExtensionFilter[1] { filter };
			string path = StandaloneFileBrowser.SaveFilePanel(title, initPath, defaultName, extensions);
			if (path != "")
			{
				if (path.StartsWith("file://"))
				{
					return UnityWebRequest.UnEscapeURL(path.Replace("file://", ""));
				}
				return path;
			}
			return null;
		}
	}
	
}