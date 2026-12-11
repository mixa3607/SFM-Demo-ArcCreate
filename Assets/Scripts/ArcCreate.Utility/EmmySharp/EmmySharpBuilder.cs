using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using MoonSharp.Interpreter;
using UnityEngine;

namespace EmmySharp
{
	/// <summary>Fluent builder that emits EmmyLua stub definitions (classes, fields, functions) and writes them to a .vscode workspace library file.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class EmmySharpBuilder
	{
		private readonly StringBuilder builder;
	
		public static EmmySharpBuilder ForThisAssembly()
		{
			EmmySharpBuilder emmySharpBuilder = new EmmySharpBuilder();
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			emmySharpBuilder.AppendAssembly(callingAssembly);
			return emmySharpBuilder;
		}
	
		public override string ToString()
		{
			return builder.ToString();
		}
	
		public EmmySharpBuilder AppendDoc(string doc)
		{
			if (doc != null)
			{
				string[] docLines = doc.Split(Environment.NewLine.ToCharArray());
				for (int i = 0; i < docLines.Length; i++)
				{
					builder.AppendLine("---" + docLines[i]);
				}
			}
			return this;
		}
	
		public EmmySharpBuilder AppendStaticValue(EmmySharpValue value, Type baseTy = null, string alias = null)
		{
			AppendDoc(value.Doc);
			builder.Append("---@type ");
			AppendTypeName(value.Type, value.Options);
			builder.AppendLine();
			if (baseTy != null)
			{
				string prefix = alias ?? baseTy.Name;
				Debug.Log(string.Concat(new string[5] { alias, " ", baseTy.Name, " ", prefix }));
				builder.Append(prefix + ".");
			}
			builder.AppendLine(value.Name.ToCamelCase() + " = nil");
			builder.AppendLine();
			return this;
		}
	
		public EmmySharpBuilder AppendField(EmmySharpValue field)
		{
			AppendDoc(field.Doc);
			builder.Append("---@field public " + field.Name.ToCamelCase() + " ");
			AppendTypeName(field.Type, field.Options);
			builder.AppendLine();
			return this;
		}
	
		public EmmySharpBuilder AppendClassDefinition(Type type, IEnumerable<EmmySharpValue> values)
		{
			AppendDoc(type.GetAttrOr<EmmyDocAttribute>()?.Documentation);
			EmmyAliasAttribute aliasAttribute = type.GetAttrOr<EmmyAliasAttribute>();
			string alias = aliasAttribute?.Alias;
			builder.AppendLine((alias ?? type.Name) + " = {}");
			builder.AppendLine();
			EmmySharpValue[] staticValues = values.Where((EmmySharpValue staticValue) => staticValue.IsStatic).ToArray();
			for (int i = 0; i < staticValues.Length; i++)
			{
				AppendStaticValue(staticValues[i], type, alias);
			}
			bool isSingleton = type.IsDefined(typeof(EmmySingletonAttribute));
			if (type.IsAbstract && type.IsSealed)
			{
				if (staticValues.Length != 0)
				{
					builder.AppendLine();
				}
				return this;
			}
			AppendDoc(type.GetAttrOr<EmmyDocAttribute>()?.Documentation);
			builder.Append("---@class " + (alias ?? type.Name));
			Type baseType = type.BaseType;
			if ((object)baseType != typeof(object) && Attribute.IsDefined(baseType, typeof(MoonSharpUserDataAttribute)))
			{
				EmmyAliasAttribute baseAlias = baseType.GetAttrOr<EmmyAliasAttribute>();
				builder.Append(" : " + (baseAlias?.Alias ?? baseType.Name));
			}
			builder.AppendLine();
			foreach (EmmySharpValue value in values.Where((EmmySharpValue instanceValue) => !instanceValue.IsStatic))
			{
				AppendDoc(value.Doc);
				builder.Append("---@field public " + value.Name.ToCamelCase() + " ");
				AppendTypeName(value.Type, value.Options);
				builder.AppendLine();
			}
			if (!isSingleton)
			{
				builder.AppendLine((alias ?? type.Name) + "__inst = {}");
				builder.AppendLine();
			}
			return this;
		}
	
		public EmmySharpBuilder AppendFunction(MethodInfo method, Type memberType = null)
		{
			AppendDoc(method.GetAttrOr<EmmyDocAttribute>()?.Documentation);
			ParameterInfo[] parameters = method.GetParameters();
			string deprecationNotice = method.GetAttrOr<EmmyDeprecatedAttribute>()?.DeprecationNotice;
			EmmyDeprecatedAttribute deprecatedAttribute = method.GetAttrOr<EmmyDeprecatedAttribute>();
			if (deprecatedAttribute != null && deprecatedAttribute.DeprecationNotice != null)
			{
				builder.Append("---@deprecated " + deprecationNotice);
				builder.AppendLine();
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (parameterInfo.ParameterType != typeof(Script))
				{
					builder.Append("---@param " + parameterInfo.Name + " ");
					AppendTypeName(parameterInfo.ParameterType, parameterInfo.EmmyChoice());
					builder.AppendLine();
				}
			}
			if (method.ReturnType != typeof(void))
			{
				builder.Append("---@return ");
				AppendTypeName(method.ReturnType, method.ReturnTypeCustomAttributes.GetAttrOr<EmmyChoiceAttribute>()?.Values);
				builder.AppendLine();
			}
			builder.Append("function ");
			if (memberType != null)
			{
				EmmyAliasAttribute memberAlias = memberType.GetAttrOr<EmmyAliasAttribute>();
				builder.Append(memberAlias?.Alias ?? memberType.Name);
				if (!(memberType.IsDefined(typeof(EmmySingletonAttribute)) | method.IsStatic))
				{
					builder.Append("__inst");
				}
				builder.Append('.');
			}
			EmmyAliasAttribute methodAlias = method.GetAttrOr<EmmyAliasAttribute>();
			builder.Append(methodAlias?.Alias ?? method.Name.ToCamelCase());
			builder.Append('(');
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (parameterInfo.ParameterType != typeof(Script))
				{
					builder.Append(RenameAvoidKeyword(parameterInfo.Name));
					if (i != parameters.Length - 1)
					{
						builder.Append(", ");
					}
				}
			}
			builder.AppendLine(") end");
			builder.AppendLine();
			return this;
		}
	
		/// <summary>Maps a CLR type to its EmmyLua annotation, collapsing numeric types to integer/number and arrays, lists and delegates to Lua table/fun forms.</summary>
		public EmmySharpBuilder AppendTypeName(Type ty, string[] options = null)
		{
			if (ty == typeof(short) || ty == typeof(int) || ty == typeof(long) || ty == typeof(ushort) || ty == typeof(uint) || ty == typeof(ulong))
			{
				builder.Append("integer");
			}
			else if (ty == typeof(float) || ty == typeof(double) || ty == typeof(decimal))
			{
				builder.Append("number");
			}
			else if (ty == typeof(bool))
			{
				builder.Append("boolean");
			}
			else if (ty == typeof(string))
			{
				if (options == null)
				{
					builder.Append("string");
				}
				else
				{
					builder.Append('(');
					builder.Append(string.Join(" | ", options.Select((string option) => "'" + option + "'")));
					builder.Append(')');
				}
			}
			else if (ty == typeof(object))
			{
				builder.Append("any");
			}
			else if (ty.IsArray)
			{
				AppendTypeName(ty.GetElementType(), options);
				builder.Append("[]");
			}
			else if (ty.IsGenericType && ty.GetGenericTypeDefinition() == typeof(List<>))
			{
				AppendTypeName(ty.GetGenericArguments()[0], options);
				builder.Append("[]");
			}
			else if (ty.IsGenericType && ty.GetGenericTypeDefinition() == typeof(Dictionary<, >))
			{
				builder.Append("table<");
				Type[] genericArguments = ty.GetGenericArguments();
				AppendTypeName(genericArguments[0], options);
				builder.Append(", ");
				AppendTypeName(genericArguments[1], options);
				builder.Append('>');
			}
			else if (Attribute.IsDefined(ty, typeof(MoonSharpUserDataAttribute)))
			{
				builder.Append(ty.Name);
			}
			else if (typeof(Delegate).IsAssignableFrom(ty))
			{
				MethodInfo method = ty.GetMethod("Invoke");
				ParameterInfo[] parameters = method.GetParameters();
				builder.Append("fun(");
				for (int i = 0; i < parameters.Length; i++)
				{
					ParameterInfo parameterInfo = parameters[i];
					if (parameterInfo.ParameterType == ty)
					{
						Console.Error.WriteLine("[ERROR]: Cannot generate emmylua for type " + ty.FullName + " since it is a recursive delegate type, falling back to 'fun(...):any'");
						builder.Append(") : any");
						return this;
					}
					builder.Append(parameterInfo.Name + ":");
					AppendTypeName(parameterInfo.ParameterType, parameterInfo.EmmyChoice());
					if (i != parameters.Length - 1)
					{
						builder.Append(", ");
					}
				}
				builder.Append(')');
				if (method.ReturnType != typeof(void))
				{
					builder.Append(" : ");
					AppendTypeName(method.ReturnType, options);
				}
			}
			else
			{
				Console.Error.WriteLine("[ERROR]: Cannot generate emmylua for type " + ty.FullName + ", falling back to type 'any'");
				builder.Append("any");
			}
			return this;
		}
	
		public EmmySharpBuilder AppendType(Type type)
		{
			List<EmmySharpValue> values = new List<EmmySharpValue>();
			foreach (FieldInfo field in type.GetFields().Where((FieldInfo t) => t.IsPublic).Where((FieldInfo t) => t.DeclaringType.Equals(type))
				.Where((FieldInfo t) => !Attribute.IsDefined(t, typeof(MoonSharpHiddenAttribute))))
			{
				string doc = field.GetAttrOr<EmmyDocAttribute>()?.Documentation;
				string name = field.Name;
				Type fieldType = field.FieldType;
				string[] choices = field.GetAttrOr<EmmyChoiceAttribute>()?.Values;
				bool isStatic = field.IsStatic;
				values.Add(new EmmySharpValue(doc, name, fieldType, choices, isStatic));
			}
			foreach (PropertyInfo property in type.GetProperties().Where((PropertyInfo propInfo) => propInfo.GetAccessors().Any((MethodInfo accessor) => accessor.IsPublic))
				.Where((PropertyInfo t) => t.DeclaringType.Equals(type))
				.Where((PropertyInfo t) => !Attribute.IsDefined(t, typeof(MoonSharpHiddenAttribute))))
			{
				string doc = property.GetAttrOr<EmmyDocAttribute>()?.Documentation;
				string name = property.Name;
				Type propertyType = property.PropertyType;
				string[] choices = property.GetAttrOr<EmmyChoiceAttribute>()?.Values;
				bool isStatic = property.GetGetMethod().IsStatic;
				values.Add(new EmmySharpValue(doc, name, propertyType, choices, isStatic));
			}
			AppendClassDefinition(type, values);
			foreach (MethodInfo method in type.GetMethods().Where((MethodInfo t) => t.IsPublic).Where((MethodInfo t) => !t.IsSpecialName)
				.Where((MethodInfo t) => t.DeclaringType.Equals(type))
				.Where((MethodInfo t) => !Attribute.IsDefined(t, typeof(MoonSharpHiddenAttribute))))
			{
				AppendFunction(method, type);
			}
			return this;
		}
	
		public EmmySharpBuilder AppendType<T>()
		{
			return AppendType(typeof(T));
		}
	
		public EmmySharpBuilder AppendGroup(Assembly assembly, string group)
		{
			foreach (Type type in assembly.GetTypes().Where((Type groupType) => Attribute.IsDefined(groupType, typeof(EmmyGroupAttribute)))
				.Where((Type t) => ((EmmyGroupAttribute)Attribute.GetCustomAttribute(t, typeof(EmmyGroupAttribute))).GroupName == group))
			{
				AppendType(type);
			}
			return this;
		}
	
		public EmmySharpBuilder AppendGroup(string group)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			return AppendGroup(callingAssembly, group);
		}
	
		public EmmySharpBuilder AppendAssembly(Assembly assembly)
		{
			foreach (Type type in assembly.GetTypes().Where((Type userDataType) => Attribute.IsDefined(userDataType, typeof(MoonSharpUserDataAttribute))))
			{
				AppendType(type);
			}
			return this;
		}
	
		/// <summary>Writes the accumulated EmmyLua stub to &lt;filepath&gt;/.vscode/workspace/lib.lua, creating the intermediate directories if missing.</summary>
		public void Build(string filepath)
		{
			string contents = ToString();
			string vscodeDir = Path.Combine(filepath, ".vscode");
			if (!Directory.Exists(vscodeDir))
			{
				Directory.CreateDirectory(vscodeDir);
			}
			string workspaceDir = Path.Combine(vscodeDir, "workspace");
			if (!Directory.Exists(workspaceDir))
			{
				Directory.CreateDirectory(workspaceDir);
			}
			string path = Path.Combine(workspaceDir, "lib.lua");
			File.WriteAllText(path, contents);
		}
	
		/// <summary>Prefixes Lua reserved words with an underscore so generated parameter names remain valid identifiers.</summary>
		private string RenameAvoidKeyword(string name)
		{
			switch (name)
			{
			case "and":
			case "break":
			case "do":
			case "else":
			case "elseif":
			case "end":
			case "false":
			case "for":
			case "function":
			case "goto":
			case "if":
			case "in":
			case "local":
			case "nil":
			case "not":
			case "or":
			case "repeat":
			case "return":
			case "then":
			case "true":
			case "until":
			case "while":
				return "_" + name;
			default:
				return name;
			}
		}
	
		public EmmySharpBuilder()
		{
			builder = new StringBuilder();
		}
	}
	
}