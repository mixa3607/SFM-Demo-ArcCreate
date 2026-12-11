using EmmySharp;
using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scene text controller that evaluates its position, rect, color, text and font channels onto a TMP_Text and RectTransform.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	[EmmyDoc("Controller for a text object")]
	[MoonSharpUserData]
	public class TextController : Controller, IPositionController, IController, IRectController, ITextController, IColorController
	{
		private string defaultText;
	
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
	
		private ValueChannel colorS;
	
		private ValueChannel colorV;
	
		private ValueChannel colorA;
	
		private ValueChannel rectW;
	
		private ValueChannel rectH;
	
		private ValueChannel anchorMinX;
	
		private ValueChannel anchorMinY;
	
		private ValueChannel anchorMaxX;
	
		private ValueChannel anchorMaxY;
	
		private ValueChannel pivotX;
	
		private ValueChannel pivotY;
	
		private TextChannel text;
	
		private ValueChannel fontSize;
	
		private ValueChannel lineSpacing;
	
		[SerializeField]
		private TMP_Text textComponent;
	
		[SerializeField]
		private RectTransform rectTransform;
	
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
	
		[MoonSharpHidden]
		public Color DefaultColor { get; private set; }
	
		[MoonSharpHidden]
		public float DefaultFontSize { get; private set; }
	
		[MoonSharpHidden]
		public float DefaultLineSpacing { get; private set; }
	
		[MoonSharpHidden]
		public TMP_FontAsset DefaultFontAsset { get; private set; }
	
		[MoonSharpHidden]
		public string DefaultFont { get; private set; }
	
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
	
		public TextChannel Text
		{
			get
			{
				return text;
			}
			set
			{
				text = value;
				EnableTextModule = true;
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
	
		public ValueChannel FontSize
		{
			get
			{
				return fontSize;
			}
			set
			{
				fontSize = value;
				EnableTextModule = true;
			}
		}
	
		public ValueChannel LineSpacing
		{
			get
			{
				return lineSpacing;
			}
			set
			{
				lineSpacing = value;
				EnableTextModule = true;
			}
		}
	
		public string CustomFont { get; set; }
	
		[MoonSharpHidden]
		public virtual string DefaultText => defaultText;
	
		[MoonSharpHidden]
		public TMP_Text TextComponent => textComponent;
	
		public bool EnablePositionModule { get; set; }
	
		public bool EnableRectModule { get; set; }
	
		public bool EnableTextModule { get; set; }
	
		public bool EnableColorModule { get; set; }
	
		[MoonSharpHidden]
		public override void SetupDefault()
		{
			DefaultColor = textComponent.color;
	
			Rect rect = rectTransform.rect;
			DefaultRectW = rect.width;
			rect = rectTransform.rect;
			DefaultRectH = rect.height;
	
			DefaultTranslation = rectTransform.anchoredPosition3D;
			DefaultRotation = rectTransform.localRotation;
			DefaultScale = rectTransform.localScale;
	
			DefaultAnchorMin = rectTransform.anchorMin;
			DefaultAnchorMax = rectTransform.anchorMax;
			DefaultPivot = rectTransform.pivot;
	
			defaultText = textComponent.text ?? string.Empty;
	
			DefaultFontSize = textComponent.fontSize;
			DefaultLineSpacing = textComponent.lineSpacing;
			DefaultFontAsset = textComponent.font;
			DefaultFont = textComponent.font.name;
		}
	
		[EmmyDoc("Creates a copy of this controller")]
		public TextController Copy()
		{
			GameObject copyObject = Object.Instantiate(gameObject, transform.parent);
			TextController component = copyObject.GetComponent<TextController>();
			component.IsPersistent = false;
	
			Controller[] children = GetComponentsInChildren<Controller>(includeInactive: true);
			Controller[] copyChildren = component.GetComponentsInChildren<Controller>(includeInactive: true);
			for (int i = 0; i < copyChildren.Length; i++)
			{
				Controller controller = copyChildren[i];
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
			textComponent.color = color;
		}
	
		[MoonSharpHidden]
		public void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			rectTransform.anchoredPosition3D = translation;
			rectTransform.localScale = scale;
			rectTransform.localRotation = rotation;
		}
	
		[MoonSharpHidden]
		public void UpdateRect(float width, float height, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
		{
			rectTransform.anchorMin = anchorMin;
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = pivot;
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
		}
	
		[MoonSharpHidden]
		public void UpdateProperties(float fontSize, float lineSpacing)
		{
			textComponent.lineSpacing = lineSpacing;
			textComponent.fontSize = fontSize;
		}
	
		[EmmyDoc("Change the font of this text object.")]
		public void SetFont(string font)
		{
			textComponent.font = Services.Scenecontrol.GetFont(font);
		}
	
		public void ApplyCustomFont(string font)
		{
			if (!string.IsNullOrEmpty(font))
			{
				SetFont(font);
			}
		}
	
		/// <summary>Applies the given character buffer slice to the text component without allocating a new string.</summary>
		[MoonSharpHidden]
		public void UpdateText(char[] characters, int start, int length)
		{
			textComponent.SetCharArray(characters, start, length);
		}
	}
	
}