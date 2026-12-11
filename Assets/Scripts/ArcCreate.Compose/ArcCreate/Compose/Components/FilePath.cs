using System.IO;

namespace ArcCreate.Compose.Components
{
	/// <summary>Resolves a selected file into either a project-local path (copied when outside the project folder) or a global absolute path, exposing both the full and display-shortened forms.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class FilePath
	{
		public string FullPath { get; private set; }
	
		/// <summary>Path shown to the user: relative to the project directory for local files, otherwise the bare file name or absolute path.</summary>
		public string ShortenedPath { get; private set; }
	
		/// <summary>Project directory the path was made local to, or null for globally selected files.</summary>
		public string LocalToDirectory { get; private set; }
	
		public string OriginalPath { get; private set; }
	
		/// <summary>Whether the source file lies outside the project directory and must be copied in before use.</summary>
		public bool ShouldCopy { get; private set; }
	
		private FilePath()
		{
		}
	
		public static FilePath Local(string directory, string originalPath)
		{
			string fullDirectory = Path.GetFullPath(directory);
			string fullOriginal = Path.GetFullPath(originalPath);
			bool shouldCopy;
			string shortenedPath;
			string fullPath;
			if (!fullOriginal.StartsWith(fullDirectory))
			{
				string fileName = Path.GetFileName(fullOriginal);
				string combinedPath = Path.Combine(fullDirectory, fileName);
				shouldCopy = true;
				shortenedPath = fileName;
				fullPath = combinedPath;
			}
			else
			{
				string relativePath = fullOriginal.Substring(fullDirectory.Length);
				string trimmedPath = relativePath.TrimStart('/', '\\');
				shouldCopy = false;
				shortenedPath = trimmedPath;
				fullPath = fullOriginal;
			}
			return new FilePath
			{
				ShortenedPath = shortenedPath,
				ShouldCopy = shouldCopy,
				FullPath = fullPath,
				LocalToDirectory = directory,
				OriginalPath = originalPath
			};
		}
	
		public static FilePath Global(string path)
		{
			string fullPath = Path.GetFullPath(path);
			return new FilePath
			{
				FullPath = fullPath,
				ShortenedPath = fullPath,
				OriginalPath = fullPath,
				LocalToDirectory = null,
				ShouldCopy = false
			};
		}
	
		/// <summary>Appends an incrementing " (n)" suffix to the file name until neither the full nor shortened path collides with an existing file.</summary>
		public void RenameUntilNoOverwrite()
		{
			if (!File.Exists(FullPath))
			{
				return;
			}
			int identifier = 1;
			while (true)
			{
				string directoryName = Path.GetDirectoryName(FullPath);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(FullPath);
				string extension = Path.GetExtension(FullPath);
				string renamed = string.Format("{0} ({1}){2}", fileNameWithoutExtension, identifier, extension);
				string renamedPath = Path.Combine(directoryName, renamed);
				if (!File.Exists(renamedPath))
				{
					break;
				}
				identifier++;
			}
			string shortenedPath = ShortenedPath;
			FullPath = AddNumberIdentifierToPath(FullPath, identifier);
			ShortenedPath = AddNumberIdentifierToPath(shortenedPath, identifier);
		}
	
		private string AddNumberIdentifierToPath(string path, int identifier)
		{
			string directoryName = Path.GetDirectoryName(path);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			string extension = Path.GetExtension(path);
			string renamed = string.Format("{0} ({1}){2}", fileNameWithoutExtension, identifier, extension);
			return Path.Combine(directoryName, renamed);
		}
	}
	
}