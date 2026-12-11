using System;
using System.Collections.Generic;
using ArcCreate.Utility.Lua;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Base scenecontroller component that samples each enabled module's channels at chart timing and applies them via the module interfaces (position, color, layer, text, note group, camera, rect, texture, track).</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	[MoonSharpUserData]
	public abstract class Controller : MonoBehaviour, ISerializableUnit, IController, ISceneController
	{
		/// <summary>When false, CleanController destroys the GameObject; when true the controller is merely reset back to its defaults.</summary>
		[SerializeField]
		private bool isPersistent = true;
	
		private Controller customParent;
	
		private bool defaultActive;
	
		public ValueChannel Active { get; set; }
	
		public bool DefaultActive => defaultActive;
	
		public bool Initialized { get; private set; }
	
		public string SerializedType { get; set; }
	
		public XYZ WorldTranslation => new XYZ(transform.position);
	
		public XYZ WorldRotation => new XYZ(transform.rotation.eulerAngles);
	
		public XYZ WorldScale => new XYZ(transform.lossyScale);
	
		public bool IsPersistent
		{
			get
			{
				return isPersistent;
			}
			set
			{
				isPersistent = value;
			}
		}
	
		[MoonSharpHidden]
		public void Start()
		{
			if (!Initialized)
			{
				Initialized = true;
				defaultActive = gameObject.activeSelf;
				SetupDefault();
				Reset();
			}
		}
	
		public Controller[] GetChildren()
		{
			return GetComponentsInChildren<Controller>(includeInactive: true);
		}
	
		[MoonSharpHidden]
		public void CleanController()
		{
			if (!isPersistent)
			{
				Destroy(gameObject);
			}
			else
			{
				Reset();
			}
		}
	
		[MoonSharpHidden]
		public virtual void SetupDefault()
		{
		}
	
		public void SetParent(Controller controller)
		{
			if (isPersistent)
			{
				throw new Exception("Cannot change parent of a persistent controller");
			}
	
			transform.SetParent(controller.transform);
			customParent = controller;
	
			if ((object)this is CanvasController canvasController)
			{
				canvasController.Canvas.overrideSorting = true;
			}
		}
	
		public void CopyAllChannelsFrom(Controller controller)
		{
			if (this is IPositionController positionController
				&& controller is IPositionController sourcePositionController)
			{
				positionController.TranslationX = sourcePositionController.TranslationX;
				positionController.TranslationY = sourcePositionController.TranslationY;
				positionController.TranslationZ = sourcePositionController.TranslationZ;
				positionController.RotationX = sourcePositionController.RotationX;
				positionController.RotationY = sourcePositionController.RotationY;
				positionController.RotationZ = sourcePositionController.RotationZ;
				positionController.ScaleX = sourcePositionController.ScaleX;
				positionController.ScaleY = sourcePositionController.ScaleY;
				positionController.ScaleZ = sourcePositionController.ScaleZ;
				positionController.EnablePositionModule = sourcePositionController.EnablePositionModule;
			}
	
			if (this is IColorController colorController
				&& controller is IColorController sourceColorController)
			{
				colorController.ColorR = sourceColorController.ColorR;
				colorController.ColorG = sourceColorController.ColorG;
				colorController.ColorB = sourceColorController.ColorB;
				colorController.ColorA = sourceColorController.ColorA;
				colorController.ColorH = sourceColorController.ColorH;
				colorController.ColorS = sourceColorController.ColorS;
				colorController.ColorV = sourceColorController.ColorV;
				colorController.EnableColorModule = sourceColorController.EnableColorModule;
			}
	
			if (this is ILayerController layerController
				&& controller is ILayerController sourceLayerController)
			{
				layerController.Layer = sourceLayerController.Layer;
				layerController.Sort = sourceLayerController.Sort;
				layerController.Alpha = sourceLayerController.Alpha;
				layerController.EnableLayerModule = sourceLayerController.EnableLayerModule;
			}
	
			if (this is ITextController textController
				&& controller is ITextController sourceTextController)
			{
				textController.FontSize = sourceTextController.FontSize;
				textController.LineSpacing = sourceTextController.LineSpacing;
				textController.Text = sourceTextController.Text;
				textController.EnableTextModule = sourceTextController.EnableTextModule;
			}
	
			if (this is INoteGroupController noteGroupController
				&& controller is INoteGroupController sourceNoteGroupController)
			{
				noteGroupController.AngleX = sourceNoteGroupController.AngleX;
				noteGroupController.AngleY = sourceNoteGroupController.AngleY;
				noteGroupController.RotationIndividualX = sourceNoteGroupController.RotationIndividualX;
				noteGroupController.RotationIndividualY = sourceNoteGroupController.RotationIndividualY;
				noteGroupController.RotationIndividualZ = sourceNoteGroupController.RotationIndividualZ;
				noteGroupController.ScaleIndividualX = sourceNoteGroupController.ScaleIndividualX;
				noteGroupController.ScaleIndividualY = sourceNoteGroupController.ScaleIndividualY;
				noteGroupController.ScaleIndividualZ = sourceNoteGroupController.ScaleIndividualZ;
				noteGroupController.DropRate = sourceNoteGroupController.DropRate;
				noteGroupController.JudgeOffsetX = sourceNoteGroupController.JudgeOffsetX;
				noteGroupController.JudgeOffsetY = sourceNoteGroupController.JudgeOffsetY;
				noteGroupController.JudgeOffsetZ = sourceNoteGroupController.JudgeOffsetZ;
				noteGroupController.JudgeSizeX = sourceNoteGroupController.JudgeSizeX;
				noteGroupController.JudgeSizeY = sourceNoteGroupController.JudgeSizeY;
				noteGroupController.EnableNoteGroupModule = sourceNoteGroupController.EnableNoteGroupModule;
			}
	
			if (this is ICameraController cameraController
				&& controller is ICameraController sourceCameraController)
			{
				cameraController.FieldOfView = sourceCameraController.FieldOfView;
				cameraController.TiltFactor = sourceCameraController.TiltFactor;
				cameraController.EnableCameraModule = sourceCameraController.EnableCameraModule;
			}
	
			if (this is IRectController rectController
				&& controller is IRectController sourceRectController)
			{
				rectController.RectW = sourceRectController.RectW;
				rectController.RectH = sourceRectController.RectH;
				rectController.AnchorMinX = sourceRectController.AnchorMinX;
				rectController.AnchorMinY = sourceRectController.AnchorMinY;
				rectController.AnchorMaxX = sourceRectController.AnchorMaxX;
				rectController.AnchorMaxY = sourceRectController.AnchorMaxY;
				rectController.PivotX = sourceRectController.PivotX;
				rectController.PivotY = sourceRectController.PivotY;
				rectController.EnableRectModule = sourceRectController.EnableRectModule;
			}
	
			if (this is ITextureController textureController
				&& controller is ITextureController sourceTextureController)
			{
				textureController.TextureOffsetX = sourceTextureController.TextureOffsetX;
				textureController.TextureOffsetY = sourceTextureController.TextureOffsetY;
				textureController.TextureScaleX = sourceTextureController.TextureScaleX;
				textureController.TextureScaleY = sourceTextureController.TextureScaleY;
				textureController.EnableTextureModule = sourceTextureController.EnableTextureModule;
			}
	
			if (this is ITrackController trackController
				&& controller is ITrackController sourceTrackController)
			{
				trackController.EdgeLAlpha = sourceTrackController.EdgeLAlpha;
				trackController.EdgeRAlpha = sourceTrackController.EdgeRAlpha;
				trackController.Lane1Alpha = sourceTrackController.Lane1Alpha;
				trackController.Lane2Alpha = sourceTrackController.Lane2Alpha;
				trackController.Lane3Alpha = sourceTrackController.Lane3Alpha;
				trackController.Lane4Alpha = sourceTrackController.Lane4Alpha;
				trackController.EnableTrackModule = sourceTrackController.EnableTrackModule;
			}
		}
	
		/// <summary>Invoked per frame by the scenecontrol service to evaluate all module channels at the given chart timing and push the results to the controller's modules.</summary>
		[MoonSharpHidden]
		public virtual void UpdateController(int timing)
		{
			SetActive(Active.ValueAt(timing) >= 0.5f);
	
			if (!gameObject.activeInHierarchy)
			{
				return;
			}
	
			if (this is IPositionController positionController && positionController.EnablePositionModule)
			{
				_ = positionController.DefaultTranslation;
				_ = positionController.DefaultRotation.eulerAngles;
				_ = positionController.DefaultScale;
	
				float translationX = positionController.TranslationX.ValueAt(timing);
				float translationY = positionController.TranslationY.ValueAt(timing);
				float translationZ = positionController.TranslationZ.ValueAt(timing);
				float rotationX = positionController.RotationX.ValueAt(timing);
				float rotationY = positionController.RotationY.ValueAt(timing);
				float rotationZ = positionController.RotationZ.ValueAt(timing);
				float scaleX = positionController.ScaleX.ValueAt(timing);
				float scaleY = positionController.ScaleY.ValueAt(timing);
				float scaleZ = positionController.ScaleZ.ValueAt(timing);
	
				Quaternion rotation = Quaternion.Euler(new Vector3(rotationX, rotationY, rotationZ));
				positionController.UpdatePosition(
					new Vector3(translationX, translationY, translationZ),
					rotation,
					new Vector3(scaleX, scaleY, scaleZ));
			}
	
			if (this is IColorController colorController && colorController.EnableColorModule)
			{
				RGBA rgba = new RGBA(colorController.DefaultColor);
				float hueOffset = colorController.ColorH.ValueAt(timing);
				float saturationOffset = colorController.ColorS.ValueAt(timing);
				float valueOffset = colorController.ColorV.ValueAt(timing);
	
				rgba.R = colorController.ColorR.ValueAt(timing);
				rgba.G = colorController.ColorG.ValueAt(timing);
				rgba.B = colorController.ColorB.ValueAt(timing);
				rgba.A = colorController.ColorA.ValueAt(timing);
	
				HSVA hsva = ArcCreate.Utility.Lua.Convert.RGBAToHSVA(rgba);
				hueOffset = (hueOffset + hsva.H) % 360f;
				saturationOffset += hsva.S;
				if (saturationOffset < 0f)
				{
					saturationOffset = 0f;
				}
				else if (saturationOffset > 1f)
				{
					saturationOffset = 1f;
				}
	
				valueOffset += hsva.V;
				if (valueOffset < 0f)
				{
					valueOffset = 0f;
				}
				else if (valueOffset > 1f)
				{
					valueOffset = 1f;
				}
	
				RGBA result = ArcCreate.Utility.Lua.Convert.HSVAToRGBA(new HSVA(hueOffset, saturationOffset, valueOffset, hsva.A));
				colorController.UpdateColor(result.ToColor());
			}
	
			if (this is ILayerController layerController && layerController.EnableLayerModule)
			{
				_ = layerController.DefaultLayer;
				_ = layerController.DefaultSort;
				_ = layerController.DefaultAlpha;
	
				string layer = layerController.Layer.ValueAt(timing);
				float sortValue = layerController.Sort.ValueAt(timing);
				float alpha = layerController.Alpha.ValueAt(timing);
	
				layerController.UpdateLayer(layer, (int)sortValue, alpha / 255f);
			}
	
			if (this is ITextController textController && textController.EnableTextModule)
			{
				_ = textController.DefaultLineSpacing;
				_ = textController.DefaultFontSize;
	
				float fontSize = textController.FontSize.ValueAt(timing);
				float lineSpacing = textController.LineSpacing.ValueAt(timing);
				char[] textBuffer = textController.Text.ValueAt(timing, out int length, out bool changed);
	
				textController.UpdateProperties(fontSize, lineSpacing);
	
				if (changed)
				{
					textController.UpdateText(textBuffer, 0, length);
				}
			}
	
			if (this is INoteGroupController noteGroupController && noteGroupController.EnableNoteGroupModule)
			{
				float rotationIndividualX = noteGroupController.RotationIndividualX.ValueAt(timing);
				float rotationIndividualY = noteGroupController.RotationIndividualY.ValueAt(timing);
				float rotationIndividualZ = noteGroupController.RotationIndividualZ.ValueAt(timing);
				float scaleIndividualX = noteGroupController.ScaleIndividualX.ValueAt(timing);
				float scaleIndividualY = noteGroupController.ScaleIndividualY.ValueAt(timing);
				float scaleIndividualZ = noteGroupController.ScaleIndividualZ.ValueAt(timing);
				float angleX = noteGroupController.AngleX.ValueAt(timing);
				float angleY = noteGroupController.AngleY.ValueAt(timing);
				float judgeSizeX = noteGroupController.JudgeSizeX.ValueAt(timing);
				float judgeSizeY = noteGroupController.JudgeSizeY.ValueAt(timing);
				float judgeOffsetX = noteGroupController.JudgeOffsetX.ValueAt(timing);
				float judgeOffsetY = noteGroupController.JudgeOffsetY.ValueAt(timing);
				float judgeOffsetZ = noteGroupController.JudgeOffsetZ.ValueAt(timing);
	
				Quaternion rotation = Quaternion.Euler(
					new Vector3(rotationIndividualX, rotationIndividualY, rotationIndividualZ));
				noteGroupController.UpdateNoteGroup(
					rotation,
					new Vector3(scaleIndividualX, scaleIndividualY, scaleIndividualZ),
					new Vector2(angleX, angleY),
					new Vector2(judgeSizeX, judgeSizeY),
					new Vector3(judgeOffsetX, judgeOffsetY, judgeOffsetZ));
			}
	
			if (this is INoteGroupController dropRateController && dropRateController.EnableDropRateModule)
			{
				dropRateController.UpdateDropRate(dropRateController.DropRate.ValueAt(timing));
			}
	
			if (this is ICameraController cameraController && cameraController.EnableCameraModule)
			{
				_ = cameraController.DefaultFieldOfView;
	
				float fieldOfView = cameraController.FieldOfView.ValueAt(timing);
				float tiltFactor = cameraController.TiltFactor.ValueAt(timing);
	
				cameraController.UpdateCamera(fieldOfView, tiltFactor);
			}
	
			if (this is IRectController rectController && rectController.EnableRectModule)
			{
				_ = rectController.DefaultRectW;
				_ = rectController.DefaultRectH;
				_ = rectController.DefaultAnchorMin;
				_ = rectController.DefaultAnchorMax;
				_ = rectController.DefaultPivot;
	
				float rectWidth = rectController.RectW.ValueAt(timing);
				float rectHeight = rectController.RectH.ValueAt(timing);
				float anchorMinX = rectController.AnchorMinX.ValueAt(timing);
				float anchorMinY = rectController.AnchorMinY.ValueAt(timing);
				float anchorMaxX = rectController.AnchorMaxX.ValueAt(timing);
				float anchorMaxY = rectController.AnchorMaxY.ValueAt(timing);
				float pivotX = rectController.PivotX.ValueAt(timing);
				float pivotY = rectController.PivotY.ValueAt(timing);
	
				rectController.UpdateRect(
					rectWidth,
					rectHeight,
					new Vector2(anchorMinX, anchorMinY),
					new Vector2(anchorMaxX, anchorMaxY),
					new Vector2(pivotX, pivotY));
			}
	
			if (this is ITextureController textureController && textureController.EnableTextureModule)
			{
				_ = textureController.DefaultTextureOffset;
				_ = textureController.DefaultTextureScale;
	
				float offsetX = textureController.TextureOffsetX.ValueAt(timing);
				float offsetY = textureController.TextureOffsetY.ValueAt(timing);
				float scaleX = textureController.TextureScaleX.ValueAt(timing);
				float scaleY = textureController.TextureScaleY.ValueAt(timing);
	
				textureController.UpdateTexture(
					new Vector2(offsetX, offsetY),
					new Vector2(scaleX, scaleY));
			}
	
			if (this is ITrackController trackController && trackController.EnableTrackModule)
			{
				float edgeL = trackController.EdgeLAlpha.ValueAt(timing) / 255f;
				float edgeR = trackController.EdgeRAlpha.ValueAt(timing) / 255f;
				float lane1 = trackController.Lane1Alpha.ValueAt(timing) / 255f;
				float lane2 = trackController.Lane2Alpha.ValueAt(timing) / 255f;
				float lane3 = trackController.Lane3Alpha.ValueAt(timing) / 255f;
				float lane4 = trackController.Lane4Alpha.ValueAt(timing) / 255f;
	
				trackController.UpdateLane(edgeL, edgeR, lane1, lane2, lane3, lane4);
			}
		}
	
		[MoonSharpHidden]
		public virtual void Reset()
		{
			Active = new ConstantChannel(defaultActive ? 1f : 0f);
			SetActive(defaultActive);
	
			if (this is IPositionController positionController)
			{
				Vector3 defaultTranslation = positionController.DefaultTranslation;
				Quaternion defaultRotation = positionController.DefaultRotation;
				Vector3 defaultScale = positionController.DefaultScale;
	
				positionController.UpdatePosition(defaultTranslation, defaultRotation, defaultScale);
	
				positionController.TranslationX = new ConstantChannel(positionController.DefaultTranslation.x);
				positionController.TranslationY = new ConstantChannel(positionController.DefaultTranslation.y);
				positionController.TranslationZ = new ConstantChannel(positionController.DefaultTranslation.z);
				positionController.RotationX = new ConstantChannel(positionController.DefaultRotation.eulerAngles.x);
				positionController.RotationY = new ConstantChannel(positionController.DefaultRotation.eulerAngles.y);
				positionController.RotationZ = new ConstantChannel(positionController.DefaultRotation.eulerAngles.z);
				positionController.ScaleX = new ConstantChannel(positionController.DefaultScale.x);
				positionController.ScaleY = new ConstantChannel(positionController.DefaultScale.y);
				positionController.ScaleZ = new ConstantChannel(positionController.DefaultScale.z);
				positionController.EnablePositionModule = false;
			}
	
			if (this is IColorController colorController)
			{
				colorController.UpdateColor(colorController.DefaultColor);
				colorController.ColorR = new ConstantChannel(colorController.DefaultColor.r * 255f);
				colorController.ColorG = new ConstantChannel(colorController.DefaultColor.g * 255f);
				colorController.ColorB = new ConstantChannel(colorController.DefaultColor.b * 255f);
				colorController.ColorA = new ConstantChannel(colorController.DefaultColor.a * 255f);
				colorController.ColorH = new ConstantChannel(0f);
				colorController.ColorS = new ConstantChannel(0f);
				colorController.ColorV = new ConstantChannel(0f);
				colorController.EnableColorModule = false;
			}
	
			if (this is ILayerController layerController)
			{
				layerController.UpdateLayer(layerController.DefaultLayer, layerController.DefaultSort, layerController.DefaultAlpha);
				layerController.Layer = StringChannelBuilder.Constant(layerController.DefaultLayer);
				layerController.Sort = new ConstantChannel(layerController.DefaultSort);
				layerController.Alpha = new ConstantChannel(layerController.DefaultAlpha * 255f);
				layerController.EnableLayerModule = false;
			}
	
			if (this is ITextController textController)
			{
				textController.UpdateProperties(textController.DefaultFontSize, textController.DefaultLineSpacing);
				textController.FontSize = new ConstantChannel(textController.DefaultFontSize);
				textController.LineSpacing = new ConstantChannel(textController.DefaultLineSpacing);
				textController.Text = TextChannelBuilder.Constant(textController.DefaultText);
				textController.ApplyCustomFont(textController.DefaultFont);
				textController.CustomFont = null;
	
				char[] defaultText = textController.DefaultText.ToCharArray();
				textController.UpdateText(defaultText, 0, defaultText.Length);
				textController.EnableTextModule = false;
			}
	
			if (this is INoteGroupController noteGroupController)
			{
				noteGroupController.UpdateNoteGroup(
					Quaternion.identity,
					Vector3.one,
					Vector2.zero,
					Vector2.one,
					Vector3.zero);
	
				noteGroupController.AngleX = new ConstantChannel(0f);
				noteGroupController.AngleY = new ConstantChannel(0f);
				noteGroupController.RotationIndividualX = new ConstantChannel(0f);
				noteGroupController.RotationIndividualY = new ConstantChannel(0f);
				noteGroupController.RotationIndividualZ = new ConstantChannel(0f);
				noteGroupController.ScaleIndividualX = new ConstantChannel(1f);
				noteGroupController.ScaleIndividualY = new ConstantChannel(1f);
				noteGroupController.ScaleIndividualZ = new ConstantChannel(1f);
				noteGroupController.DropRate = new ConstantChannel(0f);
				noteGroupController.JudgeSizeX = new ConstantChannel(1f);
				noteGroupController.JudgeSizeY = new ConstantChannel(1f);
				noteGroupController.JudgeOffsetX = new ConstantChannel(0f);
				noteGroupController.JudgeOffsetY = new ConstantChannel(0f);
				noteGroupController.JudgeOffsetZ = new ConstantChannel(0f);
				noteGroupController.EnableNoteGroupModule = false;
				noteGroupController.EnableDropRateModule = false;
			}
	
			if (this is ICameraController cameraController)
			{
				cameraController.UpdateCamera(cameraController.DefaultFieldOfView, 1f);
				cameraController.FieldOfView = new ConstantChannel(cameraController.DefaultFieldOfView);
				cameraController.TiltFactor = new ConstantChannel(1f);
				cameraController.EnableCameraModule = false;
			}
	
			if (this is IRectController rectController)
			{
				rectController.UpdateRect(
					rectController.DefaultRectW,
					rectController.DefaultRectH,
					rectController.DefaultAnchorMin,
					rectController.DefaultAnchorMax,
					rectController.DefaultPivot);
	
				rectController.RectW = new ConstantChannel(rectController.DefaultRectW);
				rectController.RectH = new ConstantChannel(rectController.DefaultRectH);
				rectController.AnchorMinX = new ConstantChannel(rectController.DefaultAnchorMin.x);
				rectController.AnchorMinY = new ConstantChannel(rectController.DefaultAnchorMin.y);
				rectController.AnchorMaxX = new ConstantChannel(rectController.DefaultAnchorMax.x);
				rectController.AnchorMaxY = new ConstantChannel(rectController.DefaultAnchorMax.y);
				rectController.PivotX = new ConstantChannel(rectController.DefaultPivot.x);
				rectController.PivotY = new ConstantChannel(rectController.DefaultPivot.y);
				rectController.EnableRectModule = false;
			}
	
			if (this is ITextureController textureController)
			{
				textureController.UpdateTexture(
					textureController.DefaultTextureOffset,
					textureController.DefaultTextureScale);
	
				textureController.TextureOffsetX = new ConstantChannel(textureController.DefaultTextureOffset.x);
				textureController.TextureOffsetY = new ConstantChannel(textureController.DefaultTextureOffset.y);
				textureController.TextureScaleX = new ConstantChannel(textureController.DefaultTextureScale.x);
				textureController.TextureScaleY = new ConstantChannel(textureController.DefaultTextureScale.y);
				textureController.EnableTextureModule = false;
			}
	
			if (this is ITrackController trackController)
			{
				trackController.UpdateLane(1f, 1f, 1f, 1f, 1f, 1f);
				trackController.EdgeLAlpha = new ConstantChannel(255f);
				trackController.EdgeRAlpha = new ConstantChannel(255f);
				trackController.Lane1Alpha = new ConstantChannel(255f);
				trackController.Lane2Alpha = new ConstantChannel(255f);
				trackController.Lane3Alpha = new ConstantChannel(255f);
				trackController.Lane4Alpha = new ConstantChannel(255f);
				trackController.CustomSkin = null;
				trackController.EnableTrackModule = false;
			}
		}
	
		public List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(serialization.AddUnitAndGetId(customParent));
			properties.Add(serialization.AddUnitAndGetId(Active));
	
			if (this is IPositionController positionController)
			{
				properties.Add(positionController.EnablePositionModule);
				properties.Add(serialization.AddUnitAndGetId(positionController.TranslationX));
				properties.Add(serialization.AddUnitAndGetId(positionController.TranslationY));
				properties.Add(serialization.AddUnitAndGetId(positionController.TranslationZ));
				properties.Add(serialization.AddUnitAndGetId(positionController.RotationX));
				properties.Add(serialization.AddUnitAndGetId(positionController.RotationY));
				properties.Add(serialization.AddUnitAndGetId(positionController.RotationZ));
				properties.Add(serialization.AddUnitAndGetId(positionController.ScaleX));
				properties.Add(serialization.AddUnitAndGetId(positionController.ScaleY));
				properties.Add(serialization.AddUnitAndGetId(positionController.ScaleZ));
			}
	
			if (this is IColorController colorController)
			{
				properties.Add(colorController.EnableColorModule);
				properties.Add(serialization.AddUnitAndGetId(colorController.ColorR));
				properties.Add(serialization.AddUnitAndGetId(colorController.ColorG));
				properties.Add(serialization.AddUnitAndGetId(colorController.ColorB));
				properties.Add(serialization.AddUnitAndGetId(colorController.ColorA));
				properties.Add(serialization.AddUnitAndGetId(colorController.ColorH));
				properties.Add(serialization.AddUnitAndGetId(colorController.ColorS));
				properties.Add(serialization.AddUnitAndGetId(colorController.ColorV));
			}
	
			if (this is ILayerController layerController)
			{
				properties.Add(layerController.EnableLayerModule);
				properties.Add(serialization.AddUnitAndGetId(layerController.Layer));
				properties.Add(serialization.AddUnitAndGetId(layerController.Sort));
				properties.Add(serialization.AddUnitAndGetId(layerController.Alpha));
			}
	
			if (this is ITextController textController)
			{
				properties.Add(textController.EnableTextModule);
				properties.Add(serialization.AddUnitAndGetId(textController.FontSize));
				properties.Add(serialization.AddUnitAndGetId(textController.LineSpacing));
				properties.Add(serialization.AddUnitAndGetId(textController.Text));
				properties.Add(textController.CustomFont);
			}
	
			if (this is INoteGroupController noteGroupController)
			{
				properties.Add(noteGroupController.EnableNoteGroupModule);
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.AngleX));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.AngleY));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.RotationIndividualX));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.RotationIndividualY));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.RotationIndividualZ));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.ScaleIndividualX));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.ScaleIndividualY));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.ScaleIndividualZ));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.JudgeSizeX));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.JudgeSizeY));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.JudgeOffsetX));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.JudgeOffsetY));
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.JudgeOffsetZ));
				properties.Add(noteGroupController.EnableDropRateModule);
				properties.Add(serialization.AddUnitAndGetId(noteGroupController.DropRate));
			}
	
			if (this is ICameraController cameraController)
			{
				properties.Add(cameraController.EnableCameraModule);
				properties.Add(serialization.AddUnitAndGetId(cameraController.FieldOfView));
				properties.Add(serialization.AddUnitAndGetId(cameraController.TiltFactor));
			}
	
			if (this is IRectController rectController)
			{
				properties.Add(rectController.EnableRectModule);
				properties.Add(serialization.AddUnitAndGetId(rectController.RectW));
				properties.Add(serialization.AddUnitAndGetId(rectController.RectH));
				properties.Add(serialization.AddUnitAndGetId(rectController.AnchorMinX));
				properties.Add(serialization.AddUnitAndGetId(rectController.AnchorMinY));
				properties.Add(serialization.AddUnitAndGetId(rectController.AnchorMaxX));
				properties.Add(serialization.AddUnitAndGetId(rectController.AnchorMaxY));
				properties.Add(serialization.AddUnitAndGetId(rectController.PivotX));
				properties.Add(serialization.AddUnitAndGetId(rectController.PivotY));
			}
	
			if (this is ITextureController textureController)
			{
				properties.Add(textureController.EnableTextureModule);
				properties.Add(serialization.AddUnitAndGetId(textureController.TextureOffsetX));
				properties.Add(serialization.AddUnitAndGetId(textureController.TextureOffsetY));
				properties.Add(serialization.AddUnitAndGetId(textureController.TextureScaleX));
				properties.Add(serialization.AddUnitAndGetId(textureController.TextureScaleY));
			}
	
			if (this is ITrackController trackController)
			{
				properties.Add(trackController.EnableTrackModule);
				properties.Add(serialization.AddUnitAndGetId(trackController.EdgeLAlpha));
				properties.Add(serialization.AddUnitAndGetId(trackController.EdgeRAlpha));
				properties.Add(serialization.AddUnitAndGetId(trackController.Lane1Alpha));
				properties.Add(serialization.AddUnitAndGetId(trackController.Lane2Alpha));
				properties.Add(serialization.AddUnitAndGetId(trackController.Lane3Alpha));
				properties.Add(serialization.AddUnitAndGetId(trackController.Lane4Alpha));
				properties.Add(trackController.CustomSkin);
			}
	
			return properties;
		}
	
		public void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			customParent = deserialization.GetUnitFromId<Controller>(properties[0]);
			Active = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
	
			if (customParent != null)
			{
				SetParent(customParent);
			}
	
			int index = 2;
	
			if (this is IPositionController positionController)
			{
				positionController.EnablePositionModule = (bool)properties[index];
				positionController.TranslationX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				positionController.TranslationY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				positionController.TranslationZ = deserialization.GetUnitFromId<ValueChannel>(properties[index + 3]);
				positionController.RotationX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 4]);
				positionController.RotationY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 5]);
				positionController.RotationZ = deserialization.GetUnitFromId<ValueChannel>(properties[index + 6]);
				positionController.ScaleX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 7]);
				positionController.ScaleY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 8]);
				positionController.ScaleZ = deserialization.GetUnitFromId<ValueChannel>(properties[index + 9]);
				index += 10;
			}
	
			if (this is IColorController colorController)
			{
				colorController.EnableColorModule = (bool)properties[index];
				colorController.ColorR = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				colorController.ColorG = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				colorController.ColorB = deserialization.GetUnitFromId<ValueChannel>(properties[index + 3]);
				colorController.ColorA = deserialization.GetUnitFromId<ValueChannel>(properties[index + 4]);
				colorController.ColorH = deserialization.GetUnitFromId<ValueChannel>(properties[index + 5]);
				colorController.ColorS = deserialization.GetUnitFromId<ValueChannel>(properties[index + 6]);
				colorController.ColorV = deserialization.GetUnitFromId<ValueChannel>(properties[index + 7]);
				index += 8;
			}
	
			if (this is ILayerController layerController)
			{
				layerController.EnableLayerModule = (bool)properties[index];
				layerController.Layer = deserialization.GetUnitFromId<StringChannel>(properties[index + 1]);
				layerController.Sort = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				layerController.Alpha = deserialization.GetUnitFromId<ValueChannel>(properties[index + 3]);
				index += 4;
			}
	
			if (this is ITextController textController)
			{
				textController.EnableTextModule = (bool)properties[index];
				textController.FontSize = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				textController.LineSpacing = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				textController.Text = deserialization.GetUnitFromId<TextChannel>(properties[index + 3]);
				textController.CustomFont = (string)properties[index + 4];
				index += 5;
				textController.ApplyCustomFont(textController.CustomFont);
			}
	
			if (this is INoteGroupController noteGroupController)
			{
				noteGroupController.EnableNoteGroupModule = (bool)properties[index];
				noteGroupController.AngleX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				noteGroupController.AngleY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				noteGroupController.RotationIndividualX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 3]);
				noteGroupController.RotationIndividualY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 4]);
				noteGroupController.RotationIndividualZ = deserialization.GetUnitFromId<ValueChannel>(properties[index + 5]);
				noteGroupController.ScaleIndividualX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 6]);
				noteGroupController.ScaleIndividualY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 7]);
				noteGroupController.ScaleIndividualZ = deserialization.GetUnitFromId<ValueChannel>(properties[index + 8]);
	
				bool hasJudgeManipulation = (features & EnabledFeatures.JudgeManipulation) != 0;
				if (hasJudgeManipulation)
				{
					noteGroupController.JudgeSizeX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 9]);
					noteGroupController.JudgeSizeY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 10]);
					noteGroupController.JudgeOffsetX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 11]);
					noteGroupController.JudgeOffsetY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 12]);
					noteGroupController.JudgeOffsetZ = deserialization.GetUnitFromId<ValueChannel>(properties[index + 13]);
				}
	
				int dropRateIndex = index + (hasJudgeManipulation ? 14 : 9);
				if ((features & EnabledFeatures.DropRateManipulation) != 0)
				{
					noteGroupController.EnableDropRateModule = (bool)properties[dropRateIndex];
					noteGroupController.DropRate = deserialization.GetUnitFromId<ValueChannel>(
						properties[index + (hasJudgeManipulation ? 15 : 10)]);
					index += hasJudgeManipulation ? 16 : 11;
				}
				else
				{
					index = dropRateIndex;
				}
			}
	
			if (this is ICameraController cameraController)
			{
				cameraController.EnableCameraModule = (bool)properties[index];
				cameraController.FieldOfView = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				cameraController.TiltFactor = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				index += 3;
			}
	
			if (this is IRectController rectController)
			{
				rectController.EnableRectModule = (bool)properties[index];
				rectController.RectW = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				rectController.RectH = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				rectController.AnchorMinX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 3]);
				rectController.AnchorMinY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 4]);
				rectController.AnchorMaxX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 5]);
				rectController.AnchorMaxY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 6]);
				rectController.PivotX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 7]);
				rectController.PivotY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 8]);
				index += 9;
			}
	
			if (this is ITextureController textureController)
			{
				textureController.EnableTextureModule = (bool)properties[index];
				textureController.TextureOffsetX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				textureController.TextureOffsetY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				textureController.TextureScaleX = deserialization.GetUnitFromId<ValueChannel>(properties[index + 3]);
				textureController.TextureScaleY = deserialization.GetUnitFromId<ValueChannel>(properties[index + 4]);
				index += 5;
			}
	
			if (this is ITrackController trackController)
			{
				trackController.EnableTrackModule = (bool)properties[index];
				trackController.EdgeLAlpha = deserialization.GetUnitFromId<ValueChannel>(properties[index + 1]);
				trackController.EdgeRAlpha = deserialization.GetUnitFromId<ValueChannel>(properties[index + 2]);
				trackController.Lane1Alpha = deserialization.GetUnitFromId<ValueChannel>(properties[index + 3]);
				trackController.Lane2Alpha = deserialization.GetUnitFromId<ValueChannel>(properties[index + 4]);
				trackController.Lane3Alpha = deserialization.GetUnitFromId<ValueChannel>(properties[index + 5]);
				trackController.Lane4Alpha = deserialization.GetUnitFromId<ValueChannel>(properties[index + 6]);
				trackController.CustomSkin = (string)properties[index + 7];
				trackController.ApplySkin(trackController.CustomSkin);
			}
		}
	
		protected virtual void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
	
}