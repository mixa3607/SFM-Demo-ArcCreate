using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Utility.Lua;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using EmmySharp;
using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>MoonSharp-exposed facade that owns sprite caching and creates or resolves the serialized scene controllers referenced by scenecontrol scripts.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 1)]
	[EmmySingleton]
	[EmmyDoc("Class for interacting with the scene")]
	[MoonSharpUserData]
	public class Scene : MonoBehaviour
	{
		/// <summary>Cache key identifying a single loaded sprite by source URI, pivot and texture wrap mode.</summary>
		private struct SpriteDefinition
		{
			public Uri Uri;
	
			public Vector2 Pivot;
	
			public TextureWrapMode WrapMode;
		}
	
		private struct GetSpriteStateMachine : IAsyncStateMachine
		{
			public int State;
	
			public AsyncUniTaskMethodBuilder<Sprite> Builder;
	
			public Scene Owner;
	
			public SpriteDefinition definition;
	
			public CancellationToken ct;
	
			private UniTask.Awaiter uniTaskAwaiter;
	
			private UnityWebRequest request;
	
			private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter webRequestAwaiter;
	
			private void MoveNext()
			{
				Scene scene = Owner;
				Sprite result = null;
				if (State == int.MinValue)
				{
					// Defensive resumption path: re-register the web request continuation.
					UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter continuationAwaiter = webRequestAwaiter;
					continuationAwaiter.UnsafeOnCompleted(delegate
					{
					});
					return;
				}
				try
				{
					if (State == 0)
					{
						UniTask.Awaiter awaiter = uniTaskAwaiter;
						uniTaskAwaiter = default(UniTask.Awaiter);
						State = -1;
						awaiter.GetResult();
						if (ct.IsCancellationRequested)
						{
							goto Finish;
						}
						goto WaitForCache;
					}
					else if (State != 1)
					{
						if (scene.spriteCache.ContainsKey(definition))
						{
							goto WaitForCache;
						}
						scene.spriteCache.Add(definition, null);
						request = UnityWebRequestTexture.GetTexture(definition.Uri);
					}
	
					if (State == 1)
					{
						UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter2 = webRequestAwaiter;
						webRequestAwaiter = default(UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter);
						State = -1;
						awaiter2.GetResult();
					}
					else
					{
						UnityWebRequestAsyncOperation asyncOperation = request.SendWebRequest();
						UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter2 = asyncOperation.GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							State = 1;
							webRequestAwaiter = awaiter2;
							Builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						awaiter2.GetResult();
					}
	
					if (ct.IsCancellationRequested)
					{
						goto Finish;
					}
					Texture2D texture = DownloadHandlerTexture.GetContent(request);
					texture.wrapMode = definition.WrapMode;
					Rect rect = new Rect(0f, 0f, texture.width, texture.height);
					Sprite sprite = Sprite.Create(texture, rect, definition.Pivot, 100f, 1u, SpriteMeshType.FullRect);
					scene.spriteCache[definition] = sprite;
					result = sprite;
					goto Finish;
	
				WaitForCache:
					Sprite cachedSprite;
					while (scene.spriteCache.TryGetValue(definition, out cachedSprite) && cachedSprite == null)
					{
						UniTask uniTask = UniTask.NextFrame();
						UniTask.Awaiter awaiter3 = uniTask.GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							State = 0;
							uniTaskAwaiter = awaiter3;
							Builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						awaiter3.GetResult();
						if (ct.IsCancellationRequested)
						{
							goto Finish;
						}
					}
					result = cachedSprite;
	
				Finish:
					State = -2;
					if (request != null)
					{
						request.Dispose();
					}
					Builder.SetResult(result);
				}
				catch (Exception ex)
				{
					State = -2;
					Debug.LogError(ex);
					if (request != null)
					{
						request.Dispose();
					}
					Builder.SetException(new IOException(I18n.S("Gameplay.Exception.ScenecontrolSprite", new Dictionary<string, object>
					{
						{ "Path", definition.Uri },
						{ "Error", ex.Message + ex.StackTrace }
					})));
				}
			}
	
			void IAsyncStateMachine.MoveNext()
			{
				this.MoveNext();
			}
	
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				Builder.SetStateMachine(stateMachine);
			}
	
			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.SetStateMachine(stateMachine);
			}
		}
	
		private struct WaitForTasksCompleteStateMachine : IAsyncStateMachine
		{
			public int State;
	
			public AsyncUniTaskMethodBuilder Builder;
	
			public Scene Owner;
	
			private UniTask.Awaiter uniTaskAwaiter;
	
			public Exception exception;
	
			private void MoveNext()
			{
				Scene scene = Owner;
				try
				{
					if (State == 0)
					{
						UniTask.Awaiter awaiter = uniTaskAwaiter;
						uniTaskAwaiter = default(UniTask.Awaiter);
						State = -1;
						awaiter.GetResult();
					}
					while (true)
					{
						bool allComplete = true;
						foreach (UniTask<Sprite> spriteTask in scene.spriteTasks)
						{
							if (spriteTask.Status == UniTaskStatus.Pending)
							{
								allComplete = false;
								break;
							}
							if (spriteTask.Status == UniTaskStatus.Faulted)
							{
								scene.cts.Cancel();
								scene.cts.Dispose();
								scene.cts = new CancellationTokenSource();
								scene.spriteTasks.Clear();
								scene.ClearCache();
								throw new Exception("Could not load a sprite for scenecontrol (Unknown error)");
							}
						}
						if (allComplete)
						{
							break;
						}
						UniTask uniTask = UniTask.NextFrame();
						UniTask.Awaiter awaiter2 = uniTask.GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							State = 0;
							uniTaskAwaiter = awaiter2;
							Builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						awaiter2.GetResult();
					}
					scene.spriteTasks.Clear();
					State = -2;
					Builder.SetResult();
				}
				catch (Exception ex)
				{
					exception = ex;
					State = -2;
					Builder.SetException(ex);
				}
			}
	
			void IAsyncStateMachine.MoveNext()
			{
				this.MoveNext();
			}
	
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				Builder.SetStateMachine(stateMachine);
			}
	
			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.SetStateMachine(stateMachine);
			}
		}
	
		[Header("Internal")]
		[SerializeField]
		private CameraController gameplayCamera;
	
		[SerializeField]
		private TextController combo;
	
		[SerializeField]
		private TextController scoreTitle;
	
		[SerializeField]
		private TextController score;
	
		[SerializeField]
		private TextController predictedGrade;
	
		[SerializeField]
		private ImageController predictedGradeBackground;
	
		[SerializeField]
		private ImageController jacketBackground;
	
		[SerializeField]
		private ImageController jacket;
	
		[SerializeField]
		private TitleController title;
	
		[SerializeField]
		private ComposerController composer;
	
		[SerializeField]
		private DifficultyController difficultyText;
	
		[SerializeField]
		private ImageController difficultyBackground;
	
		[SerializeField]
		private CanvasController hUD;
	
		[SerializeField]
		private InfoPanelController infoPanel;
	
		[SerializeField]
		private ImageController pauseButton;
	
		[SerializeField]
		private ImageController background;
	
		[SerializeField]
		private SpriteController videoBackground;
	
		[SerializeField]
		private TrackController track;
	
		[SerializeField]
		private SpriteController singleLineL;
	
		[SerializeField]
		private SpriteController singleLineR;
	
		[SerializeField]
		private GlowingSpriteController skyInputLine;
	
		[SerializeField]
		private GlowingSpriteController skyInputLabel;
	
		[SerializeField]
		private BeatlinesController beatlines;
	
		[SerializeField]
		private SpriteController darken;
	
		[SerializeField]
		private CanvasController worldCanvas;
	
		[SerializeField]
		private CanvasController screenCanvas;
	
		[SerializeField]
		private CanvasController cameraCanvas;
	
		[MoonSharpHidden]
		public Transform CanvasParent;
	
		[Header("Prefab")]
		[MoonSharpHidden]
		public GameObject ImagePrefab;
	
		[MoonSharpHidden]
		public GameObject CanvasPrefab;
	
		[MoonSharpHidden]
		public GameObject SpritePrefab;
	
		[MoonSharpHidden]
		public GameObject TextPrefab;
	
		[MoonSharpHidden]
		public GameObject GroupPrefab;
	
		[Header("Materials")]
		[MoonSharpHidden]
		public Material DefaultMaterial;
	
		[MoonSharpHidden]
		public Material ColorBurnMaterial;
	
		[MoonSharpHidden]
		public Material ColorDodgeMaterial;
	
		[MoonSharpHidden]
		public Material DarkenMaterial;
	
		[MoonSharpHidden]
		public Material DifferenceMaterial;
	
		[MoonSharpHidden]
		public Material ExclusionMaterial;
	
		[MoonSharpHidden]
		public Material FastAddMaterial;
	
		[MoonSharpHidden]
		public Material FastDarkenMaterial;
	
		[MoonSharpHidden]
		public Material FastLightenMaterial;
	
		[MoonSharpHidden]
		public Material FastMultiplyMaterial;
	
		[MoonSharpHidden]
		public Material FastScreenMaterial;
	
		[MoonSharpHidden]
		public Material HardLightMaterial;
	
		[MoonSharpHidden]
		public Material LightenMaterial;
	
		[MoonSharpHidden]
		public Material LinearBurnMaterial;
	
		[MoonSharpHidden]
		public Material LinearDodgeMaterial;
	
		[MoonSharpHidden]
		public Material LinearLightMaterial;
	
		[MoonSharpHidden]
		public Material MultiplyMaterial;
	
		[MoonSharpHidden]
		public Material OverlayMaterial;
	
		[MoonSharpHidden]
		public Material ScreenMaterial;
	
		[MoonSharpHidden]
		public Material SoftLightMaterial;
	
		[MoonSharpHidden]
		public Material SubtractMaterial;
	
		[MoonSharpHidden]
		public Material VividLightMaterial;
	
		[SerializeField]
		private int overlayLayer;
	
		[SerializeField]
		private int notesLayer;
	
		[SerializeField]
		private int backgroundLayer;
	
		[MoonSharpHidden]
		public List<Controller> DisabledByDefault;
	
		private IFileAccessWrapper customFileAccess;
	
		/// <summary>Sprites keyed by their definition; a null value marks a download that is still in flight.</summary>
		private readonly Dictionary<SpriteDefinition, Sprite> spriteCache = new Dictionary<SpriteDefinition, Sprite>();
	
		private readonly Dictionary<int, NoteGroupController> noteGroups = new Dictionary<int, NoteGroupController>();
	
		private readonly List<UniTask<Sprite>> spriteTasks = new List<UniTask<Sprite>>();
	
		private CancellationTokenSource cts = new CancellationTokenSource();
	
		[EmmyDoc("Gets the gameplay camera controller")]
		public CameraController GameplayCamera
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(gameplayCamera);
				return gameplayCamera;
			}
		}
	
		[EmmyDoc("Gets the combo text controller")]
		public TextController Combo
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(combo);
				return combo;
			}
		}
	
		[EmmyDoc("Gets the score title text controller")]
		public TextController ScoreTitle
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(scoreTitle);
				return scoreTitle;
			}
		}
	
		[EmmyDoc("Gets the score text controller")]
		public TextController Score
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(score);
				return score;
			}
		}
	
		[EmmyDoc("Gets the grade text controller, displayed when score mode is Predicitve")]
		public TextController PredictedGrade
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(predictedGrade);
				return predictedGrade;
			}
		}
	
		[EmmyDoc("Gets the background image for grade text controller, displayed when score mode is Predicitve")]
		public ImageController PredictedGradeBackground
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(predictedGradeBackground);
				return predictedGradeBackground;
			}
		}
	
		[EmmyDoc("Gets the jacket background image controller")]
		public ImageController JacketBackground
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(jacketBackground);
				return jacketBackground;
			}
		}
	
		[EmmyDoc("Gets the jacket art image controller")]
		public ImageController Jacket
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(jacket);
				return jacket;
			}
		}
	
		[EmmyDoc("Gets the title text controller")]
		public TitleController Title
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(title);
				return title;
			}
		}
	
		[EmmyDoc("Gets the composer text controller")]
		public ComposerController Composer
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(composer);
				return composer;
			}
		}
	
		[EmmyDoc("Gets the difficulty text controller")]
		public DifficultyController DifficultyText
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(difficultyText);
				return difficultyText;
			}
		}
	
		[EmmyDoc("Gets the difficulty background image controller")]
		public ImageController DifficultyBackground
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(difficultyBackground);
				return difficultyBackground;
			}
		}
	
		[EmmyDoc("Gets the HUD canvas controller")]
		public CanvasController HUD
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(hUD);
				return hUD;
			}
		}
	
		public CanvasController hud => HUD;
	
		[EmmyDoc("Gets the info panel image controller")]
		public InfoPanelController InfoPanel
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(infoPanel);
				return infoPanel;
			}
		}
	
		[EmmyDoc("Gets the pause button image controller")]
		public ImageController PauseButton
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(pauseButton);
				return pauseButton;
			}
		}
	
		[EmmyDoc("Gets the background image controller")]
		public ImageController Background
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(background);
				return background;
			}
		}
	
		[EmmyDoc("Gets the video background sprite controller")]
		public SpriteController VideoBackground
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(videoBackground);
				return videoBackground;
			}
		}
	
		[EmmyDoc("Gets the track sprite controller")]
		public TrackController Track
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(track);
				return track;
			}
		}
	
		[EmmyDoc("Gets the left single line sprite controller")]
		public SpriteController SingleLineL
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(singleLineL);
				return singleLineL;
			}
		}
	
		[EmmyDoc("Gets the right single line sprite controller")]
		public SpriteController SingleLineR
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(singleLineR);
				return singleLineR;
			}
		}
	
		[EmmyDoc("Gets the sky input line sprite controller")]
		public GlowingSpriteController SkyInputLine
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(skyInputLine);
				return skyInputLine;
			}
		}
	
		[EmmyDoc("Gets the sky input label sprite controller")]
		public GlowingSpriteController SkyInputLabel
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(skyInputLabel);
				return skyInputLabel;
			}
		}
	
		[EmmyDoc("Gets the beatlines display controller")]
		public BeatlinesController Beatlines
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(beatlines);
				return beatlines;
			}
		}
	
		[EmmyDoc("Gets the background darkening sprite controller")]
		public SpriteController Darken
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(darken);
				return darken;
			}
		}
	
		[EmmyDoc("Gets the world canvas controller")]
		public CanvasController WorldCanvas
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(worldCanvas);
				return worldCanvas;
			}
		}
	
		[EmmyDoc("Gets the screen canvas controller")]
		public CanvasController ScreenCanvas
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(screenCanvas);
				return screenCanvas;
			}
		}
	
		[EmmyDoc("Gets the camera canvas controller")]
		public CanvasController CameraCanvas
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(cameraCanvas);
				return cameraCanvas;
			}
		}
	
		[MoonSharpHidden]
		public void SetFileAccess(IFileAccessWrapper fileAccess)
		{
			customFileAccess = fileAccess;
		}
	
		/// <summary>Destroys every cached sprite and its texture, then clears the note group cache as well.</summary>
		[MoonSharpHidden]
		public void ClearCache()
		{
			foreach (KeyValuePair<SpriteDefinition, Sprite> cachedPair in spriteCache)
			{
				Sprite sprite = cachedPair.Value;
				if (sprite != null)
				{
					UnityEngine.Object.Destroy(sprite);
					if (sprite.texture != null)
					{
						UnityEngine.Object.Destroy(sprite.texture);
					}
				}
			}
			spriteCache.Clear();
			noteGroups.Clear();
		}
	
		[MoonSharpHidden]
		public Material GetMaterial(string material, bool newMaterialInstance)
		{
			Material result = GetMaterial(material);
			if (newMaterialInstance)
			{
				result = UnityEngine.Object.Instantiate(result);
			}
			return result;
		}
	
		[EmmyDoc("Creates an image controller from an image file")]
		public ImageController CreateImage(string imgPath, [EmmyChoice(new string[]
		{
			"default", "colorburn", "colordodge", "darken", "difference", "exclusion", "add", "fastadd", "fastdarken", "fastlighten",
			"fastmultiply", "fastscreen", "hardlight", "lighten", "linearburn", "lineardodge", "linearlight", "multiply", "overlay", "screen",
			"softlight", "subtract", "vividlight"
		})] string material = "default", [EmmyChoice(new string[] { "overlay", "notes", "background" })] string renderLayer = "overlay", XY? pivot = null, [EmmyChoice(new string[] { "repeat", "clamp", "mirror", "mirroronce" })] string wrapMode = "repeat")
		{
			XY actualPivot = pivot ?? new XY(0.5f, 0.5f);
			Vector2 pivotVector = actualPivot.ToVector();
			GameObject gameObject = UnityEngine.Object.Instantiate(ImagePrefab, ScreenCanvas.transform);
			gameObject.layer = GetLayer(renderLayer);
			ImageController imageController = gameObject.GetComponent<ImageController>();
			imageController.Image.material = GetMaterial(material);
			Uri uri = null;
			if (customFileAccess != null)
			{
				uri = customFileAccess.GetFileUri(Path.Combine("Scenecontrol", imgPath));
			}
			if (uri == null)
			{
				string scenecontrolFolder = Services.Scenecontrol.ScenecontrolFolder;
				uri = new Uri(Path.Combine(scenecontrolFolder, imgPath));
			}
			SpriteDefinition definition = new SpriteDefinition
			{
				Uri = uri,
				Pivot = pivotVector,
				WrapMode = GetWrapMode(wrapMode)
			};
			UniTask<Sprite> task = GetSprite(definition, cts.Token).ContinueWith((Sprite sprite) =>
			{
				imageController.Image.sprite = sprite;
				return sprite;
			});
			spriteTasks.Add(task);
			imageController.SerializedType = string.Format("image.{0},{1},{2},{3},{4},{5}", imgPath, material, renderLayer, pivotVector.x, pivotVector.y, wrapMode);
			if (!imageController.Initialized)
			{
				_ = imageController.gameObject.activeSelf;
				imageController.Start();
			}
			Services.Scenecontrol.AddReferencedController(imageController);
			return imageController;
		}
	
		[EmmyDoc("Creates a sprite controller from an image file")]
		public SpriteController CreateSprite(string imgPath, [EmmyChoice(new string[]
		{
			"default", "colorburn", "colordodge", "darken", "difference", "exclusion", "add", "fastadd", "fastdarken", "fastlighten",
			"fastmultiply", "fastscreen", "hardlight", "lighten", "linearburn", "lineardodge", "linearlight", "multiply", "overlay", "screen",
			"softlight", "subtract", "vividlight"
		})] string material = "default", [EmmyChoice(new string[] { "overlay", "notes", "background" })] string renderLayer = "overlay", XY? pivot = null, [EmmyChoice(new string[] { "repeat", "clamp", "mirror", "mirroronce" })] string wrapMode = "repeat")
		{
			XY actualPivot = pivot ?? new XY(0.5f, 0.5f);
			Vector2 pivotVector = actualPivot.ToVector();
			GameObject gameObject = UnityEngine.Object.Instantiate(SpritePrefab, ScreenCanvas.transform);
			gameObject.layer = GetLayer(renderLayer);
			SpriteController spriteController = gameObject.GetComponent<SpriteController>();
			spriteController.SpriteRenderer.sharedMaterial = GetMaterial(material);
			Uri uri = null;
			if (customFileAccess != null)
			{
				uri = customFileAccess.GetFileUri(Path.Combine("Scenecontrol", imgPath));
			}
			if (uri == null)
			{
				string scenecontrolFolder = Services.Scenecontrol.ScenecontrolFolder;
				uri = new Uri(Path.Combine(scenecontrolFolder, imgPath));
			}
			SpriteDefinition definition = new SpriteDefinition
			{
				Uri = uri,
				Pivot = pivotVector,
				WrapMode = GetWrapMode(wrapMode)
			};
			UniTask<Sprite> task = GetSprite(definition, cts.Token).ContinueWith((Sprite sprite) =>
			{
				spriteController.SpriteRenderer.sprite = sprite;
				return sprite;
			});
			spriteTasks.Add(task);
			spriteController.SerializedType = string.Format("sprite.{0},{1},{2},{3},{4},{5}", imgPath, material, renderLayer, pivotVector.x, pivotVector.y, wrapMode);
			if (!spriteController.Initialized)
			{
				_ = spriteController.gameObject.activeSelf;
				spriteController.Start();
			}
			Services.Scenecontrol.AddReferencedController(spriteController);
			return spriteController;
		}
	
		[EmmyDoc("Creates a canvas either in world space or in screen space")]
		public CanvasController CreateCanvas(bool worldSpace = false)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(CanvasPrefab, CanvasParent);
			CanvasController canvasController = gameObject.GetComponent<CanvasController>();
			canvasController.Canvas.overrideSorting = true;
			if (!worldSpace)
			{
				canvasController.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
				canvasController.Canvas.worldCamera = Services.Camera.GameplayCamera;
			}
			else
			{
				canvasController.Canvas.renderMode = RenderMode.WorldSpace;
				canvasController.Canvas.transform.localPosition = Vector3.zero;
				canvasController.Canvas.transform.localRotation = Quaternion.identity;
				canvasController.Canvas.transform.localScale = Vector3.one;
			}
			canvasController.SerializedType = "canvas." + (worldSpace ? "true" : "false");
			if (!canvasController.Initialized)
			{
				_ = canvasController.gameObject.activeSelf;
				canvasController.Start();
			}
			Services.Scenecontrol.AddReferencedController(canvasController);
			return canvasController;
		}
	
		[EmmyDoc("Creates a new text controller")]
		public TextController CreateText(string font = "default", float fontSize = 40f, float lineSpacing = 1f, [EmmyChoice(new string[] { "upperleft", "uppercenter", "upperright", "middleleft", "middlecenter", "middlerigh", "lowerleft", "lowercenter", "lowerright" })] string alignment = "middlecenter", [EmmyChoice(new string[] { "overlay", "notes", "background" })] string renderLayer = "overlay")
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(TextPrefab, ScreenCanvas.transform);
			gameObject.layer = GetLayer(renderLayer);
			TextController textController = gameObject.GetComponent<TextController>();
			textController.SetFont(font);
			textController.TextComponent.fontSize = fontSize;
			textController.TextComponent.lineSpacing = lineSpacing;
			TextAlignmentOptions alignmentOptions;
			switch (alignment.ToLower())
			{
			case "upperleft":
				alignmentOptions = TextAlignmentOptions.TopLeft;
				break;
			case "uppercenter":
				alignmentOptions = TextAlignmentOptions.Top;
				break;
			case "upperright":
				alignmentOptions = TextAlignmentOptions.TopRight;
				break;
			case "middleleft":
				alignmentOptions = TextAlignmentOptions.Left;
				break;
			case "middlecenter":
				alignmentOptions = TextAlignmentOptions.Center;
				break;
			case "middleright":
				alignmentOptions = TextAlignmentOptions.Right;
				break;
			case "lowerleft":
				alignmentOptions = TextAlignmentOptions.BottomLeft;
				break;
			case "lowercenter":
				alignmentOptions = TextAlignmentOptions.Bottom;
				break;
			case "lowerright":
				alignmentOptions = TextAlignmentOptions.BottomRight;
				break;
			default:
				alignmentOptions = TextAlignmentOptions.Center;
				break;
			}
			textController.TextComponent.alignment = alignmentOptions;
			textController.SerializedType = string.Format("text.{0},{1},{2},{3},{4}", font, fontSize, lineSpacing, alignment, renderLayer);
			if (!textController.Initialized)
			{
				_ = textController.gameObject.activeSelf;
				textController.Start();
			}
			Services.Scenecontrol.AddReferencedController(textController);
			return textController;
		}
	
		[EmmyDoc("Creates a note group controller for a timing group")]
		public NoteGroupController GetNoteGroup(int tg)
		{
			if (!noteGroups.TryGetValue(tg, out NoteGroupController value))
			{
				TimingGroup timingGroup = Services.Chart.GetTimingGroup(tg);
				GameObject gameObject = UnityEngine.Object.Instantiate(GroupPrefab, transform);
				NoteGroupController noteGroupController = gameObject.GetComponent<NoteGroupController>();
				noteGroupController.TimingGroup = timingGroup;
				noteGroupController.SerializedType = string.Format("tg.{0}", timingGroup.GroupNumber);
				if (!noteGroupController.Initialized)
				{
					_ = noteGroupController.gameObject.activeSelf;
					noteGroupController.Start();
				}
				Services.Scenecontrol.AddReferencedController(noteGroupController);
				noteGroups.Add(timingGroup.GroupNumber, noteGroupController);
				return noteGroupController;
			}
			return value;
		}
	
		/// <summary>Resolves a "baseType.arguments" identifier into a controller, cloning persistent controllers when the identifier is prefixed with '$'.</summary>
		[MoonSharpHidden]
		public Controller CreateFromTypeName(string type)
		{
			if (string.IsNullOrEmpty(type))
			{
				return null;
			}
			char first = type[0];
			if (first == '$')
			{
				type = type.Substring(1);
			}
			string typeArgument = string.Empty;
			string def;
			int dotIndex = type.IndexOf(".");
			if (dotIndex == -1)
			{
				def = type;
			}
			else
			{
				def = type.Substring(0, dotIndex);
				typeArgument = type.Substring(dotIndex + 1);
			}
			Controller controller = GetBaseControlerFromTypeName(def, typeArgument);
			if (first == '$' && controller != null && controller.IsPersistent)
			{
				switch (controller)
				{
				case CanvasController canvasController:
					return canvasController.Copy();
				case ImageController imageController:
					return imageController.Copy();
				case SpriteController spriteController:
					return spriteController.Copy();
				case TextController textController:
					return textController.Copy();
				}
			}
			return controller;
		}
	
		[AsyncStateMachine(typeof(WaitForTasksCompleteStateMachine))]
		[MoonSharpHidden]
		public UniTask WaitForTasksComplete()
		{
			WaitForTasksCompleteStateMachine stateMachine = default(WaitForTasksCompleteStateMachine);
			stateMachine.Owner = this;
			stateMachine.State = -1;
			stateMachine.Builder = AsyncUniTaskMethodBuilder.Create();
			stateMachine.Builder.Start(ref stateMachine);
			if (stateMachine.exception != null)
			{
				return UniTask.FromException(stateMachine.exception);
			}
			return stateMachine.Builder.Task;
		}
	
		public ValueChannel GetSkyInputYChannel()
		{
			return skyInputLine.TranslationY;
		}
	
		/// <summary>Maps a base type name to its serialized controller, building text, image, sprite and canvas controllers from the comma-separated arguments.</summary>
		[MoonSharpHidden]
		private Controller GetBaseControlerFromTypeName(string def, string typeArgument)
		{
			switch (def)
			{
			case "screencanvas":
				return ScreenCanvas;
			case "jacketBg":
				Services.Scenecontrol.AddReferencedController(jacketBackground);
				return jacketBackground;
			case "info":
				Services.Scenecontrol.AddReferencedController(infoPanel);
				return infoPanel;
			case "jacket":
				Services.Scenecontrol.AddReferencedController(jacket);
				return jacket;
			case "singleliner":
				Services.Scenecontrol.AddReferencedController(singleLineR);
				return singleLineR;
			case "worldcanvas":
				Services.Scenecontrol.AddReferencedController(worldCanvas);
				return worldCanvas;
			case "divline23":
				Services.Scenecontrol.AddReferencedController(track.DivideLine23);
				return track.DivideLine23;
			case "extraR":
				Services.Scenecontrol.AddReferencedController(track.ExtraR);
				return track.ExtraR;
			case "divline34":
				Services.Scenecontrol.AddReferencedController(track.DivideLine34);
				return track.DivideLine34;
			case "divline01":
				Services.Scenecontrol.AddReferencedController(track.DivideLine01);
				return track.DivideLine01;
			case "videobg":
				Services.Scenecontrol.AddReferencedController(videoBackground);
				return videoBackground;
			case "divline12":
				Services.Scenecontrol.AddReferencedController(track.DivideLine12);
				return track.DivideLine12;
			case "singlelinel":
				Services.Scenecontrol.AddReferencedController(singleLineL);
				return singleLineL;
			case "cameracanvas":
				Services.Scenecontrol.AddReferencedController(cameraCanvas);
				return cameraCanvas;
			case "bg":
				Services.Scenecontrol.AddReferencedController(background);
				return background;
			case "tg":
				return GetNoteGroup(int.Parse(typeArgument));
			case "predictedGrade":
				Services.Scenecontrol.AddReferencedController(predictedGrade);
				return predictedGrade;
			case "skyinputlabel":
				Services.Scenecontrol.AddReferencedController(skyInputLabel);
				return skyInputLabel;
			case "edgeextraR":
				Services.Scenecontrol.AddReferencedController(track.EdgeExtraR);
				return track.EdgeExtraR;
			case "edgeextraL":
				Services.Scenecontrol.AddReferencedController(track.EdgeExtraL);
				return track.EdgeExtraL;
			case "beatlines":
				Services.Scenecontrol.AddReferencedController(beatlines);
				return beatlines;
			case "darken":
				Services.Scenecontrol.AddReferencedController(darken);
				return darken;
			case "diff":
				Services.Scenecontrol.AddReferencedController(difficultyText);
				return difficultyText;
			case "scoreTitle":
				Services.Scenecontrol.AddReferencedController(scoreTitle);
				return scoreTitle;
			case "critline5":
				Services.Scenecontrol.AddReferencedController(track.CriticalLine5);
				return track.CriticalLine5;
			case "critline4":
				Services.Scenecontrol.AddReferencedController(track.CriticalLine4);
				return track.CriticalLine4;
			case "title":
				Services.Scenecontrol.AddReferencedController(title);
				return title;
			case "critline3":
				Services.Scenecontrol.AddReferencedController(track.CriticalLine3);
				return track.CriticalLine3;
			case "critline2":
				Services.Scenecontrol.AddReferencedController(track.CriticalLine2);
				return track.CriticalLine2;
			case "pause":
				Services.Scenecontrol.AddReferencedController(pauseButton);
				return pauseButton;
			case "track":
				Services.Scenecontrol.AddReferencedController(track);
				return track;
			case "skyinputline":
				Services.Scenecontrol.AddReferencedController(skyInputLine);
				return skyInputLine;
			case "combo":
				Services.Scenecontrol.AddReferencedController(combo);
				return combo;
			case "hud":
				return HUD;
			case "extraL":
				Services.Scenecontrol.AddReferencedController(track.ExtraL);
				return track.ExtraL;
			case "text":
			{
				string[] textParameters = typeArgument.Split(',');
				return CreateText(textParameters[0], float.Parse(textParameters[1]), float.Parse(textParameters[2]), textParameters[3], textParameters[4]);
			}
			case "predictedGradeBg":
				Services.Scenecontrol.AddReferencedController(predictedGradeBackground);
				return predictedGradeBackground;
			case "score":
				Services.Scenecontrol.AddReferencedController(score);
				return score;
			case "camera":
				Services.Scenecontrol.AddReferencedController(gameplayCamera);
				return gameplayCamera;
			case "diffBg":
				Services.Scenecontrol.AddReferencedController(difficultyBackground);
				return difficultyBackground;
			case "image":
			{
				string[] imageParameters = typeArgument.Split(',');
				string wrapMode = imageParameters.Length > 5 ? imageParameters[5] : "repeat";
				return CreateImage(imageParameters[0], imageParameters[1], imageParameters[2], new XY(float.Parse(imageParameters[3]), float.Parse(imageParameters[4])), wrapMode);
			}
			case "divline45":
				Services.Scenecontrol.AddReferencedController(track.DivideLine45);
				return track.DivideLine45;
			case "critline1":
				Services.Scenecontrol.AddReferencedController(track.CriticalLine1);
				return track.CriticalLine1;
			case "critline0":
				Services.Scenecontrol.AddReferencedController(track.CriticalLine0);
				return track.CriticalLine0;
			case "sprite":
			{
				string[] spriteParameters = typeArgument.Split(',');
				string wrapMode = spriteParameters.Length > 5 ? spriteParameters[5] : "repeat";
				return CreateSprite(spriteParameters[0], spriteParameters[1], spriteParameters[2], new XY(float.Parse(spriteParameters[3]), float.Parse(spriteParameters[4])), wrapMode);
			}
			case "canvas":
			{
				bool worldSpace = typeArgument.ToLower() == "true";
				return CreateCanvas(worldSpace);
			}
			case "composer":
				Services.Scenecontrol.AddReferencedController(composer);
				return composer;
			}
			return null;
		}
	
		private Material GetMaterial(string material)
		{
			switch (material.ToLower())
			{
			case "colorburn":
				return ColorBurnMaterial;
			case "colordodge":
				return ColorDodgeMaterial;
			case "darken":
				return DarkenMaterial;
			case "difference":
				return DifferenceMaterial;
			case "exclusion":
				return ExclusionMaterial;
			case "add":
			case "fastadd":
				return FastAddMaterial;
			case "fastdarken":
				return FastDarkenMaterial;
			case "fastlighten":
				return FastLightenMaterial;
			case "fastmultiply":
				return FastMultiplyMaterial;
			case "fastscreen":
				return FastScreenMaterial;
			case "hardlight":
				return HardLightMaterial;
			case "lighten":
				return LightenMaterial;
			case "linearburn":
				return LinearBurnMaterial;
			case "lineardodge":
				return LinearDodgeMaterial;
			case "linearlight":
				return LinearLightMaterial;
			case "multiply":
				return MultiplyMaterial;
			case "overlay":
				return OverlayMaterial;
			case "screen":
				return ScreenMaterial;
			case "softlight":
				return SoftLightMaterial;
			case "subtract":
				return SubtractMaterial;
			case "vividlight":
				return VividLightMaterial;
			default:
				return DefaultMaterial;
			}
		}
	
		private int GetLayer(string name)
		{
			if (name == "notes")
			{
				return notesLayer;
			}
			if (name == "background")
			{
				return backgroundLayer;
			}
			return overlayLayer;
		}
	
		private TextureWrapMode GetWrapMode(string name)
		{
			switch (name)
			{
			case "clamp":
				return TextureWrapMode.Clamp;
			case "mirror":
				return TextureWrapMode.Mirror;
			case "mirroronce":
				return TextureWrapMode.MirrorOnce;
			default:
				return TextureWrapMode.Repeat;
			}
		}
	
		[AsyncStateMachine(typeof(GetSpriteStateMachine))]
		private UniTask<Sprite> GetSprite(SpriteDefinition definition, CancellationToken ct)
		{
			GetSpriteStateMachine stateMachine = default(GetSpriteStateMachine);
			stateMachine.Owner = this;
			stateMachine.definition = definition;
			stateMachine.ct = ct;
			stateMachine.State = -1;
			TextureWrapMode wrapMode = definition.WrapMode;
			stateMachine.Builder = AsyncUniTaskMethodBuilder<Sprite>.Create();
			stateMachine.Builder.Start(ref stateMachine);
			return stateMachine.Builder.Task;
		}
	
		private void Awake()
		{
			gameplayCamera.SerializedType = "camera";
			combo.SerializedType = "combo";
			score.SerializedType = "score";
			scoreTitle.SerializedType = "scoreTitle";
			predictedGrade.SerializedType = "predictedGrade";
			predictedGradeBackground.SerializedType = "predictedGradeBg";
			jacketBackground.SerializedType = "jacketBg";
			jacket.SerializedType = "jacket";
			title.SerializedType = "title";
			composer.SerializedType = "composer";
			difficultyText.SerializedType = "diff";
			difficultyBackground.SerializedType = "diffBg";
			hUD.SerializedType = "hud";
			infoPanel.SerializedType = "info";
			pauseButton.SerializedType = "pause";
			background.SerializedType = "bg";
			videoBackground.SerializedType = "videobg";
			track.SerializedType = "track";
			singleLineL.SerializedType = "singlelinel";
			singleLineR.SerializedType = "singleliner";
			skyInputLine.SerializedType = "skyinputline";
			skyInputLabel.SerializedType = "skyinputlabel";
			beatlines.SerializedType = "beatlines";
			darken.SerializedType = "darken";
			worldCanvas.SerializedType = "worldcanvas";
			screenCanvas.SerializedType = "screencanvas";
			cameraCanvas.SerializedType = "cameracanvas";
		}
	}
	
}