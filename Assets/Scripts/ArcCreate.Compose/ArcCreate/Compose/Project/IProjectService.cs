using System;
using System.Collections.Generic;
using ArcCreate.Data;
using UnityEngine;

namespace ArcCreate.Compose.Project
{
	/// <summary>Contract for managing the loaded ArcCreate project and its charts, including creation, opening, saving, and load notifications.</summary>
	public interface IProjectService
	{
		/// <summary>The project currently open in the editor, or null when no project is loaded.</summary>
		ProjectSettings CurrentProject { get; }
	
		ChartSettings CurrentChart { get; }
	
		List<Color> DefaultDifficultyColors { get; }
	
		event Action<ChartSettings> OnChartLoad;
	
		event Action<ProjectSettings> OnProjectLoad;
	
		/// <summary>Copies the requested assets, writes a new .arcproj file, and opens it as the current project.</summary>
		void CreateNewProject(NewProjectInfo info);
	
		/// <summary>Clones the current chart to the given path, adds it to the project, and makes it the open chart.</summary>
		void CreateNewChart(string name);
	
		/// <summary>Switches the active chart, records it as last opened, and reloads gameplay data for it.</summary>
		void OpenChart(ChartSettings chart);
	
		void RemoveChart(ChartSettings chart);
	
		void SaveProject();
	
		/// <summary>Deserializes the project at the given path, loads its last opened chart, and records the path for later sessions.</summary>
		void OpenProject(string projectPath);
	}
	
}