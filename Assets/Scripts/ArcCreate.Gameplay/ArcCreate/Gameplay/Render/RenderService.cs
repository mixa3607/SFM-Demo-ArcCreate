using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ArcCreate.Gameplay.Utility;
using UnityEngine;

namespace ArcCreate.Gameplay.Render
{
	/// <summary>Unity render backend for IRenderService that batches notes, arcs, traces and shadows into per-texture InstancedRendererPools and flushes them each frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class RenderService : MonoBehaviour, IRenderService
	{
		[SerializeField]
		private Camera notesCamera;
	
		/// <summary>Unity layer assigned to every instanced draw rendered through the notes camera.</summary>
		[SerializeField]
		private int layer;
	
		[Header("Meshes")]
		[SerializeField]
		private Mesh arctapMesh;
	
		[SerializeField]
		private Mesh arctapSfxMesh;
	
		[SerializeField]
		private Mesh arctapShadowMesh;
	
		[SerializeField]
		private Mesh tapMesh;
	
		[SerializeField]
		private Mesh holdMesh;
	
		[SerializeField]
		private Mesh connectionLineMesh;
	
		[SerializeField]
		private Mesh heightIndicatorMesh;
	
		[SerializeField]
		private Mesh arcCapMesh;
	
		[SerializeField]
		private Mesh arcCapControllerMesh;
	
		[SerializeField]
		[Header("Materials")]
		private Material baseArctapMaterial;
	
		[SerializeField]
		private Material baseTapMaterial;
	
		[SerializeField]
		private Material baseHoldMaterial;
	
		[SerializeField]
		private Material baseArcCapMaterial;
	
		[SerializeField]
		private Material arctapShadowMaterial;
	
		[SerializeField]
		private Material heightIndicatorMaterial;
	
		[SerializeField]
		private Material connectionLineMaterial;
	
		private readonly List<Material> generatedMaterials;
	
		private readonly Dictionary<Texture, InstancedRendererPool> tapDrawers;
	
		private readonly Dictionary<Texture, InstancedRendererPool> holdDrawers;
	
		private InstancedRendererPool connectionLineDrawer;
	
		private readonly List<ArcDrawCall> queuedArcDrawCalls;
	
		private readonly List<ArcDrawCall> queuedTraceDrawCalls;
	
		/// <summary>Orders queued arc and trace draw calls by depth so far segments are registered before near ones.</summary>
		private readonly IComparer<ArcDrawCall> arcDrawCallComparer;
	
		private InstancedRendererPool arcSegmentDrawer;
	
		private InstancedRendererPool arcHeadDrawer;
	
		private readonly Dictionary<Texture, InstancedRendererPool> arcCapDrawers;
	
		private InstancedRendererPool arcShadowDrawer;
	
		private InstancedRendererPool traceSegmentDrawer;
	
		private InstancedRendererPool traceHeadDrawer;
	
		private InstancedRendererPool traceShadowDrawer;
	
		private InstancedRendererPool heightIndicatorDrawer;
	
		private readonly Dictionary<Texture, InstancedRendererPool> arctapDrawers;
	
		private readonly Dictionary<Texture, InstancedRendererPool> arctapSfxDrawers;
	
		private InstancedRendererPool arctapShadowDrawer;
	
		public bool IsLoaded { get; private set; }
	
		public Mesh TapMesh => tapMesh;
	
		public Mesh HoldMesh => holdMesh;
	
		public Mesh ArcTapMesh => arctapMesh;
	
		public void DrawTap(Texture texture, Matrix4x4 matrix, Color color, bool selected)
		{
			if (!tapDrawers.ContainsKey(texture))
			{
				Material material = UnityEngine.Object.Instantiate(baseTapMaterial);
				material.mainTexture = texture;
				generatedMaterials.Add(material);
				tapDrawers.Add(texture, new InstancedRendererPool(material, tapMesh, useProperties: true));
			}
			float x = (selected ? 1f : 0f);
			Vector4 property = new Vector4
			{
				x = x,
				y = 0f,
				z = 0f,
				w = 0f
			};
			tapDrawers[texture].RegisterInstance(matrix, color, property);
		}
	
		public void DrawHold(Texture texture, Matrix4x4 matrix, Color color, bool selected, float from, bool highlight)
		{
			if (!holdDrawers.ContainsKey(texture))
			{
				Material material = UnityEngine.Object.Instantiate(baseHoldMaterial);
				material.mainTexture = texture;
				generatedMaterials.Add(material);
				holdDrawers.Add(texture, new InstancedRendererPool(material, holdMesh, useProperties: true));
			}
			float x = (selected ? 1f : 0f);
			float z = (highlight ? 1f : 0f);
			Vector4 property = new Vector4
			{
				x = x,
				y = from,
				z = z,
				w = 0f
			};
			holdDrawers[texture].RegisterInstance(matrix, color, property);
		}
	
		public void DrawConnectionLine(Matrix4x4 matrix, Color color)
		{
			connectionLineDrawer.RegisterInstance(matrix, color);
		}
	
		/// <summary>Queues an arc segment, blending the skin low/high colors by height y and tinting toward white by redValue.</summary>
		public void DrawArcSegment(int colorId, bool highlight, Matrix4x4 matrix, Color color, bool selected, float redValue, float y, float depth)
		{
			(Color arcColor, Color lowColor) = Services.Skin.GetArcColor(colorId);
			float t = Mathf.Clamp01((y - 1f) / 4.5f);
			Color baseColor = Color.Lerp(lowColor, arcColor, t);
			float red = Mathf.Clamp01(redValue);
			float r = Mathf.Lerp(baseColor.r, 1f, red) * color.r;
			float g = baseColor.g * (1f - red) * color.g;
			float b = baseColor.b * (1f - red) * color.b;
			float a = Mathf.Lerp(baseColor.a, 1f, red) * color.a;
			float x = (selected ? 1f : 0f);
			float propertyY = (highlight ? 1f : 0f);
			queuedArcDrawCalls.Add(new ArcDrawCall
			{
				Matrix = matrix,
				Color = new Color(r, g, b, a),
				Properties = new Vector4(x, propertyY, 0f, 0f),
				Depth = depth
			});
		}
	
		public void DrawTraceSegment(Matrix4x4 matrix, Color color, bool selected, float depth)
		{
			float x = (selected ? 1f : 0f);
			queuedTraceDrawCalls.Add(new ArcDrawCall
			{
				Matrix = matrix,
				Color = color,
				Properties = new Vector4(x, 0f, 0f, 0f),
				Depth = depth
			});
		}
	
		public void DrawArcShadow(Matrix4x4 matrix, Color color, Vector4 cornerOffset)
		{
			arcShadowDrawer.RegisterInstance(matrix, color, cornerOffset);
		}
	
		public void DrawTraceShadow(Matrix4x4 matrix, Color color)
		{
			traceShadowDrawer.RegisterInstance(matrix, color);
		}
	
		public void DrawArcHead(int colorId, bool highlight, Matrix4x4 matrix, Color color, bool selected, float redValue, float y)
		{
			(Color arcColor, Color lowColor) = Services.Skin.GetArcColor(colorId);
			float t = Mathf.Clamp01((y - 1f) / 4.5f);
			Color baseColor = Color.Lerp(lowColor, arcColor, t);
			float red = Mathf.Clamp01(redValue);
			color.r = Mathf.Lerp(baseColor.r, 1f, red) * color.r;
			color.g = baseColor.g * (1f - red) * color.g;
			color.b = baseColor.b * (1f - red) * color.b;
			color.a = Mathf.Lerp(baseColor.a, 1f, red) * color.a;
			float x = (selected ? 1f : 0f);
			float propertyY = (highlight ? 1f : 0f);
			Vector4 property = new Vector4
			{
				x = x,
				y = propertyY,
				z = 0f,
				w = 0f
			};
			arcHeadDrawer.RegisterInstance(matrix, color, property);
		}
	
		public void DrawTraceHead(Matrix4x4 matrix, Color color, bool selected)
		{
			float x = (selected ? 1f : 0f);
			Vector4 property = new Vector4
			{
				x = x,
				y = 0f,
				z = 0f,
				w = 0f
			};
			traceHeadDrawer.RegisterInstance(matrix, color, property);
		}
	
		public void DrawArcCap(Texture texture, Matrix4x4 matrix, Color color, bool isController)
		{
			if (!arcCapDrawers.ContainsKey(texture))
			{
				Material material = UnityEngine.Object.Instantiate(baseArcCapMaterial);
				material.mainTexture = texture;
				generatedMaterials.Add(material);
				Mesh mesh = (isController ? arcCapControllerMesh : arcCapMesh);
				arcCapDrawers.Add(texture, new InstancedRendererPool(material, mesh, useProperties: false));
			}
			arcCapDrawers[texture].RegisterInstance(matrix, color);
		}
	
		public void DrawHeightIndicator(Matrix4x4 matrix, Color color)
		{
			heightIndicatorDrawer.RegisterInstance(matrix, color);
		}
	
		public void DrawArcTap(bool sfx, Texture texture, Matrix4x4 matrix, Color color, bool selected)
		{
			Dictionary<Texture, InstancedRendererPool> drawers = (sfx ? arctapSfxDrawers : arctapDrawers);
			Mesh mesh = (sfx ? arctapSfxMesh : arctapMesh);
			if (!drawers.ContainsKey(texture))
			{
				Material material = UnityEngine.Object.Instantiate(baseArctapMaterial);
				material.mainTexture = texture;
				generatedMaterials.Add(material);
				drawers.Add(texture, new InstancedRendererPool(material, mesh, useProperties: true));
			}
			float x = (selected ? 1f : 0f);
			Vector4 property = new Vector4
			{
				x = x,
				y = 0f,
				z = 0f,
				w = 0f
			};
			drawers[texture].RegisterInstance(matrix, color, property);
		}
	
		public void DrawArcTapShadow(Matrix4x4 matrix, Color color)
		{
			arctapShadowDrawer.RegisterInstance(matrix, color);
		}
	
		/// <summary>Flushes every instanced pool and depth-sorted queued batch; does nothing while the notes camera is disabled or inactive.</summary>
		public void UpdateRenderers()
		{
			if (!notesCamera.enabled)
			{
				return;
			}
			if (!notesCamera.gameObject.activeInHierarchy)
			{
				return;
			}
			foreach (InstancedRendererPool drawer in holdDrawers.Values)
			{
				drawer.Draw(notesCamera, layer);
			}
			connectionLineDrawer.Draw(notesCamera, layer);
			foreach (InstancedRendererPool drawer2 in tapDrawers.Values)
			{
				drawer2.Draw(notesCamera, layer);
			}
			traceShadowDrawer.Draw(notesCamera, layer);
			arcShadowDrawer.Draw(notesCamera, layer);
			queuedTraceDrawCalls.Sort(arcDrawCallComparer);
			foreach (ArcDrawCall drawCall in queuedTraceDrawCalls)
			{
				traceSegmentDrawer.RegisterInstance(drawCall.Matrix, drawCall.Color, drawCall.Properties);
			}
			traceSegmentDrawer.Draw(notesCamera, layer);
			queuedTraceDrawCalls.Clear();
			traceHeadDrawer.Draw(notesCamera, layer);
			arctapShadowDrawer.Draw(notesCamera, layer);
			heightIndicatorDrawer.Draw(notesCamera, layer);
			foreach (InstancedRendererPool drawer3 in arcCapDrawers.Values)
			{
				drawer3.Draw(notesCamera, layer);
			}
			queuedArcDrawCalls.Sort(arcDrawCallComparer);
			foreach (ArcDrawCall drawCall2 in queuedArcDrawCalls)
			{
				arcSegmentDrawer.RegisterInstance(drawCall2.Matrix, drawCall2.Color, drawCall2.Properties);
			}
			arcSegmentDrawer.Draw(notesCamera, layer);
			queuedArcDrawCalls.Clear();
			foreach (InstancedRendererPool drawer4 in arctapDrawers.Values)
			{
				drawer4.Draw(notesCamera, layer);
			}
			foreach (InstancedRendererPool drawer5 in arctapSfxDrawers.Values)
			{
				drawer5.Draw(notesCamera, layer);
			}
			arcHeadDrawer.Draw(notesCamera, layer);
		}
	
		public void SetTraceMaterial(Material material)
		{
			if (traceSegmentDrawer != null)
			{
				traceSegmentDrawer.Dispose();
			}
			traceSegmentDrawer = new InstancedRendererPool(material, ArcMeshGenerator.GetSegmentMesh(isTrace: true), useProperties: true);
			if (traceHeadDrawer != null)
			{
				traceHeadDrawer.Dispose();
			}
			traceHeadDrawer = new InstancedRendererPool(material, ArcMeshGenerator.GetHeadMesh(isTrace: true), useProperties: true);
			UpdateLoadedState();
		}
	
		public void SetShadowMaterial(Material material)
		{
			if (arcShadowDrawer != null)
			{
				arcShadowDrawer.Dispose();
			}
			arcShadowDrawer = new InstancedRendererPool(material, ArcMeshGenerator.GetShadowMesh(isTrace: false), useProperties: true);
			if (traceShadowDrawer != null)
			{
				traceShadowDrawer.Dispose();
			}
			traceShadowDrawer = new InstancedRendererPool(material, ArcMeshGenerator.GetShadowMesh(isTrace: true), useProperties: false);
			UpdateLoadedState();
		}
	
		public void SetArcMaterial(Material material)
		{
			if (arcSegmentDrawer != null)
			{
				arcSegmentDrawer.Dispose();
			}
			if (arcHeadDrawer != null)
			{
				arcHeadDrawer.Dispose();
			}
			arcSegmentDrawer = new InstancedRendererPool(material, ArcMeshGenerator.GetSegmentMesh(isTrace: false), useProperties: true);
			arcHeadDrawer = new InstancedRendererPool(material, ArcMeshGenerator.GetHeadMesh(isTrace: false), useProperties: true);
			UpdateLoadedState();
		}
	
		/// <summary>Rebuilds the height-indicator and arc-tap shadow pools from the skin-supplied textures.</summary>
		public void SetTextures(Texture heightIndicator, Texture arctapShadow)
		{
			if (heightIndicatorDrawer != null)
			{
				heightIndicatorDrawer.Dispose();
			}
			if (arctapShadowDrawer != null)
			{
				arctapShadowDrawer.Dispose();
			}
			Material material = UnityEngine.Object.Instantiate(heightIndicatorMaterial);
			material.mainTexture = heightIndicator;
			generatedMaterials.Add(material);
			heightIndicatorDrawer = new InstancedRendererPool(material, heightIndicatorMesh, useProperties: false);
			Material shadowMaterial = UnityEngine.Object.Instantiate(arctapShadowMaterial);
			shadowMaterial.mainTexture = arctapShadow;
			generatedMaterials.Add(shadowMaterial);
			arctapShadowDrawer = new InstancedRendererPool(shadowMaterial, arctapShadowMesh, useProperties: false);
			UpdateLoadedState();
		}
	
		/// <summary>Marks the service loaded only once all internally managed material pools have been assigned.</summary>
		private void UpdateLoadedState()
		{
			IsLoaded = connectionLineDrawer != null && arcSegmentDrawer != null && arcHeadDrawer != null && traceSegmentDrawer != null && traceHeadDrawer != null && arcShadowDrawer != null && traceShadowDrawer != null && heightIndicatorDrawer != null && arctapShadowDrawer != null;
		}
	
		private void Awake()
		{
			Shader.WarmupAllShaders();
			connectionLineDrawer = new InstancedRendererPool(connectionLineMaterial, connectionLineMesh, useProperties: false);
			UpdateLoadedState();
		}
	
		private void OnDestroy()
		{
			foreach (Material material in generatedMaterials)
			{
				UnityEngine.Object.Destroy(material);
			}
			generatedMaterials.Clear();
			foreach (InstancedRendererPool drawer in holdDrawers.Values)
			{
				drawer.Dispose();
			}
			connectionLineDrawer.Dispose();
			foreach (InstancedRendererPool drawer2 in tapDrawers.Values)
			{
				drawer2.Dispose();
			}
			traceShadowDrawer.Dispose();
			arcShadowDrawer.Dispose();
			traceSegmentDrawer.Dispose();
			traceHeadDrawer.Dispose();
			arctapShadowDrawer.Dispose();
			heightIndicatorDrawer.Dispose();
			foreach (InstancedRendererPool drawer3 in arcCapDrawers.Values)
			{
				drawer3.Dispose();
			}
			arcSegmentDrawer.Dispose();
			foreach (InstancedRendererPool drawer4 in arctapDrawers.Values)
			{
				drawer4.Dispose();
			}
			foreach (InstancedRendererPool drawer5 in arctapSfxDrawers.Values)
			{
				drawer5.Dispose();
			}
			arcHeadDrawer.Dispose();
		}
	
		public RenderService()
		{
			generatedMaterials = new List<Material>();
			tapDrawers = new Dictionary<Texture, InstancedRendererPool>();
			holdDrawers = new Dictionary<Texture, InstancedRendererPool>();
			queuedArcDrawCalls = new List<ArcDrawCall>();
			queuedTraceDrawCalls = new List<ArcDrawCall>();
			arcDrawCallComparer = new ArcDrawCallComparer();
			arcCapDrawers = new Dictionary<Texture, InstancedRendererPool>();
			arctapDrawers = new Dictionary<Texture, InstancedRendererPool>();
			arctapSfxDrawers = new Dictionary<Texture, InstancedRendererPool>();
		}
	}
	
}