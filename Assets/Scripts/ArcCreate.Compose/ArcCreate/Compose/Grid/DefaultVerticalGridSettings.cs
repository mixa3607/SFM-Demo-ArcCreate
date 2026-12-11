using System.Collections.Generic;
using ArcCreate.Gameplay;
using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Fallback vertical grid used by GridSettings when no custom Lua grid script loads; draws 0.125 arc-x and 0.25 arc-y guidelines over a fixed 17x5.5 world-unit panel.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class DefaultVerticalGridSettings : IVerticalGridSettings
	{
		/// <summary>World-space rectangle from x -8.5 to 8.5 and y 0 to 5.5 used for grid pointer hit-testing.</summary>
		public Rect ColliderArea => new Rect(-8.5f, 0f, 17f, 5.5f);
	
		public Color PanelColor => VerticalGrid.DefaultPanelColor;
	
		/// <summary>World-unit distance within which a dragged object snaps to the nearest grid line.</summary>
		public float SnapTolerance => 1f;
	
		/// <summary>Rebuilds the guideline set on each access: vertical lines every 0.125 arc-x, horizontal lines every 0.25 arc-y, plus an extra baseline at arc-y 0.</summary>
		public List<Line> Lines
		{
			get
			{
				List<Line> lines = new List<Line>();
				for (float x = -0.5f; x <= 1.5f; x += 0.125f)
				{
					float worldX = ArcFormula.ArcXToWorld(x);
					lines.Add(new Line
					{
						Start = new Vector2(worldX, 0f),
						End = new Vector2(worldX, 5.5f),
						Color = VerticalGrid.DefaultLineColor,
						Interactable = true,
					});
				}
	
				for (float y = 0f; y <= 1f; y += 0.25f)
				{
					float worldY = ArcFormula.ArcYToWorld(y);
					lines.Add(new Line
					{
						Start = new Vector2(-8.5f, worldY),
						End = new Vector2(8.5f, worldY),
						Color = VerticalGrid.DefaultLineColor,
						Interactable = true,
					});
				}
	
				lines.Add(new Line
				{
					Start = new Vector2(-8.5f, 0f),
					End = new Vector2(8.5f, 0f),
					Color = VerticalGrid.DefaultLineColor,
					Interactable = true,
				});
				return lines;
			}
		}
	
		/// <summary>Always empty; the default grid exposes no selectable solid areas.</summary>
		public List<Area> Areas => new List<Area>();
	
		/// <summary>Arc-space spacing between vertical grid lines (1/8 unit).</summary>
		public float IncrementX => 0.125f;
	
		/// <summary>Arc-space spacing between horizontal grid lines (1/4 unit).</summary>
		public float IncrementY => 0.25f;
	}
	
}