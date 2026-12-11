using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Interop;
using MoonSharp.Interpreter.Interop.BasicDescriptors;

namespace ArcCreate.Utility.Lua;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public static class LuaArithmetic
{
	public static void SetupForBaseType<T>() where T : class
	{
		StandardUserDataDescriptor standardUserDataDescriptor = (StandardUserDataDescriptor)UserData.RegisterType<T>(InteropAccessMode.Default, (string)null);
		Dictionary<string, IMemberDescriptor> dictionary = new Dictionary<string, IMemberDescriptor>();
		foreach (KeyValuePair<string, IMemberDescriptor> member in standardUserDataDescriptor.Members)
		{
			if (member.Value is OverloadedMethodMemberDescriptor && member.Key.StartsWith("op_"))
			{
				dictionary.Add(member.Key, member.Value);
			}
		}
		foreach (Type type in Assembly.GetAssembly(typeof(T)).GetTypes().Where(t => t.IsSubclassOf(typeof(T))))
		{
			DispatchingUserDataDescriptor dispatchingUserDataDescriptor = (DispatchingUserDataDescriptor)UserData.RegisterType(type);
			foreach (KeyValuePair<string, IMemberDescriptor> item in dictionary)
			{
				dispatchingUserDataDescriptor.AddMember(item.Key, item.Value);
			}
		}
	}
}
