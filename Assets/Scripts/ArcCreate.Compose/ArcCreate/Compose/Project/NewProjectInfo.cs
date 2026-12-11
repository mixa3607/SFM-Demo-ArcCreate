using ArcCreate.Compose.Components;

namespace ArcCreate.Compose.Project
{
	/// <summary>Input payload built by NewProjectDialog and consumed by IProjectService.CreateNewProject to seed a new .arcproj project and its first chart.</summary>
	public struct NewProjectInfo
	{
		/// <summary>Chosen destination for the project file; a missing .arcproj extension is appended when created.</summary>
		public FilePath ProjectFile;
	
		/// <summary>Relative path of the initial chart generated for the new project.</summary>
		public string StartingChartPath;
	
		/// <summary>Initial BPM written into the first chart's settings.</summary>
		public float BaseBPM;
	
		/// <summary>Audio file resolved relative to the project folder; external files are flagged ShouldCopy and copied in.</summary>
		public FilePath AudioPath;
	
		/// <summary>Optional jacket image; null when the user leaves the jacket field empty.</summary>
		public FilePath JacketPath;
	
		/// <summary>Optional background image; null when the user leaves the background field empty.</summary>
		public FilePath BackgroundPath;
	}
	
}