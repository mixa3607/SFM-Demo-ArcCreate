using System;
using System.Linq;
using System.Reflection;

namespace EmmySharp
{
	/// <summary>Extension helpers that read the EmmySharp documentation attributes off reflection members via ICustomAttributeProvider, returning null when absent.</summary>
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
	
		/// <summary>Returns the single attribute of type T on the provider, or null if the provider is null or the attribute is missing.</summary>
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
	
		public static string EmmyDoc(this ICustomAttributeProvider provider)
		{
			return provider.GetAttrOr<EmmyDocAttribute>()?.Documentation;
		}
	
		public static string[] EmmyChoice(this ICustomAttributeProvider provider)
		{
			return provider.GetAttrOr<EmmyChoiceAttribute>()?.Values;
		}
	
		public static string EmmyAlias(this ICustomAttributeProvider provider)
		{
			return provider.GetAttrOr<EmmyAliasAttribute>()?.Alias;
		}
	
		public static string EmmyDeprecated(this ICustomAttributeProvider provider)
		{
			return provider.GetAttrOr<EmmyDeprecatedAttribute>()?.DeprecationNotice;
		}
	}
	
}