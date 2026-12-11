using System;
using System.Collections.Generic;
using ArcCreate.Utility.InfiniteScroll;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class MacroDefinition : CellData, IComparable<MacroDefinition>
{
	private static readonly HashSet<string> ExpandedIds = new HashSet<string>();

	public string Icon { get; set; }

	public string Id { get; set; }

	public string Name { get; set; }

	public Script Script { get; set; }

	public DynValue Callback { get; set; }

	public MacroDefinition(string id)
	{
		Id = id;
		CollapsedByDefault = !ExpandedIds.Contains(id);
	}

	public static void ToggleCollapseByDefault(string macroId)
	{
		if (!ExpandedIds.Contains(macroId))
		{
			ExpandedIds.Add(macroId);
		}
		else
		{
			ExpandedIds.Remove(macroId);
		}
	}

	public int CompareTo(MacroDefinition other)
	{
		return Id.CompareTo(other.Id);
	}

	public void RemoveNode(string id)
	{
		for (int i = Children.Count - 1; i >= 0; i--)
		{
			CellData cellData = Children[i];
			if (cellData is MacroDefinition macroDefinition)
			{
				if (macroDefinition.Id == id)
				{
					Children.RemoveAt(i);
				}
				macroDefinition.RemoveNode(id);
			}
		}
	}
}
