using System;
using System.Collections.Generic;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay;
using ArcCreate.Utility.Lua;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Lua user-data implementation of IVerticalGridSettings that lets scripts register lines/areas and the collider, converting arc coordinates to Unity world space.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[MoonSharpUserData]
	public class LuaVerticalGridSettings : IVerticalGridSettings, IScriptSetup
	{
		[MoonSharpHidden]
		public Rect ColliderArea { get; private set; } = VerticalGrid.DefaultArea;
	
		[MoonSharpHidden]
		public Color PanelColor { get; private set; } = VerticalGrid.DefaultPanelColor;
	
		[MoonSharpHidden]
		public List<Line> Lines { get; private set; } = new List<Line>();
	
		[MoonSharpHidden]
		public List<Area> Areas { get; private set; } = new List<Area>();
	
		public float SnapTolerance { get; set; } = VerticalGrid.DefaultSnapTolerance;
	
		public float IncrementX { get; set; } = VerticalGrid.DefaultIncrementX;
	
		public float IncrementY { get; set; } = VerticalGrid.DefaultIncrementY;
	
		public LuaVerticalGridSettings(string settings)
		{
			UserData.RegisterAssembly();
			LuaRunner.RunScript(settings, this);
		}
	
		[MoonSharpHidden]
		public void SetupScript(Script script)
		{
			script.Globals["grid"] = this;
			script.Globals["Grid"] = this;
			script.Globals["defaultColor"] = new RGBA(VerticalGrid.DefaultLineColor);
			script.Globals["notify"] = (Action<object>)(value => Services.Popups.Notify(Severity.Info, value.ToString()));
			script.Globals["notifyWarning"] = (Action<object>)(value => Services.Popups.Notify(Severity.Warning, value.ToString()));
			script.Globals["notifyError"] = (Action<object>)(value => Services.Popups.Notify(Severity.Error, value.ToString()));
		}
	
		public void SetCollider(float xFrom, float xTo, float yFrom, float yTo)
		{
			float xMin = ArcFormula.ArcXToWorld(xFrom);
			float xMax = ArcFormula.ArcXToWorld(xTo);
			float yMin = ArcFormula.ArcYToWorld(yFrom);
			float yMax = ArcFormula.ArcYToWorld(yTo);
			ColliderArea = new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
		}
	
		public void SetCollider(XY from, XY to)
		{
			float xMin = ArcFormula.ArcXToWorld(from.X);
			float xMax = ArcFormula.ArcXToWorld(to.X);
			float yMin = ArcFormula.ArcYToWorld(from.Y);
			float yMax = ArcFormula.ArcYToWorld(to.Y);
			ColliderArea = new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
		}
	
		public void SetPanelColor(string colorHex)
		{
			if (!string.IsNullOrEmpty(colorHex) && ColorUtility.TryParseHtmlString(colorHex, out var color))
			{
				PanelColor = color;
			}
			else
			{
				PanelColor = VerticalGrid.DefaultLineColor;
			}
		}
	
		public void SetPanelColor(RGBA rgba)
		{
			PanelColor = rgba.ToColor();
		}
	
		public void SetPanelColor(HSVA hsva)
		{
			PanelColor = ArcCreate.Utility.Lua.Convert.HSVAToRGBA(hsva).ToColor();
		}
	
		public void DrawLine(float xFrom, float xTo, float yFrom, float yTo)
		{
			DrawLine(xFrom, xTo, yFrom, yTo, VerticalGrid.DefaultLineColor);
		}
	
		public void DrawLine(float xFrom, float xTo, float yFrom, float yTo, Color color)
		{
			float startX = ArcFormula.ArcXToWorld(xFrom);
			float endX = ArcFormula.ArcXToWorld(xTo);
			float startY = ArcFormula.ArcYToWorld(yFrom);
			float endY = ArcFormula.ArcYToWorld(yTo);
			Lines.Add(new Line
			{
				Start = new Vector2(startX, startY),
				End = new Vector2(endX, endY),
				Color = color,
				Interactable = true
			});
		}
	
		public void DrawLine(float xFrom, float xTo, float yFrom, float yTo, string colorHex)
		{
			Color color = ((string.IsNullOrEmpty(colorHex) || !ColorUtility.TryParseHtmlString(colorHex, out var parsedColor)) ? VerticalGrid.DefaultLineColor : parsedColor);
			DrawLine(xFrom, xTo, yFrom, yTo, color);
		}
	
		public void DrawLine(float xFrom, float xTo, float yFrom, float yTo, RGBA color)
		{
			DrawLine(xFrom, xTo, yFrom, yTo, color.ToColor());
		}
	
		public void DrawLine(float xFrom, float xTo, float yFrom, float yTo, HSVA color)
		{
			DrawLine(xFrom, xTo, yFrom, yTo, ArcCreate.Utility.Lua.Convert.HSVAToRGBA(color).ToColor());
		}
	
		public void DrawLine(XY from, XY to, string color)
		{
			Color lineColor = ((string.IsNullOrEmpty(color) || !ColorUtility.TryParseHtmlString(color, out var parsedColor)) ? VerticalGrid.DefaultLineColor : parsedColor);
			DrawLine(from.X, to.X, from.Y, to.Y, lineColor);
		}
	
		public void DrawLine(XY from, XY to, RGBA color)
		{
			DrawLine(from.X, to.X, from.Y, to.Y, color.ToColor());
		}
	
		public void DrawLine(XY from, XY to, HSVA color)
		{
			DrawLine(from.X, to.X, from.Y, to.Y, ArcCreate.Utility.Lua.Convert.HSVAToRGBA(color).ToColor());
		}
	
		public void DrawLineDecorative(float xFrom, float xTo, float yFrom, float yTo)
		{
			DrawLineDecorative(xFrom, xTo, yFrom, yTo, VerticalGrid.DefaultLineColor);
		}
	
		/// <summary>Adds a non-interactable decoration line, so it is drawn by the grid but cannot be hovered or edited.</summary>
		public void DrawLineDecorative(float xFrom, float xTo, float yFrom, float yTo, Color color)
		{
			float startX = ArcFormula.ArcXToWorld(xFrom);
			float endX = ArcFormula.ArcXToWorld(xTo);
			float startY = ArcFormula.ArcYToWorld(yFrom);
			float endY = ArcFormula.ArcYToWorld(yTo);
			Lines.Add(new Line
			{
				Start = new Vector2(startX, startY),
				End = new Vector2(endX, endY),
				Color = color,
				Interactable = false
			});
		}
	
		public void DrawLineDecorative(float xFrom, float xTo, float yFrom, float yTo, string colorHex)
		{
			Color color = ((string.IsNullOrEmpty(colorHex) || !ColorUtility.TryParseHtmlString(colorHex, out var parsedColor)) ? VerticalGrid.DefaultLineColor : parsedColor);
			DrawLineDecorative(xFrom, xTo, yFrom, yTo, color);
		}
	
		public void DrawLineDecorative(float xFrom, float xTo, float yFrom, float yTo, RGBA color)
		{
			DrawLineDecorative(xFrom, xTo, yFrom, yTo, color.ToColor());
		}
	
		public void DrawLineDecorative(float xFrom, float xTo, float yFrom, float yTo, HSVA color)
		{
			DrawLineDecorative(xFrom, xTo, yFrom, yTo, ArcCreate.Utility.Lua.Convert.HSVAToRGBA(color).ToColor());
		}
	
		public void DrawLineDecorative(XY from, XY to, string color)
		{
			Color lineColor = ((string.IsNullOrEmpty(color) || !ColorUtility.TryParseHtmlString(color, out var parsedColor)) ? VerticalGrid.DefaultLineColor : parsedColor);
			DrawLineDecorative(from.X, to.X, from.Y, to.Y, lineColor);
		}
	
		public void DrawLineDecorative(XY from, XY to, RGBA color)
		{
			DrawLineDecorative(from.X, to.X, from.Y, to.Y, color.ToColor());
		}
	
		public void DrawLineDecorative(XY from, XY to, HSVA color)
		{
			DrawLineDecorative(from.X, to.X, from.Y, to.Y, ArcCreate.Utility.Lua.Convert.HSVAToRGBA(color).ToColor());
		}
	
		/// <summary>Registers a filled polygon; fewer than three points are ignored to avoid degenerate areas.</summary>
		public void DrawArea(Color color, params XY[] points)
		{
			if (points.Length < 3)
			{
				return;
			}
			Vector3[] worldPoints = new Vector3[points.Length];
			for (int i = 0; i < points.Length; i++)
			{
				worldPoints[i] = new Vector3(
					ArcFormula.ArcXToWorld(points[i].X),
					ArcFormula.ArcYToWorld(points[i].Y),
					0f);
			}
			Areas.Add(new Area
			{
				Color = color,
				Points = worldPoints
			});
		}
	
		public void DrawArea(RGBA rgba, params XY[] points)
		{
			DrawArea(rgba.ToColor(), points);
		}
	
		public void DrawArea(HSVA hsva, params XY[] points)
		{
			DrawArea(ArcCreate.Utility.Lua.Convert.HSVAToRGBA(hsva).ToColor(), points);
		}
	
		public void DrawArea(string colorHex, params XY[] points)
		{
			Color color = ((string.IsNullOrEmpty(colorHex) || !ColorUtility.TryParseHtmlString(colorHex, out var parsedColor)) ? VerticalGrid.DefaultPanelColor : parsedColor);
			DrawArea(color, points);
		}
	}
	
}