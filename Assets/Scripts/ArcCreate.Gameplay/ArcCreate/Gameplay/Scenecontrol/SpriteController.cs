using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontroller that drives a SpriteRenderer's transform, sorting layer, tint, and texture offset/scale from Lua-exposed ValueChannels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Controller for a sprite")]
	[MoonSharpUserData]
	public class SpriteController : Controller, IPositionController, IController, ILayerController, ITextureController, IColorController
	{
		/// <summary>Cached shader property id for _Modify, a Vector4 packing texture offset (xy) and texture scale (zw).</summary>
		private static readonly int TextureModifyShaderId = Shader.PropertyToID("_Modify");
	
		/// <summary>Reused MaterialPropertyBlock so per-frame texture updates avoid allocating a new block.</summary>
		private MaterialPropertyBlock mpb;
	
		private ValueChannel translationX;
	
		private ValueChannel translationY;
	
		private ValueChannel translationZ;
	
		private ValueChannel rotationX;
	
		private ValueChannel rotationY;
	
		private ValueChannel rotationZ;
	
		private ValueChannel scaleX;
	
		private ValueChannel scaleY;
	
		private ValueChannel scaleZ;
	
		private StringChannel layer;
	
		private ValueChannel sort;
	
		private ValueChannel alpha;
	
		private ValueChannel colorR;
	
		private ValueChannel colorG;
	
		private ValueChannel colorB;
	
		private ValueChannel colorH;
	
		private ValueChannel colorS;
	
		private ValueChannel colorV;
	
		private ValueChannel colorA;
	
		private ValueChannel textureOffsetX;
	
		private ValueChannel textureOffsetY;
	
		private ValueChannel textureScaleX;
	
		private ValueChannel textureScaleY;
	
		[SerializeField]
		private SpriteRenderer spriteRenderer;
	
		[MoonSharpHidden]
		public Vector3 DefaultTranslation { get; private set; }
	
		[MoonSharpHidden]
		public Quaternion DefaultRotation { get; private set; }
	
		[MoonSharpHidden]
		public Vector3 DefaultScale { get; private set; }
	
		[MoonSharpHidden]
		public string DefaultLayer { get; private set; }
	
		[MoonSharpHidden]
		public int DefaultSort { get; private set; }
	
		[MoonSharpHidden]
		public float DefaultAlpha { get; private set; }
	
		[MoonSharpHidden]
		public Color DefaultColor { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultTextureOffset { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultTextureScale { get; private set; }
	
		public ValueChannel TranslationX
		{
			get
			{
				return translationX;
			}
			set
			{
				translationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationY
		{
			get
			{
				return translationY;
			}
			set
			{
				translationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationZ
		{
			get
			{
				return translationZ;
			}
			set
			{
				translationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationX
		{
			get
			{
				return rotationX;
			}
			set
			{
				rotationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationY
		{
			get
			{
				return rotationY;
			}
			set
			{
				rotationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationZ
		{
			get
			{
				return rotationZ;
			}
			set
			{
				rotationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleX
		{
			get
			{
				return scaleX;
			}
			set
			{
				scaleX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleY
		{
			get
			{
				return scaleY;
			}
			set
			{
				scaleY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleZ
		{
			get
			{
				return scaleZ;
			}
			set
			{
				scaleZ = value;
				EnablePositionModule = true;
			}
		}
	
		public StringChannel Layer
		{
			get
			{
				return layer;
			}
			set
			{
				layer = value;
				EnableLayerModule = true;
			}
		}
	
		public ValueChannel Sort
		{
			get
			{
				return sort;
			}
			set
			{
				sort = value;
				EnableLayerModule = true;
			}
		}
	
		public ValueChannel Alpha
		{
			get
			{
				return alpha;
			}
			set
			{
				alpha = value;
				EnableLayerModule = true;
			}
		}
	
		public ValueChannel ColorR
		{
			get
			{
				return colorR;
			}
			set
			{
				colorR = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorG
		{
			get
			{
				return colorG;
			}
			set
			{
				colorG = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorB
		{
			get
			{
				return colorB;
			}
			set
			{
				colorB = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorH
		{
			get
			{
				return colorH;
			}
			set
			{
				colorH = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorS
		{
			get
			{
				return colorS;
			}
			set
			{
				colorS = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorV
		{
			get
			{
				return colorV;
			}
			set
			{
				colorV = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorA
		{
			get
			{
				return colorA;
			}
			set
			{
				colorA = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel TextureOffsetX
		{
			get
			{
				return textureOffsetX;
			}
			set
			{
				textureOffsetX = value;
				EnableTextureModule = true;
			}
		}
	
		public ValueChannel TextureOffsetY
		{
			get
			{
				return textureOffsetY;
			}
			set
			{
				textureOffsetY = value;
				EnableTextureModule = true;
			}
		}
	
		public ValueChannel TextureScaleX
		{
			get
			{
				return textureScaleX;
			}
			set
			{
				textureScaleX = value;
				EnableTextureModule = true;
			}
		}
	
		public ValueChannel TextureScaleY
		{
			get
			{
				return textureScaleY;
			}
			set
			{
				textureScaleY = value;
				EnableTextureModule = true;
			}
		}
	
		[MoonSharpHidden]
		public SpriteRenderer SpriteRenderer => spriteRenderer;
	
		public bool EnablePositionModule { get; set; }
	
		public bool EnableLayerModule { get; set; }
	
		public bool EnableTextureModule { get; set; }
	
		public bool EnableColorModule { get; set; }
	
		/// <summary>Captures the renderer and transform's initial state as the reset defaults, reading the current _Modify vector for texture offset/scale.</summary>
		[MoonSharpHidden]
		public override void SetupDefault()
		{
			DefaultColor = spriteRenderer.color;
			DefaultTranslation = transform.localPosition;
			DefaultRotation = transform.localRotation;
			DefaultScale = transform.localScale;
			DefaultLayer = spriteRenderer.sortingLayerName;
			DefaultSort = spriteRenderer.sortingOrder;
			DefaultAlpha = spriteRenderer.color.a;
			Vector4 textureModify = spriteRenderer.material.GetVector(TextureModifyShaderId);
			DefaultTextureOffset = textureModify;
			DefaultTextureScale = new Vector2(textureModify.z, textureModify.w);
			if (mpb == null)
			{
				mpb = new MaterialPropertyBlock();
			}
		}
	
		/// <summary>Instantiates a non-persistent duplicate with a copied material, copies channel state to and from child controllers, and registers the clone with the scenecontrol service.</summary>
		[EmmyDoc("Creates a copy of this controller")]
		public virtual SpriteController Copy()
		{
			GameObject original = base.gameObject;
			Transform parent = base.transform.parent;
			GameObject instance = Object.Instantiate(original, parent);
			SpriteController component = instance.GetComponent<SpriteController>();
			SpriteRenderer renderer = component.spriteRenderer;
			renderer.sharedMaterial = Object.Instantiate(renderer.material);
			component.IsPersistent = false;
			component.SerializedType = SerializedType;
			if (SerializedType[0] != '$')
			{
				component.SerializedType = "$" + component.SerializedType;
			}
			Controller[] children = GetComponentsInChildren<Controller>(includeInactive: true);
			Controller[] copiedChildren = component.GetComponentsInChildren<Controller>(includeInactive: true);
			for (int i = 0; i < copiedChildren.Length; i++)
			{
				Controller child = copiedChildren[i];
				child.IsPersistent = false;
				child.Start();
				child.CopyAllChannelsFrom(children[i]);
			}
			component.Start();
			component.CopyAllChannelsFrom(this);
			Services.Scenecontrol.AddReferencedController(component);
			return component;
		}
	
		[MoonSharpHidden]
		public virtual void UpdateColor(Color color)
		{
			spriteRenderer.color = color;
		}
	
		[MoonSharpHidden]
		public void UpdateLayer(string layer, int sort = 0, float alpha = 255f)
		{
			spriteRenderer.sortingLayerName = layer;
			spriteRenderer.sortingOrder = sort;
		}
	
		[MoonSharpHidden]
		public void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			transform.localScale = scale;
			transform.localRotation = rotation;
			transform.localPosition = translation;
		}
	
		[MoonSharpHidden]
		public void UpdateTexture(Vector2 offset, Vector2 scale)
		{
			if (mpb == null)
			{
				mpb = new MaterialPropertyBlock();
			}
			spriteRenderer.GetPropertyBlock(mpb);
			mpb.SetVector(TextureModifyShaderId, new Vector4(offset.x, offset.y, scale.x, scale.y));
			spriteRenderer.SetPropertyBlock(mpb);
		}
	}
	
}