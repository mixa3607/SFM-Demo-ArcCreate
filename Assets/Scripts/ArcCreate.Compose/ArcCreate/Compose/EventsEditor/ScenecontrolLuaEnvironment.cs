using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ArcCreate.Compose.Popups;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;
using ArcCreate.Utility.Lua;
using EmmySharp;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Interop;
using UnityEngine;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Registers built-in and Lua-defined scenecontrol types, runs the project's init/chart scripts, and replays chart scenecontrol events in order.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-23-20-773Z-c11a53af", Notes = 0)]
	public class ScenecontrolLuaEnvironment : IScriptSetup
	{
		private readonly ScenecontrolTable scTable;
	
		/// <summary>Scenecontrol implementations keyed by the Lua-visible type name they are registered under.</summary>
		private readonly Dictionary<string, IScenecontrolType> scenecontrolTypes = new Dictionary<string, IScenecontrolType>();
	
		public ScenecontrolLuaEnvironment(ScenecontrolTable scTable)
		{
			this.scTable = scTable;
			UserData.RegisterAssembly(Assembly.GetAssembly(typeof(ScenecontrolService)));
			LuaArithmetic.SetupForBaseType<ValueChannel>();
		}
	
		public void SetupScript(Script script)
		{
			script.Globals["Channel"] = new ValueChannelBuilder();
			script.Globals["StringChannel"] = new StringChannelBuilder();
			script.Globals["TextChannel"] = new TextChannelBuilder();
			script.Globals["Trigger"] = new TriggerBuilder();
			script.Globals["TriggerChannel"] = new TriggerChannelBuilder();
			script.Globals["Scene"] = Services.Gameplay.Scenecontrol.Scene;
			script.Globals["Context"] = Services.Gameplay.Scenecontrol.Context;
			script.Globals["PostProcessing"] = Services.Gameplay.Scenecontrol.PostProcessing;
			script.Globals["addScenecontrol"] = new Action<string, DynValue, DynValue>(AddScenecontrol);
			script.Globals["notify"] = new Action<object>(Notify);
			script.Globals["notifyWarn"] = new Action<object>(NotifyWarn);
			script.Globals["notifyError"] = new Action<object>(NotifyError);
			Script.GlobalOptions.CustomConverters.SetScriptToClrCustomConversion(
				DataType.Number,
				typeof(ValueChannel),
				dyn => new ConstantChannel((float)dyn.Number));
			Script.GlobalOptions.CustomConverters.SetScriptToClrCustomConversion(
				DataType.String,
				typeof(StringChannel),
				dyn => StringChannelBuilder.Constant(dyn.String));
			Script.GlobalOptions.CustomConverters.SetScriptToClrCustomConversion(
				DataType.String,
				typeof(TextChannel),
				dyn => TextChannelBuilder.Constant(dyn.String));
		}
	
		public void Rebuild()
		{
			Services.Gameplay.Scenecontrol.ScenecontrolFolder = Values.ScenecontrolFolder;
			Clean();
			RunScript();
			ExecuteEvents();
		}
	
		public void GenerateEmmyLua()
		{
			Assembly assembly = Assembly.GetAssembly(typeof(ScenecontrolService));
			EmmySharpBuilder builder = LuaRunner.GetCommonEmmySharp().AppendAssembly(assembly);
			builder = builder.AppendFunction(typeof(ScenecontrolLuaEnvironment).GetMethod("AddScenecontrol"));
			builder = builder.AppendFunction(typeof(ScenecontrolLuaEnvironment).GetMethod("Notify"));
			builder = builder.AppendFunction(typeof(ScenecontrolLuaEnvironment).GetMethod("NotifyWarn"));
			builder = builder.AppendFunction(typeof(ScenecontrolLuaEnvironment).GetMethod("NotifyError"));
			string projectDirectory = Path.GetDirectoryName(Services.Project.CurrentProject.Path);
			builder.Build(projectDirectory);
		}
	
		/// <summary>Lua entry point exposed as addScenecontrol, creating a LuaScenecontrolType and publishing its argument names to the editor table.</summary>
		public void AddScenecontrol(string name, DynValue argNames, DynValue scDef)
		{
			if (scenecontrolTypes.ContainsKey(name))
			{
				throw new Exception("Can not add two scenecontrols with the same name: " + name);
			}
			string[] argumentNames = argNames.Table.Values.Select(argNameValue => argNameValue.String).ToArray();
			scenecontrolTypes.Add(name, new LuaScenecontrolType(scDef, argumentNames.Length));
			scTable.SetArgument(name, argumentNames);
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
	
		/// <summary>Executes each chart scenecontrol event whose registered type matches, aborting and reporting the offending type name on the first error.</summary>
		private void ExecuteEvents()
		{
			string typeName = "";
			try
			{
				foreach (ScenecontrolEvent ev in Services.Gameplay.Chart.GetAll<ScenecontrolEvent>())
				{
					typeName = ev.Typename;
					if (scenecontrolTypes.ContainsKey(typeName))
					{
						scenecontrolTypes[typeName].ExecuteCommand(ev);
					}
				}
			}
			catch (Exception e)
			{
				Clean();
				ShowError(I18n.S("Compose.Exception.Scenecontrol", new Dictionary<string, object>
				{
					{ "Type", typeName },
					{ "Message", e.Message },
					{ "StackTrace", e.StackTrace },
				}));
			}
		}
	
		private void ShowError(string errorMessage)
		{
			Debug.LogError(errorMessage);
		}
	
		/// <summary>Runs init.lua then the chart-named lua file from the scenecontrol folder, logging the failing script path on error.</summary>
		private void RunScript()
		{
			Script script = new Script();
			string scenecontrolFolder = Values.ScenecontrolFolder;
			UserData.RegisterAssembly();
			AddBuiltInTypes();
			ChartSettings currentChart = Services.Project.CurrentChart;
			string initPath = Path.Combine(scenecontrolFolder, "init.lua");
			string chartPath = Path.Combine(scenecontrolFolder, Path.GetFileNameWithoutExtension(currentChart.ChartPath) + ".lua");
			string runningPath = initPath;
			try
			{
				if (File.Exists(initPath))
				{
					string scriptText = File.ReadAllText(initPath);
					ScriptLoader scriptLoader = new ScriptLoader(scenecontrolFolder);
					LuaRunner.RunScript(scriptText, this, scriptLoader);
				}
				runningPath = chartPath;
				if (File.Exists(chartPath))
				{
					string scriptText = File.ReadAllText(chartPath);
					ScriptLoader scriptLoader = new ScriptLoader(scenecontrolFolder);
					LuaRunner.RunScript(scriptText, this, scriptLoader);
				}
			}
			catch (Exception e)
			{
				Clean();
				Debug.LogError(I18n.S("Compose.Exception.LuaScript", new Dictionary<string, object>
				{
					{ "Path", runningPath },
					{ "Message", e.Message },
					{ "StackTrace", e.StackTrace },
				}));
			}
			Services.Gameplay.Scenecontrol.WaitForSceneLoad();
		}
	
		private void Clean()
		{
			scenecontrolTypes.Clear();
			scTable.ClearTypes();
			Services.Gameplay.Scenecontrol.Clean();
		}
	
		private void AddBuiltInTypes()
		{
			AddType(new TrackDisplayType());
			AddType(new HideGroupType());
			AddType(new GroupAlphaType());
			AddType(new EnwidenLanesType());
			AddType(new EnwidenCameraType());
		}
	
		private void AddType(IBuiltInScenecontrolType type)
		{
			scenecontrolTypes.Add(type.Typename, type);
			scTable.SetArgument(type.Typename, type.ArgumentNames);
		}
	}
	
}