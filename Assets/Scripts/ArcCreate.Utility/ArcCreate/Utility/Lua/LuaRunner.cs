using System;
using System.Reflection;
using EmmySharp;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Loaders;
using UnityEngine;

namespace ArcCreate.Utility.Lua
{
	/// <summary>Runs Lua scripts and registers the shared ArcCreate global helpers (xy, xyz, hsva, rgba, Convert, log, toNumber, toBool) exposed to every script.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class LuaRunner
	{
		private static bool hasRegisteredAssembly;
	
		public static void RunScript(string script, IScriptSetup setup, FileSystemScriptLoader scriptLoader = null)
		{
			Script scriptObject = new Script();
			Script.GlobalOptions.RethrowExceptionNested = true;
			scriptObject.Options.UseLuaErrorLocations = true;
			if (!hasRegisteredAssembly)
			{
				UserData.RegisterAssembly();
				hasRegisteredAssembly = true;
			}
			if (scriptLoader != null)
			{
				scriptObject.Options.ScriptLoader = scriptLoader;
			}
			RegisterCommon(scriptObject);
			setup.SetupScript(scriptObject);
			scriptObject.DoString(script);
		}
	
		public static void RegisterCommon(Script scriptObject)
		{
			scriptObject.Globals["xy"] = (Func<float, float, XY>)XY;
			scriptObject.Globals["xyz"] = (Func<float, float, float, XYZ>)XYZ;
			scriptObject.Globals["hsva"] = (Func<float, float, float, float, HSVA>)HSVA;
			scriptObject.Globals["rgba"] = (Func<float, float, float, float, RGBA>)RGBA;
			scriptObject.Globals["Convert"] = new Convert();
			scriptObject.Globals["log"] = (Action<object>)Log;
			scriptObject.Globals["toNumber"] = (Func<DynValue, double>)ToNumber;
			scriptObject.Globals["toBool"] = (Func<DynValue, bool>)ToBool;
		}
	
		[EmmyAlias("xy")]
		public static XY XY(float x, float y)
		{
			return new XY(x, y);
		}
	
		[EmmyAlias("xyz")]
		public static XYZ XYZ(float x, float y, float z)
		{
			return new XYZ(x, y, z);
		}
	
		[EmmyAlias("hsva")]
		public static HSVA HSVA(float h, float s, float v, float a)
		{
			return new HSVA(h, s, v, a);
		}
	
		[EmmyAlias("rgba")]
		public static RGBA RGBA(float r, float g, float b, float a)
		{
			return new RGBA(r, g, b, a);
		}
	
		public static void Log(object content)
		{
			Debug.Log(content.ToString());
		}
	
		public static double ToNumber(DynValue value)
		{
			if (value.Type != DataType.Number)
			{
				if (!double.TryParse(value.String, out var result))
				{
					return 0.0;
				}
				return result;
			}
			return value.Number;
		}
	
		/// <summary>Coerces a Lua value to bool, falling back to lowercased string parsing and returning false on failure.</summary>
		public static bool ToBool(DynValue value)
		{
			if (value.Type != DataType.Boolean)
			{
				string lowercaseString = value.String.ToLower();
				if (!bool.TryParse(lowercaseString, out var result))
				{
					return false;
				}
				return result;
			}
			return value.Boolean;
		}
	
		public static EmmySharpBuilder GetCommonEmmySharp()
		{
			EmmySharpBuilder builder = new EmmySharpBuilder();
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			builder.AppendAssembly(callingAssembly);
			builder.AppendFunction(typeof(LuaRunner).GetMethod("XY"));
			builder.AppendFunction(typeof(LuaRunner).GetMethod("XYZ"));
			builder.AppendFunction(typeof(LuaRunner).GetMethod("HSVA"));
			builder.AppendFunction(typeof(LuaRunner).GetMethod("RGBA"));
			builder.AppendFunction(typeof(LuaRunner).GetMethod("Log"));
			builder.AppendFunction(typeof(LuaRunner).GetMethod("ToNumber"));
			return builder.AppendFunction(typeof(LuaRunner).GetMethod("ToBool"));
		}
	}
	
}