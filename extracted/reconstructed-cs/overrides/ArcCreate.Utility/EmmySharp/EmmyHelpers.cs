using System;
using System.Linq;
using System.Reflection;

namespace EmmySharp;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public static class EmmyHelpers
{
	public static string ToCamelCase(this string self)
	{
		if (self.Length == 0)
		{
			return self;
		}
		if (!char.IsUpper(self[0]))
		{
			return self;
		}
		return char.ToLower(self[0]).ToString() + self.Substring(1);
	}

	public static T GetAttrOr<T>(this ICustomAttributeProvider attrs) where T : Attribute
	{
		if (attrs == null)
		{
			return null;
		}
		object[] customAttributes = attrs.GetCustomAttributes(typeof(T), inherit: false);
		if (customAttributes.Any())
		{
			return (T)customAttributes[0];
		}
		return null;
	}

	public static string EmmyDoc(this ICustomAttributeProvider p)
	{
		return p.GetAttrOr<EmmyDocAttribute>()?.Documentation;
	}

	public static string[] EmmyChoice(this ICustomAttributeProvider p)
	{
		return p.GetAttrOr<EmmyChoiceAttribute>()?.Values;
	}

	public static string EmmyAlias(this ICustomAttributeProvider p)
	{
		return p.GetAttrOr<EmmyAliasAttribute>()?.Alias;
	}

	public static string EmmyDeprecated(this ICustomAttributeProvider p)
	{
		return p.GetAttrOr<EmmyDeprecatedAttribute>()?.DeprecationNotice;
	}
}
