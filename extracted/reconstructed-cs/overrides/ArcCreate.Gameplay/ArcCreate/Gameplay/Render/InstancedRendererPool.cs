using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Gameplay.Render;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class InstancedRendererPool
{
	private readonly Material material;

	private readonly Mesh mesh;

	private readonly bool useProperties;

	private readonly List<InstancedRenderer> renderers;

	private readonly List<Material> materials;

	private int index;

	public InstancedRendererPool(Material material, Mesh mesh, bool useProperties)
	{
		renderers = new List<InstancedRenderer>();
		materials = new List<Material>();
		this.material = material;
		this.mesh = mesh;
		this.useProperties = useProperties;
		CreateNewRenderer();
	}

	public void RegisterInstance(Matrix4x4 matrix, Color color, Vector4 property = default(Vector4))
	{
		if (!renderers[index].RegisterInstance(matrix, color, property))
		{
			index++;
			if (index >= renderers.Count)
			{
				CreateNewRenderer();
			}
			RegisterInstance(matrix, color, property);
		}
	}

	public void Draw(Camera camera, LayerMask layerMask)
	{
		for (int i = 0; i <= index; i++)
		{
			renderers[i].Draw(camera, layerMask);
		}
		index = 0;
	}

	public void Dispose()
	{
		foreach (Material mat in materials)
		{
			UnityEngine.Object.Destroy(mat);
		}
		materials.Clear();
	}

	private void CreateNewRenderer()
	{
		Material instanceMaterial = UnityEngine.Object.Instantiate(this.material);
		materials.Add(instanceMaterial);
		renderers.Add(new InstancedRenderer(instanceMaterial, mesh, useProperties));
	}
}
