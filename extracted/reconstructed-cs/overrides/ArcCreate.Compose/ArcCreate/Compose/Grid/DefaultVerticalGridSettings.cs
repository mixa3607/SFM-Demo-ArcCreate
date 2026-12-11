using System.Collections.Generic;
using ArcCreate.Gameplay;
using UnityEngine;

namespace ArcCreate.Compose.Grid;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class DefaultVerticalGridSettings : IVerticalGridSettings
{
	public Rect ColliderArea => new Rect(-8.5f, 0f, 17f, 5.5f);

	public Color PanelColor => VerticalGrid.DefaultPanelColor;

	public float SnapTolerance => 1f;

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

	public List<Area> Areas => new List<Area>();

	public float IncrementX => 0.125f;

	public float IncrementY => 0.25f;
}
