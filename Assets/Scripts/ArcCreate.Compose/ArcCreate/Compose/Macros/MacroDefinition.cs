using System;
using System.Collections.Generic;
using ArcCreate.Utility.InfiniteScroll;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Node in the macro tree shown by MacroPicker; a null Callback marks a folder, otherwise the node is an executable Lua macro.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class MacroDefinition : CellData, IComparable<MacroDefinition>
	{
		/// <summary>Ids of folders the user has expanded, persisted across macro reloads so fold state survives re-scanning.</summary>
		private static readonly HashSet<string> ExpandedIds = new HashSet<string>();
	
		/// <summary>Material icon unicode for this node; when null MacroCell falls back to the folder icon for folders and hides the icon otherwise.</summary>
		public string Icon { get; set; }
	
		public string Id { get; set; }
	
		public string Name { get; set; }
	
		/// <summary>Lua script that registered this macro; used to spawn the callback coroutine at run time.</summary>
		public Script Script { get; set; }
	
		/// <summary>Lua entry point executed by MacroLuaEnvironment.RunMacro; null for folder nodes.</summary>
		public DynValue Callback { get; set; }
	
		public MacroDefinition(string id)
		{
			Id = id;
			CollapsedByDefault = !ExpandedIds.Contains(id);
		}
	
		/// <summary>Flips the stored default fold state for the given folder id when the user clicks it in MacroCell.</summary>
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
	
		/// <summary>Orders macro tree nodes alphabetically by id.</summary>
		public int CompareTo(MacroDefinition other)
		{
			return Id.CompareTo(other.Id);
		}
	
		/// <summary>Recursively removes the descendant with the given id from this node's subtree, including nested matches.</summary>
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
	
}