using System.Collections.Generic;
using System.Linq;
using ArcCreate.Utility.InfiniteScroll;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Owns the macro list and recent-macro panel, tracking the currently selected macro for the Lua macro runner.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class MacroPicker : MonoBehaviour
	{
		/// <summary>Infinite-scroll view that renders the full macro tree hierarchy.</summary>
		[SerializeField]
		private InfiniteScroll scroll;
	
		/// <summary>Table bound to the most-recently-run macros, ordered newest first.</summary>
		[SerializeField]
		private LastRunMacroTable recentTable;
	
		/// <summary>In-memory run history, deduplicated by macro Id and capped by insertion order.</summary>
		private readonly List<MacroDefinition> lastRunMacros = new List<MacroDefinition>();
	
		/// <summary>Macro currently chosen in the picker; consumed by the macro runner.</summary>
		public MacroDefinition Selected { get; set; }
	
		/// <summary>Rebuilds the scroll view from the macro tree, treating each definition as a cell.</summary>
		public void SetData(List<MacroDefinition> tree)
		{
			scroll.SetData(tree.Cast<CellData>().ToList());
		}
	
		/// <summary>Moves the macro to the front of the recent history, removing any prior entry with the same Id, and refreshes the recent table.</summary>
		public void SetLastRunMacro(MacroDefinition macro)
		{
			for (int i = lastRunMacros.Count - 1; i >= 0; i--)
			{
				if (lastRunMacros[i].Id == macro.Id)
				{
					lastRunMacros.RemoveAt(i);
				}
			}
			lastRunMacros.Insert(0, macro);
			recentTable.SetData(lastRunMacros);
		}
	}
	
}