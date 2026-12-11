using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Image scenecontrol controller that drives a UI Image's color and its RectTransform translation, rotation, scale, size, anchors, and pivot from ValueChannels.</summary>
	[MoonSharpUserData]
	[EmmyDoc("Controller for an image")]
	[Sfm.Reconstruction(Model = "audit-verified/surgical-fix", Run = "2026-12-11T18-27-31-730Z-dee4cf74", Notes = 1)]
	public class ImageController : Controller, IPositionController, IController, IColorController, IRectController
	{
		private ValueChannel translationX;
	
		private ValueChannel translationY;
	
		private ValueChannel translationZ;
	
		private ValueChannel rotationX;
	
		private ValueChannel rotationY;
	
		private ValueChannel rotationZ;
	
		private ValueChannel scaleX;
	
		private ValueChannel scaleY;
	
		private ValueChannel scaleZ;
	
		private ValueChannel colorR;
	
		private ValueChannel colorG;
	
		private ValueChannel colorB;
	
		private ValueChannel colorH;
	
		private ValueChannel colorV;
	
		private ValueChannel colorA;
	
		private ValueChannel colorS;
	
		private ValueChannel rectW;
	
		private ValueChannel rectH;
	
		private ValueChannel anchorMinX;
	
		private ValueChannel anchorMinY;
	
		private ValueChannel anchorMaxX;
	
		private ValueChannel anchorMaxY;
	
		private ValueChannel pivotX;
	
		private ValueChannel pivotY;
	
		[SerializeField]
		private RectTransform rectTransform;
	
		[SerializeField]
		private Image image;
	
		[MoonSharpHidden]
		public Color DefaultColor { get; set; }
	
		[MoonSharpHidden]
		public Vector3 DefaultTranslation { get; private set; }
	
		[MoonSharpHidden]
		public Quaternion DefaultRotation { get; private set; }
	
		[MoonSharpHidden]
		public Vector3 DefaultScale { get; private set; }
	
		[MoonSharpHidden]
		public float DefaultRectW { get; private set; }
	
		[MoonSharpHidden]
		public float DefaultRectH { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultAnchorMin { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultAnchorMax { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultPivot { get; private set; }
	
		public ValueChannel TranslationX
		{
			get => translationX;
			set
			{
				translationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationY
		{
			get => translationY;
			set
			{
				translationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationZ
		{
			get => translationZ;
			set
			{
				translationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationX
		{
			get => rotationX;
			set
			{
				rotationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationY
		{
			get => rotationY;
			set
			{
				rotationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationZ
		{
			get => rotationZ;
			set
			{
				rotationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleX
		{
			get => scaleX;
			set
			{
				scaleX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleY
		{
			get => scaleY;
			set
			{
				scaleY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleZ
		{
			get => scaleZ;
			set
			{
				scaleZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ColorR
		{
			get => colorR;
			set
			{
				colorR = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorG
		{
			get => colorG;
			set
			{
				colorG = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorB
		{
			get => colorB;
			set
			{
				colorB = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorH
		{
			get => colorH;
			set
			{
				colorH = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorS
		{
			get => colorS;
			set
			{
				colorS = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorV
		{
			get => colorV;
			set
			{
				colorV = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorA
		{
			get => colorA;
			set
			{
				colorA = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel RectW
		{
			get => rectW;
			set
			{
				rectW = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel RectH
		{
			get => rectH;
			set
			{
				rectH = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMinX
		{
			get => anchorMinX;
			set
			{
				anchorMinX = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMinY
		{
			get => anchorMinY;
			set
			{
				anchorMinY = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMaxX
		{
			get => anchorMaxX;
			set
			{
				anchorMaxX = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMaxY
		{
			get => anchorMaxY;
			set
			{
				anchorMaxY = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel PivotX
		{
			get => pivotX;
			set
			{
				pivotX = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel PivotY
		{
			get => pivotY;
			set
			{
				pivotY = value;
				EnableRectModule = true;
			}
		}
	
		[MoonSharpHidden]
		public Image Image => image;
	
		/// <summary>Enables the position/rotation/scale module; set automatically when any translation, rotation, or scale channel is assigned.</summary>
		public bool EnablePositionModule { get; set; }
	
		/// <summary>Enables the color module; set automatically when any RGB, HSV, or alpha channel is assigned.</summary>
		public bool EnableColorModule { get; set; }
	
		/// <summary>Enables the rect module; set automatically when any size, anchor, or pivot channel is assigned.</summary>
		public bool EnableRectModule { get; set; }
	
		/// <summary>Captures the current image color and RectTransform state as the defaults that channels fall back to.</summary>
		[MoonSharpHidden]
		public override void SetupDefault()
		{
			DefaultColor = image.color;
			DefaultRectW = rectTransform.rect.width;
			DefaultRectH = rectTransform.rect.height;
			DefaultTranslation = rectTransform.anchoredPosition3D;
			DefaultRotation = rectTransform.localRotation;
			DefaultScale = rectTransform.localScale;
			DefaultAnchorMin = rectTransform.anchorMin;
			DefaultAnchorMax = rectTransform.anchorMax;
			DefaultPivot = rectTransform.pivot;
		}
	
		/// <summary>Instantiates a non-persistent clone under the same parent and copies channel state from this controller and its children, registering the clone with the scenecontrol service.</summary>
		[EmmyDoc("Creates a copy of this controller")]
		public ImageController Copy()
		{
			GameObject clone = Object.Instantiate(base.gameObject, transform.parent);
			ImageController component = clone.GetComponent<ImageController>();
			Image clonedImage = component.image;
			clonedImage.material = Object.Instantiate(clonedImage.material);
			component.IsPersistent = false;
			Controller[] children = GetChildren();
			Controller[] children2 = component.GetChildren();
			for (int i = 0; i < children2.Length; i++)
			{
				Controller controller = children2[i];
				controller.IsPersistent = false;
				controller.Start();
				controller.CopyAllChannelsFrom(children[i]);
			}
			component.Start();
			component.CopyAllChannelsFrom(this);
			Services.Scenecontrol.AddReferencedController(component);
			return component;
		}
	
		[MoonSharpHidden]
		public void UpdateColor(Color color)
		{
			image.color = color;
		}
	
		[MoonSharpHidden]
		public virtual void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			rectTransform.anchoredPosition3D = translation;
			rectTransform.localScale = scale;
			rectTransform.localRotation = rotation;
		}
	
		[MoonSharpHidden]
		public void UpdateRect(float rectWidth, float rectHeight, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
		{
			rectTransform.anchorMin = anchorMin;
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = pivot;
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rectWidth);
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rectHeight);
		}
	
		public ImageController()
		{
			DefaultTranslation = Vector3.zero;
			DefaultRotation = Quaternion.identity;
			DefaultScale = Vector3.one;
		}
	}
	
}