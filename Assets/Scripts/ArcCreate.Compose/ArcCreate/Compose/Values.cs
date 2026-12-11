using System;
using System.IO;
using ArcCreate.Data;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose
{
	/// <summary>Compose-wide shared constants and reactive state (editing timing group, note creation mode, lane bounds) consumed across editor panels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public static class Values
	{
		public const float EditorBeatlineThickness = 30f;
	
		public const float TapOverlapWarningThreshold = 2f;
	
		public const string ProjectExtension = ".arcproj";
	
		public const string ProjectExtensionWithoutDot = "arcproj";
	
		public static readonly string[] ImageExtensions = new string[2] { ".jpg", ".png" };
	
		public static readonly string[] AudioExtensions = new string[3] { ".ogg", ".wav", ".mp3" };
	
		public const string DefaultChartFileName = "2";
	
		public const string DefaultBpm = "100";
	
		public const string BaseFileName = "base";
	
		public const string BackgroundFileName = "bg";
	
		public const string BackgroundFilePrefix = "bg_";
	
		public const string DefaultTitle = "Untitled";
	
		public const string DefaultComposer = "N/A";
	
		public const string NavigationI18nPrefix = "Compose.Navigation.Actions";
	
		public const string KeybindSettingsFileName = "keybind";
	
		public const string TickPoolName = "TickPool";
	
		public const string TimestampPoolName = "TimestampPool";
	
		public const string BeatlinePoolName = "EditorBeatlinePool";
	
		public const string ColliderPoolName = "NoteColliderPool";
	
		public const string KeystrokeDisplayPool = "KeystrokeDisplayPool";
	
		public const string KeybindDisplayPool = "KeybindDisplayPool";
	
		public static State<int> EditingTimingGroup { get; }
	
		public static State<float> BeatlineDensity { get; }
	
		public static State<bool> FullScreen { get; }
	
		public static State<CreateNoteMode> CreateNoteMode { get; }
	
		public static State<ArcLineType> CreateArcTypeMode { get; }
	
		public static State<int> CreateArcColorMode { get; }
	
		public static Action OnEditAction { get; set; }
	
		public static float LaneFromX { get; set; }
	
		public static float LaneToX { get; set; }
	
		public static bool ProjectModified { get; set; }
	
		public static bool LockTimestampEditing { get; set; }
	
		public static string ScenecontrolFolder
		{
			get
			{
				ProjectSettings currentProject = Services.Project.CurrentProject;
				string directoryName = Path.GetDirectoryName(currentProject.Path);
				return Path.Combine(directoryName, "Scenecontrol");
			}
		}
	
		static Values()
		{
			State<int> state = new State<int>();
			EditingTimingGroup = state;
			State<float> beatlineDensityState = new State<float>(4f);
			BeatlineDensity = beatlineDensityState;
			State<bool> fullScreenState = new State<bool>();
			FullScreen = fullScreenState;
			State<CreateNoteMode> createNoteModeState = new State<CreateNoteMode>(ArcCreate.Compose.CreateNoteMode.Idle);
			CreateNoteMode = createNoteModeState;
			State<ArcLineType> createArcTypeModeState = new State<ArcLineType>(ArcLineType.S);
			CreateArcTypeMode = createArcTypeModeState;
			State<int> createArcColorModeState = new State<int>(0);
			CreateArcColorMode = createArcColorModeState;
			LaneFromX = -8.5f;
			LaneToX = 8.5f;
			ProjectModified = false;
		}
	}
	
}