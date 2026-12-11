using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Interop;
using MoonSharp.Interpreter.Interop.BasicDescriptors;

namespace ArcCreate.Utility.Lua
{
	/// <summary>Exposes MoonSharp user-data registration for a base type and propagates its operator overloads to all subclasses.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class LuaArithmetic
	{
		/// <summary>Registers T for Lua interop, then copies T's operator overload members onto every registered subclass descriptor so arithmetic works on derived types.</summary>
		public static void SetupForBaseType<T>() where T : class
		{
			StandardUserDataDescriptor standardUserDataDescriptor = (StandardUserDataDescriptor)UserData.RegisterType<T>(InteropAccessMode.Default, (string)null);
			Dictionary<string, IMemberDescriptor> operatorMembers = new Dictionary<string, IMemberDescriptor>();
			foreach (KeyValuePair<string, IMemberDescriptor> member in standardUserDataDescriptor.Members)
			{
				if (member.Value is OverloadedMethodMemberDescriptor && member.Key.StartsWith("op_"))
				{
					operatorMembers.Add(member.Key, member.Value);
				}
			}
			foreach (Type type in Assembly.GetAssembly(typeof(T)).GetTypes().Where(subtype => subtype.IsSubclassOf(typeof(T))))
			{
				DispatchingUserDataDescriptor dispatchingUserDataDescriptor = (DispatchingUserDataDescriptor)UserData.RegisterType(type);
				foreach (KeyValuePair<string, IMemberDescriptor> operatorMember in operatorMembers)
				{
					if (!dispatchingUserDataDescriptor.HasMember(operatorMember.Key))
					{
						dispatchingUserDataDescriptor.AddMember(operatorMember.Key, operatorMember.Value);
					}
				}
			}
		}
	}
	
}