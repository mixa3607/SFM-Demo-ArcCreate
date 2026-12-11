using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.RepresentationModel;

namespace ArcCreate.Utility
{
	/// <summary>Flattens nested YAML mappings into dictionaries keyed by dot-joined paths, used by I18n to load locale files.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class YamlExtractor
	{
		public static void ExtractTo(Dictionary<string, string> dict, TextReader input)
		{
			YamlStream yamlStream = new YamlStream();
			yamlStream.Load(input);
			YamlDocument document = yamlStream.Documents[0];
			ExtractTo(dict, (YamlMappingNode)document.RootNode, "");
		}
	
		public static void ExtractListsTo(Dictionary<string, List<string>> dict, TextReader input)
		{
			YamlStream yamlStream = new YamlStream();
			yamlStream.Load(input);
			YamlDocument document = yamlStream.Documents[0];
			ExtractListsTo(dict, (YamlMappingNode)document.RootNode, "");
		}
	
		public static void ExtractTo(Dictionary<string, string> dict, YamlMappingNode node, string key)
		{
			foreach (KeyValuePair<YamlNode, YamlNode> child in node.Children)
			{
				YamlScalarNode scalarKey = child.Key as YamlScalarNode;
				string fullKey = scalarKey.Value;
				if (!string.IsNullOrEmpty(key))
				{
					fullKey = key + "." + fullKey;
				}
				YamlNode value = child.Value;
				YamlScalarNode scalarValue = value as YamlScalarNode;
				if (scalarValue != null)
				{
					dict.Add(fullKey, scalarValue.Value);
				}
				else
				{
					ExtractTo(dict, value as YamlMappingNode, fullKey);
				}
			}
		}
	
		/// <summary>Stores sequence nodes as their string items and scalar nodes as single-element lists, recursing into nested mappings.</summary>
		public static void ExtractListsTo(Dictionary<string, List<string>> dict, YamlMappingNode node, string key)
		{
			foreach (KeyValuePair<YamlNode, YamlNode> child in node.Children)
			{
				YamlScalarNode scalarKey = child.Key as YamlScalarNode;
				string fullKey = scalarKey.Value;
				if (!string.IsNullOrEmpty(key))
				{
					fullKey = key + "." + fullKey;
				}
				YamlNode value = child.Value;
				YamlSequenceNode sequence = value as YamlSequenceNode;
				if (sequence != null)
				{
					List<string> sequenceValues = new List<string>();
					foreach (YamlNode sequenceItem in sequence)
					{
						if (sequenceItem is YamlScalarNode scalarItem)
						{
							sequenceValues.Add(scalarItem.Value);
						}
					}
					dict.Add(fullKey, sequenceValues);
					continue;
				}
				YamlScalarNode scalar = value as YamlScalarNode;
				if (scalar != null)
				{
					List<string> scalarValueList = new List<string>();
					scalarValueList.Add(scalar.Value);
					dict.Add(fullKey, scalarValueList);
					continue;
				}
				YamlMappingNode mapping = value as YamlMappingNode;
				if (mapping != null)
				{
					ExtractListsTo(dict, mapping, fullKey);
				}
			}
		}
	}
	
}