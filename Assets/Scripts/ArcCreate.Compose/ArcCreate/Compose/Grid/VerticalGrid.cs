using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Scenecontrol;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Renders the vertical grid panel, its lines and decorative areas, and snaps input points onto the grid.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class VerticalGrid : MonoBehaviour
	{
		/// <summary>Default collider area used when no vertical grid settings are supplied.</summary>
		public static readonly Rect DefaultArea = new Rect(-0.5f, -0.2f, 2f, 1f);
	
		/// <summary>Maximum world-space distance at which a point snaps to a grid line or intersection.</summary>
		public const float DefaultSnapTolerance = 1f;
	
		public const float DefaultIncrementX = 0.125f;
	
		public const float DefaultIncrementY = 0.25f;
	
		[SerializeField]
		private Color defaultLineColor;
	
		[SerializeField]
		private Color defaultPanelColor;
	
		[SerializeField]
		private MeshFilter verticalPanel;
	
		[SerializeField]
		private MeshRenderer verticalPanelRenderer;
	
		[SerializeField]
		private Transform gridParent;
	
		[SerializeField]
		private GameObject linePrefab;
	
		[SerializeField]
		private GameObject areaPrefab;
	
		private Pool<LineRenderer> linePool;
	
		private List<Line> lines;
	
		private List<Line> decorativeLines;
	
		private List<Vector2> cachedIntersections;
	
		private readonly List<MeshFilter> areaMeshes = new List<MeshFilter>();
	
		/// <summary>Snap distance in world units, supplied by the active vertical grid settings.</summary>
		private float snapTolerance;
	
		/// <summary>Whether the panel and snap coordinates are rescaled to match the current sky input height.</summary>
		private bool scaleGridToSkyInput;
	
		/// <summary>Vertical panel scale derived from the sky input height divided by 5.5 when sky-input scaling is enabled.</summary>
		private float verticalScale = 1f;
	
		private Rect area;
	
		public static Color DefaultLineColor { get; private set; }
	
		public static Color DefaultPanelColor { get; private set; }
	
		public void LoadGridSettings(Rect area, Color panelColor, float snapTolerance, List<Line> lines, List<Area> areas, bool scaleGridToSkyInput)
		{
			this.area = area;
			this.lines = lines.Where((Line def) => def.Interactable).ToList();
			decorativeLines = lines.Where((Line def) => !def.Interactable).ToList();
			cachedIntersections = VerticalGridHelper.PrecalculateIntersections(this.lines);
			this.scaleGridToSkyInput = scaleGridToSkyInput;
			this.snapTolerance = snapTolerance;
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			int nameID = Shader.PropertyToID("_Color");
			verticalPanelRenderer.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetColor(nameID, panelColor);
			verticalPanelRenderer.SetPropertyBlock(materialPropertyBlock);
			Mesh sharedMesh = verticalPanel.sharedMesh;
			UnityEngine.Object.Destroy(sharedMesh);
			MeshFilter meshFilter = verticalPanel;
			Mesh sharedMesh2 = MeshBuilder.BuildQuadMeshVertical(area);
			meshFilter.sharedMesh = sharedMesh2;
			MeshFilter meshFilter2 = verticalPanel;
			Mesh sharedMesh3 = verticalPanel.sharedMesh;
			meshFilter2.sharedMesh = sharedMesh3;
			DrawLines();
			GenerateAreas(areas);
		}
	
		public void SetGridEnabled(bool enabled)
		{
			GameObject gameObject = gridParent.gameObject;
			gameObject.SetActive(enabled);
			base.enabled = enabled;
		}
	
		public Vector2 SnapToVerticalGrid(Vector2 point)
		{
			Vector2 snappedPoint = VerticalGridHelper.SnapPoint(lines, cachedIntersections, new Vector2(point.x, point.y / verticalScale), snapTolerance);
			float x = Mathf.Round(snappedPoint.x * 1000f) / 1000f;
			float y = Mathf.Round(snappedPoint.y * 1000f) / 1000f * verticalScale;
			return new Vector2(x, y);
		}
	
		public void Setup()
		{
			DefaultLineColor = defaultLineColor;
			DefaultPanelColor = defaultPanelColor;
			string prefabName = linePrefab.name;
			Pool<LineRenderer> pool = Pools.New<LineRenderer>(prefabName, linePrefab, gridParent, 10);
			MeshFilter meshFilter = verticalPanel;
			linePool = pool;
			Mesh sharedMesh = meshFilter.sharedMesh;
			Mesh sharedMesh2 = UnityEngine.Object.Instantiate(sharedMesh);
			meshFilter.sharedMesh = sharedMesh2;
			MeshRenderer meshRenderer = verticalPanelRenderer;
			Material sharedMaterial = verticalPanelRenderer.sharedMaterial;
			Material material = UnityEngine.Object.Instantiate(sharedMaterial);
			meshRenderer.sharedMaterial = material;
		}
	
		public (float, float, float, float) GetBounds()
		{
			float minX = Math.Min(area.xMin, area.xMax);
			float minY = Math.Min(area.yMin, area.yMax);
			float maxX = Math.Max(area.xMax, area.xMin);
			float maxY = Math.Max(area.yMax, area.yMin);
			return (minX, minY * verticalScale, maxX, maxY * verticalScale);
		}
	
		private void ResizePanel(Rect area)
		{
			Mesh sharedMesh = verticalPanel.sharedMesh;
			UnityEngine.Object.Destroy(sharedMesh);
			MeshFilter meshFilter = verticalPanel;
			Mesh sharedMesh2 = MeshBuilder.BuildQuadMeshVertical(area);
			meshFilter.sharedMesh = sharedMesh2;
			MeshFilter meshFilter2 = verticalPanel;
			Mesh sharedMesh3 = verticalPanel.sharedMesh;
			meshFilter2.sharedMesh = sharedMesh3;
		}
	
		private void DrawLines()
		{
			linePool.ReturnAll();
			foreach (Line line in lines)
			{
				Draw(line);
			}
			foreach (Line decorativeLine in decorativeLines)
			{
				Draw(decorativeLine);
			}
		}
	
		private void GenerateAreas(List<Area> areas)
		{
			foreach (MeshFilter meshFilter in areaMeshes)
			{
				Mesh sharedMesh = meshFilter.sharedMesh;
				UnityEngine.Object.Destroy(sharedMesh);
			}
			areaMeshes.Clear();
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			int nameID = Shader.PropertyToID("_Color");
			foreach (Area area in areas)
			{
				Color color = area.Color;
				Mesh sharedMesh2 = MeshBuilder.BuildGenericVerticalMesh(area.Points);
				GameObject gameObject = UnityEngine.Object.Instantiate(areaPrefab, gridParent);
				MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
				component.GetPropertyBlock(materialPropertyBlock);
				materialPropertyBlock.SetColor(nameID, color);
				component.SetPropertyBlock(materialPropertyBlock);
				MeshFilter areaMeshFilter = gameObject.GetComponent<MeshFilter>();
				areaMeshFilter.sharedMesh = sharedMesh2;
				areaMeshes.Add(areaMeshFilter);
			}
		}
	
		private void Draw(Line def)
		{
			LineRenderer lineRenderer = linePool.Get();
			Vector3 from = new Vector3(def.Start.x, def.Start.y, 0f);
			Vector3 to = new Vector3(def.End.x, def.End.y, 0f);
			lineRenderer.DrawLine(from, to);
			lineRenderer.startColor = def.Color;
			lineRenderer.endColor = def.Color;
		}
	
		private void Update()
		{
			if (!scaleGridToSkyInput)
			{
				verticalPanel.transform.localScale = new Vector3(1f, 1f, 0.001f);
				verticalScale = 1f;
				return;
			}
			IScenecontrolControl scenecontrol = Services.Gameplay.Scenecontrol;
			Scene scene = scenecontrol.Scene;
			ValueChannel skyInputYChannel = scene.GetSkyInputYChannel();
			IChartControl chart = Services.Gameplay.Chart;
			var state = Values.EditingTimingGroup;
			TimingGroup timingGroup = chart.GetTimingGroup(state.Value);
			int timingFromZPosition = timingGroup.GetTimingFromZPosition(verticalPanel.transform.localPosition.z);
			float skyInputY = skyInputYChannel.ValueAt(timingFromZPosition);
			verticalScale = skyInputY / 5.5f;
			verticalPanel.transform.localScale = new Vector3(1f, verticalScale, 0.001f);
		}
	}
	
}