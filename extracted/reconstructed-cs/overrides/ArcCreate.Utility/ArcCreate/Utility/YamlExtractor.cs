using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.RepresentationModel;

namespace ArcCreate.Utility;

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
			string text = scalarKey.Value;
			if (!string.IsNullOrEmpty(key))
			{
				text = key + "." + text;
			}
			YamlNode value = child.Value;
			YamlScalarNode scalarValue = value as YamlScalarNode;
			if (scalarValue != null)
			{
				dict.Add(text, scalarValue.Value);
			}
			else
			{
				ExtractTo(dict, value as YamlMappingNode, text);
			}
		}
	}

	public static void ExtractListsTo(Dictionary<string, List<string>> dict, YamlMappingNode node, string key)
	{
		foreach (KeyValuePair<YamlNode, YamlNode> child in node.Children)
		{
			YamlScalarNode scalarKey = child.Key as YamlScalarNode;
			string text = scalarKey.Value;
			if (!string.IsNullOrEmpty(key))
			{
				text = key + "." + text;
			}
			YamlNode value = child.Value;
			YamlSequenceNode sequence = value as YamlSequenceNode;
			if (sequence != null)
			{
				List<string> list = new List<string>();
				foreach (YamlNode item in sequence)
				{
					if (item is YamlScalarNode scalarItem)
					{
						list.Add(scalarItem.Value);
					}
				}
				dict.Add(text, list);
				continue;
			}
			YamlScalarNode scalar = value as YamlScalarNode;
			if (scalar != null)
			{
				List<string> list2 = new List<string>();
				list2.Add(scalar.Value);
				dict.Add(text, list2);
				continue;
			}
			YamlMappingNode mapping = value as YamlMappingNode;
			if (mapping != null)
			{
				ExtractListsTo(dict, mapping, text);
			}
		}
	}
}
