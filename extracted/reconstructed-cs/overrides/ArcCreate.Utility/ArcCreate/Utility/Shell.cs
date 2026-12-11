using System.Diagnostics;
using SFB;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Utility;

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
