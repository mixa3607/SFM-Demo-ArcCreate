using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scene controller that drives a UI Canvas's layer/sort/alpha, anchored transform, and rect anchors/pivot/size from scripting channels.</summary>
	[MoonSharpUserData]
	[EmmyDoc("Controller for a canvas")]
	[Sfm.Reconstruction(Model = "audit-verified/surgical-fix", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 1)]
	public class CanvasController : Controller, ILayerController, IController, IPositionController, IRectController
	{
		private StringChannel layer;
	
		private ValueChannel sort;
	
		private ValueChannel alpha;
	
		private ValueChannel translationX;
	
		private ValueChannel translationY;
	
		private ValueChannel translationZ;
	
		private ValueChannel rotationX;
	
		private ValueChannel rotationY;
	
		private ValueChannel rotationZ;
	
		private ValueChannel scaleX;
	
		private ValueChannel scaleY;
	
		private ValueChannel scaleZ;
	
		private ValueChannel rectW;
	
		private ValueChannel rectH;
	
		private ValueChannel anchorMinX;
	
		private ValueChannel anchorMinY;
	
		private ValueChannel anchorMaxY;
	
		private ValueChannel pivotX;
	
		private ValueChannel pivotY;
	
		private ValueChannel anchorMaxX;
	
		[SerializeField]
		private CanvasGroup canvasGroup;
	
		[SerializeField]
		private Canvas canvas;
	
		[SerializeField]
		private RectTransform rectTransform;
	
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
		public float DefaultRectW { get; private set; }
	
		[MoonSharpHidden]
		public float DefaultRectH { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultAnchorMin { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultAnchorMax { get; private set; }
	
		[MoonSharpHidden]
		public Vector2 DefaultPivot { get; private set; }
	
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
	
		public ValueChannel RectW
		{
			get
			{
				return rectW;
			}
			set
			{
				rectW = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel RectH
		{
			get
			{
				return rectH;
			}
			set
			{
				rectH = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMinX
		{
			get
			{
				return anchorMinX;
			}
			set
			{
				anchorMinX = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMinY
		{
			get
			{
				return anchorMinY;
			}
			set
			{
				anchorMinY = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMaxX
		{
			get
			{
				return anchorMaxX;
			}
			set
			{
				anchorMaxX = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel AnchorMaxY
		{
			get
			{
				return anchorMaxY;
			}
			set
			{
				anchorMaxY = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel PivotX
		{
			get
			{
				return pivotX;
			}
			set
			{
				pivotX = value;
				EnableRectModule = true;
			}
		}
	
		public ValueChannel PivotY
		{
			get
			{
				return pivotY;
			}
			set
			{
				pivotY = value;
				EnableRectModule = true;
			}
		}
	
		[MoonSharpHidden]
		public Canvas Canvas => canvas;
	
		[MoonSharpHidden]
		public RectTransform RectTransform => rectTransform;
	
		public bool EnableLayerModule { get; set; }
	
		public bool EnablePositionModule { get; set; }
	
		public bool EnableRectModule { get; set; }
	
		[MoonSharpHidden]
		public override void SetupDefault()
		{
			DefaultLayer = canvas.sortingLayerName;
			DefaultSort = canvas.sortingOrder;
			DefaultAlpha = canvasGroup.alpha;
			DefaultRectW = rectTransform.rect.width;
			DefaultRectH = rectTransform.rect.height;
			DefaultTranslation = rectTransform.anchoredPosition3D;
			DefaultRotation = rectTransform.localRotation;
			DefaultScale = rectTransform.localScale;
			DefaultAnchorMin = rectTransform.anchorMin;
			DefaultAnchorMax = rectTransform.anchorMax;
			DefaultPivot = rectTransform.pivot;
		}
	
		[EmmyDoc("Creates a copy of this controller")]
		public CanvasController Copy()
		{
			GameObject gameObject = Object.Instantiate(base.gameObject, transform.parent);
			CanvasController component = gameObject.GetComponent<CanvasController>();
			component.IsPersistent = false;
			Controller[] children = GetChildren();
			Controller[] children2 = component.GetChildren();
			if (children2.Length > 0)
			{
				int childIndex = 0;
				do
				{
					Controller controller = children2[childIndex];
					controller.IsPersistent = false;
					controller.Start();
					controller.CopyAllChannelsFrom(children[childIndex]);
					childIndex++;
				}
				while (childIndex < children2.Length);
			}
			component.Start();
			component.CopyAllChannelsFrom(this);
			Services.Scenecontrol.AddReferencedController(component);
			return component;
		}
	
		[MoonSharpHidden]
		public void UpdateLayer(string layer, int sort, float alpha)
		{
			canvas.sortingLayerName = layer;
			canvas.sortingOrder = sort;
			canvasGroup.alpha = alpha;
		}
	
		[MoonSharpHidden]
		public void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			rectTransform.anchoredPosition3D = translation;
			rectTransform.localScale = scale;
			rectTransform.localRotation = rotation;
		}
	
		/// <summary>Applies anchor/pivot values and sets the rect size along each axis, overriding offsets.</summary>
		[MoonSharpHidden]
		public virtual void UpdateRect(float width, float height, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
		{
			rectTransform.anchorMin = anchorMin;
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = pivot;
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
		}
	}
	
}