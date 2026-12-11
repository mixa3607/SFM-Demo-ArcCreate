using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using ArcCreate.Compose.Popups;
using ArcCreate.Utility;
using ArcCreate.Utility.InfiniteScroll;
using ArcCreate.Utility.Lua;
using Cysharp.Threading.Tasks;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Sets up the MoonSharp Lua environment exposed to macro definition scripts, loading them from the bundled and user Macros folders into a macro tree consumed by the MacroPicker.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class MacroLuaEnvironment : IScriptSetup
	{
		private readonly Dictionary<string, MacroDefinition> macros;
	
		private readonly List<MacroDefinition> macrosTree;
	
		private readonly MacroPicker picker;
	
		private readonly Pool<Cell> macroCellPool;
	
		private readonly float macroCellSize;
	
		private readonly Persistent persistent;
	
		private IRequest currentRequest;
	
		private CancellationTokenSource cts;
	
		/// <summary>Suppresses picker refreshes while macros are reloaded in bulk, and is cleared once loading finishes.</summary>
		private bool blockReload;
	
		public string MacroDefFolder
		{
			get
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Application.dataPath);
				return directoryInfo.Parent.FullName + "/Macros";
			}
		}
	
		public string PreBundledMacroDefFolder
		{
			get
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Application.streamingAssetsPath);
				return directoryInfo?.ToString() + "/Macros";
			}
		}
	
		public MacroLuaEnvironment(MacroPicker picker, Pool<Cell> macroCellPool, float macroCellSize)
		{
			macros = new Dictionary<string, MacroDefinition>();
			macrosTree = new List<MacroDefinition>();
			persistent = new Persistent();
			cts = new CancellationTokenSource();
			this.macroCellSize = macroCellSize;
			this.picker = picker;
			this.macroCellPool = macroCellPool;
		}
	
		public void WaitForRequest(IRequest request)
		{
			currentRequest = request;
		}
	
		public void CancelMacro()
		{
			cts.Cancel();
			cts.Dispose();
			cts = new CancellationTokenSource();
		}
	
		public void ExecuteScript(string path, bool includePreBundledPath)
		{
			if (!File.Exists(path))
			{
				return;
			}
	
			try
			{
				Script script = new Script();
				UserData.RegisterAssembly();
				string scriptText = File.ReadAllText(path);
				if (!includePreBundledPath)
				{
					ScriptLoader scriptLoader = new ScriptLoader(new string[1] { Path.GetDirectoryName(path) });
					LuaRunner.RunScript(scriptText, this, scriptLoader);
				}
				else
				{
					ScriptLoader scriptLoader = new ScriptLoader(new string[2] { Path.GetDirectoryName(path), PreBundledMacroDefFolder });
					LuaRunner.RunScript(scriptText, this, scriptLoader);
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Error executing lua script " + Path.GetFileName(path) + ": \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
	
		public void GenerateEmmyLua()
		{
			Assembly assembly = Assembly.GetAssembly(typeof(MacroService));
			EmmySharpBuilder emmySharpBuilder = LuaRunner.GetCommonEmmySharp().AppendGroup(assembly, "Macros");
			emmySharpBuilder = emmySharpBuilder.AppendFunction(typeof(MacroLuaEnvironment).GetMethod("RemoveMacro"));
			emmySharpBuilder = emmySharpBuilder.AppendFunction(typeof(MacroLuaEnvironment).GetMethod("Notify"));
			emmySharpBuilder = emmySharpBuilder.AppendFunction(typeof(MacroLuaEnvironment).GetMethod("NotifyWarn"));
			emmySharpBuilder = emmySharpBuilder.AppendFunction(typeof(MacroLuaEnvironment).GetMethod("NotifyError"));
			emmySharpBuilder.Build(MacroDefFolder);
		}
	
		public void SetupScript(Script script)
		{
			script.Globals["addMacro"] = (Action<string, string, string, DynValue>)((string parent, string id, string displayName, DynValue macroDef) => AddNode(parent, id, displayName, null, macroDef, script));
			script.Globals["addMacroWithIcon"] = (Action<string, string, string, string, DynValue>)((string parent, string id, string displayName, string icon, DynValue macroDef) => AddNode(parent, id, displayName, icon, macroDef, script));
			script.Globals["addFolder"] = (Action<string, string, string>)((string parent, string id, string displayName) => AddNode(parent, id, displayName, null, null, script));
			script.Globals["addFolderWithIcon"] = (Action<string, string, string, string>)((string parent, string id, string icon, string displayName) => AddNode(parent, id, displayName, icon, null, script));
			script.Globals["removeMacro"] = (Action<string>)RemoveMacro;
			script.Globals["Context"] = new MacroContext();
			script.Globals["Event"] = new Event();
			script.Globals["Macro"] = new Macro(this, script);
			script.Globals["Folder"] = new Folder(this, script);
			script.Globals["DialogField"] = new DialogField();
			script.Globals["DialogInput"] = new DialogInput();
			script.Globals["TrackInput"] = new TrackInput();
			script.Globals["Command"] = new Command();
			script.Globals["EventSelectionInput"] = new EventSelectionInput();
			script.Globals["EventSelectionConstraint"] = new EventSelectionConstraint();
			script.Globals["FieldConstraint"] = new FieldConstraint();
			script.Globals["Persistent"] = persistent;
			script.Globals["notify"] = (Action<object>)Notify;
			script.Globals["notifyWarn"] = (Action<object>)NotifyWarn;
			script.Globals["notifyError"] = (Action<object>)NotifyError;
		}
	
		public bool TryGetMacro(string macroId, out MacroDefinition macro)
		{
			return macros.TryGetValue(macroId, out macro);
		}
	
		public async UniTask RunMacro(MacroDefinition macro)
		{
			cts.Cancel();
			cts.Dispose();
			cts = new CancellationTokenSource();
			await UniTask.NextFrame();
	
			CancellationToken ct = cts.Token;
			picker.Selected = macro;
	
			try
			{
				DynValue coroutine = macro.Script.CreateCoroutine(macro.Callback);
				coroutine.Coroutine.Resume();
				while (true)
				{
					CoroutineState state = coroutine.Coroutine.State;
					if (state == CoroutineState.Running)
					{
						await UniTask.NextFrame(ct);
						continue;
					}
	
					if (state != CoroutineState.Suspended)
					{
						break;
					}
	
					if (currentRequest == null)
					{
						throw new Exception("Macro yielded but no requests were made. Execution has been halted.");
					}
	
					while (!currentRequest.Complete)
					{
						await UniTask.NextFrame(ct);
					}
	
					coroutine.Coroutine.Resume();
				}
			}
			catch (OperationCanceledException)
			{
				Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Macros.Cancelled"));
			}
			catch (Exception ex)
			{
				throw new Exception("Error executing macro " + macro.Id + ": \n" + ex.Message + "\n" + ex.StackTrace);
			}
	
			picker.Selected = null;
		}
	
		public void ReloadMacros()
		{
			macros.Clear();
			macrosTree.Clear();
			blockReload = true;
			LoadMacrosFrom(MacroDefFolder, includePreBundledPath: true);
			LoadMacrosFrom(PreBundledMacroDefFolder, includePreBundledPath: false);
			if (!blockReload)
			{
				picker.SetData(macrosTree);
			}
		}
	
		[EmmyDoc("Remove a macro or folder. Does nothing if the macro has not been added.")]
		public void RemoveMacro(string id)
		{
			if (!macros.ContainsKey(id))
			{
				return;
			}
	
			foreach (MacroDefinition macro in macrosTree)
			{
				macro.RemoveNode(id);
			}
	
			macros.Remove(id);
			if (!blockReload)
			{
				picker.SetData(macrosTree);
			}
		}
	
		public void Notify(object content)
		{
			Services.Popups.Notify(Severity.Info, content.ToString());
		}
	
		public void NotifyWarn(object content)
		{
			Services.Popups.Notify(Severity.Warning, content.ToString());
		}
	
		public void NotifyError(object content)
		{
			Services.Popups.Notify(Severity.Error, content.ToString());
		}
	
		private void LoadMacrosFrom(string dir, bool includePreBundledPath)
		{
			if (!Directory.Exists(dir))
			{
				return;
			}
	
			string[] files = Directory.GetFiles(dir);
			for (int i = 0; i < files.Length; i++)
			{
				string path = files[i];
				if (path.EndsWith(".lua"))
				{
					try
					{
						ExecuteScript(path, includePreBundledPath);
					}
					catch (Exception ex)
					{
						Dictionary<string, object> errorData = new Dictionary<string, object>();
						errorData.Add("Path", path);
						errorData.Add("Message", ex.Message);
						errorData.Add("StackTrace", ex.StackTrace);
						Debug.LogError(I18n.S("Compose.Exception.LuaScript", errorData));
					}
				}
			}
	
			blockReload = false;
		}
	
		private void UpdateMacroTree()
		{
			if (!blockReload)
			{
				picker.SetData(macrosTree);
			}
		}
	
		public void AddNode(string parent, string id, string displayName, string icon, DynValue macroDef, Script script)
		{
			MacroDefinition macroDefinition = new MacroDefinition(id)
			{
				Pool = macroCellPool,
				Size = macroCellSize,
				Children = new List<CellData>(),
				Icon = icon,
				Name = displayName,
				Script = script,
				Callback = macroDef
			};
	
			if (parent == null)
			{
				macrosTree.Add(macroDefinition);
			}
			else
			{
				if (!macros.ContainsKey(parent))
				{
					throw new Exception("Trying to add macro to a non-existent parent node " + parent);
				}
	
				macros[parent].Children.Add(macroDefinition);
			}
	
			if (!macros.ContainsKey(id))
			{
				macros.Add(id, macroDefinition);
			}
			else
			{
				macros[id] = macroDefinition;
			}
	
			if (!blockReload)
			{
				picker.SetData(macrosTree);
			}
		}
	
		internal void SavePersistent()
		{
			persistent.Dispose();
		}
	}
	
}