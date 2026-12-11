using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Accumulates per-instance matrices, colors, and properties then submits them in a single DrawMeshInstanced call; a full buffer makes RegisterInstance return false so InstancedRendererPool can allocate another renderer.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class InstancedRenderer
{
	/// <summary>Maximum number of instances a single renderer can batch before RegisterInstance fails.</summary>
	public const int Population = 511;

	/// <summary>Cached shader property id for the per-instance _Color array.</summary>
	public static readonly int ColorShaderId;

	/// <summary>Cached shader property id for the optional per-instance _Properties array.</summary>
	public static readonly int PropertyShaderId;

	private readonly Material material;

	private readonly Mesh mesh;

	private readonly Matrix4x4[] matrices = new Matrix4x4[Population];

	private readonly Vector4[] colors = new Vector4[Population];

	private readonly Vector4[] properties = new Vector4[Population];

	/// <summary>Whether the extra _Properties vector is uploaded, allowing shaders to consume per-instance custom data.</summary>
	private readonly bool useProperties;

	private readonly MaterialPropertyBlock mpb;

	private int count;

	public InstancedRenderer(Material material, Mesh mesh, bool useProperties)
	{
		this.material = material;
		this.mesh = mesh;
		this.useProperties = useProperties;
		mpb = new MaterialPropertyBlock();
	}

	/// <summary>Stores one instance's transform, color, and optional property, returning false once the Population cap is reached.</summary>
	public bool RegisterInstance(Matrix4x4 matrix, Color color, Vector4 property = default(Vector4))
	{
		if (count < Population)
		{
			matrices[count] = matrix;
			colors[count] = color;
			properties[count] = property;
			count++;
			return true;
		}
		return false;
	}

	/// <summary>Uploads the accumulated arrays and draws them, then resets the instance count so the buffer can be reused next frame.</summary>
	public void Draw(Camera camera, LayerMask layerMask)
	{
		if (count > 0)
		{
			mpb.SetVectorArray(ColorShaderId, colors);
			if (useProperties)
			{
				mpb.SetVectorArray(PropertyShaderId, properties);
			}
			Graphics.DrawMeshInstanced(mesh, 0, material, matrices, count, mpb, ShadowCastingMode.Off, receiveShadows: false, layerMask, camera);
		}
		count = 0;
	}

	static InstancedRenderer()
	{
		ColorShaderId = Shader.PropertyToID("_Color");
		PropertyShaderId = Shader.PropertyToID("_Properties");
	}
}
