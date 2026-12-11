using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using ArcCreate.ChartFormat;
using ArcCreate.Compose.Popups;
using ArcCreate.Data;
using ArcCreate.Storage;
using ArcCreate.Utility;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ArcCreate.Compose.Project
{
	/// <summary>Packages a project into an .arcpkg zip containing index.yml, the serialized project settings, and all referenced chart and scenecontrol files.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class Exporter
	{
		private readonly ProjectSettings project;
	
		private readonly string publisher;
	
		private readonly string package;
	
		private readonly int version;
	
		public Exporter(ProjectSettings project, string publisher, string package, int version)
		{
			this.version = version;
			this.project = project;
			this.publisher = publisher;
			this.package = package;
		}
	
		/// <summary>Writes the export package to outputPath, deleting any partial archive and logging the error if packaging fails.</summary>
		public void Export(string outputPath)
		{
			try
			{
				string subdir = package;
				List<ImportInformation> importInformations = new List<ImportInformation>();
				importInformations.Add(new ImportInformation
				{
					Directory = package,
					Identifier = publisher + "." + package,
					SettingsFile = Path.GetFileName(project.Path),
					Version = version,
					Type = "level"
				});
	
				ISerializer serializer = new SerializerBuilder().WithNamingConvention(new CamelCaseNamingConvention()).Build();
				string indexContent = serializer.Serialize(importInformations);
	
				EditorProjectSettings editorSettings = project.EditorSettings;
				project.EditorSettings = null;
				string projectContent = serializer.Serialize(project);
				project.EditorSettings = editorSettings;
	
				using (FileStream fileStream = new FileStream(outputPath, FileMode.Create))
				using (ZipArchive zip = new ZipArchive(fileStream, ZipArchiveMode.Create, leaveOpen: true))
				{
					using (Stream indexStream = zip.CreateEntry("index.yml").Open())
					using (StreamWriter indexWriter = new StreamWriter(indexStream))
					{
						indexWriter.Write(indexContent);
						indexWriter.Flush();
					}
	
					string projectDir = Path.GetDirectoryName(project.Path);
					HashSet<string> referencedFiles = new HashSet<string>();
					foreach (ChartSettings chart in project.Charts)
					{
						foreach (string file in chart.GetReferencedFiles())
						{
							referencedFiles.Add(file);
						}
	
						string chartFullPath = Path.Combine(projectDir, chart.ChartPath);
						ChartReader reader = ChartReaderFactory.GetReader(new PhysicalFileAccess(), chartFullPath);
						reader.Parse();
						foreach (string file in reader.GetReferencedFiles())
						{
							referencedFiles.Add(file);
						}
	
						string scenecontrolPath = Path.ChangeExtension(chart.ChartPath, ".sc.json");
						string scenecontrolFullPath = Path.Combine(projectDir, scenecontrolPath);
						if (File.Exists(scenecontrolFullPath))
						{
							WriteFileToZip(zip, subdir, scenecontrolFullPath, scenecontrolPath);
						}
					}
	
					AddAllFilesInDirectory(projectDir, "Scenecontrol", referencedFiles);
	
					foreach (string referencedFile in referencedFiles)
					{
						if (referencedFile != null)
						{
							string fullPath = Path.Combine(projectDir, referencedFile);
							if (File.Exists(fullPath))
							{
								WriteFileToZip(zip, subdir, Path.Combine(projectDir, referencedFile), referencedFile);
							}
						}
					}
	
					string settingsEntryName = Path.Combine(subdir, Path.GetFileName(project.Path)).Replace("\\", "/");
					using (Stream settingsStream = zip.CreateEntry(settingsEntryName).Open())
					using (StreamWriter settingsWriter = new StreamWriter(settingsStream))
					{
						settingsWriter.Write(projectContent);
						settingsWriter.Flush();
					}
				}
	
				Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Export.Package.Complete", new object[1] { outputPath }));
				Shell.OpenExplorer(Path.GetDirectoryName(outputPath));
			}
			catch (Exception e)
			{
				if (File.Exists(outputPath))
				{
					File.Delete(outputPath);
				}
	
				Debug.LogError(e);
			}
		}
	
		/// <summary>Recursively adds every file under includeDir to referencedFiles as a path relative to the project root.</summary>
		private void AddAllFilesInDirectory(string projectDir, string includeDir, HashSet<string> referencedFiles)
		{
			DirectoryInfo projectDirInfo = new DirectoryInfo(projectDir);
			string rootPath = projectDirInfo.FullName;
			Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
			DirectoryInfo includeDirInfo = new DirectoryInfo(Path.Combine(rootPath, includeDir));
			if (!includeDirInfo.Exists)
			{
				return;
			}
	
			stack.Push(includeDirInfo);
			while (stack.Count > 0)
			{
				DirectoryInfo directory = stack.Pop();
				foreach (DirectoryInfo childDirectory in directory.EnumerateDirectories())
				{
					stack.Push(childDirectory);
				}
	
				foreach (FileInfo file in directory.EnumerateFiles())
				{
					string fullName = file.FullName;
					referencedFiles.Add(fullName.Substring(rootPath.Length + 1, file.FullName.Length - rootPath.Length - 1));
				}
			}
		}
	
		private void WriteFileToZip(ZipArchive zip, string subdir, string sourcePath, string targetPath)
		{
			string entryName = Path.Combine(subdir, targetPath).Replace("\\", "/");
			using (Stream destination = zip.CreateEntry(entryName).Open())
			using (FileStream source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
			{
				source.CopyTo(destination);
			}
		}
	}
	
}