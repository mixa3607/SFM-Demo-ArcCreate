using ArcCreate.Utility;
using ArcCreate.Utility.Animation;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.SceneTransition
{
	/// <summary>Singleton overlay scene that animates the triangle-tile shader, transition audio, and decorative canvases during scene changes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class TransitionScene : MonoBehaviour
	{
		public enum Sound
		{
			RenderStart,
			EnterGameplay,
			GameplayLoadComplete,
			Retry,
			General
		}
	
		[Header("Objects")]
		[SerializeField]
		private Camera transitionCamera;
	
		[SerializeField]
		private Image triangleTileImage;
	
		[SerializeField]
		private GameObject playRetryCountParent;
	
		[SerializeField]
		private GameObject infoParent;
	
		[SerializeField]
		private GameObject decorationParent;
	
		[SerializeField]
		private Canvas[] canvases;
	
		[Header("Audio")]
		[SerializeField]
		private AudioSource audioSource;
	
		[SerializeField]
		private AudioClip renderStartAudio;
	
		[SerializeField]
		private AudioClip enterGameplayAudio;
	
		[SerializeField]
		private AudioClip gameplayLoadCompleteAudio;
	
		[SerializeField]
		private AudioClip retryAudio;
	
		[SerializeField]
		private AudioClip generalTransitionAudio;
	
		[Header("TriangleTile")]
		[SerializeField]
		private Color preGreetingColor1;
	
		[SerializeField]
		private Color preGreetingColor2;
	
		[SerializeField]
		private Color greetingSceneColor1;
	
		[SerializeField]
		private Color greetingSceneColor2;
	
		[SerializeField]
		private ThemeGroup themeGroup;
	
		[SerializeField]
		private ThemeColor color1;
	
		[SerializeField]
		private ThemeColor color2;
	
		[SerializeField]
		[Header("Animation")]
		private ScriptedAnimator playRetryAnimator;
	
		[SerializeField]
		private ScriptedAnimator infoAnimator;
	
		[SerializeField]
		private ScriptedAnimator decorationAnimator;
	
		[SerializeField]
		private float greetingTriangleScale;
	
		[SerializeField]
		private float defaultTriangleScale;
	
		[SerializeField]
		private float zoomedTriangleScale;
	
		[SerializeField]
		private float colorAnimationDuration;
	
		[SerializeField]
		private Ease colorAnimationEase;
	
		[SerializeField]
		private float scaleAnimationDurationInOut;
	
		[SerializeField]
		private float scaleAnimationDurationOut;
	
		[SerializeField]
		private Ease scaleAnimationEaseInOut;
	
		[SerializeField]
		private Ease scaleAnimationEaseOut;
	
		private readonly int fromColor1ShaderId;
	
		private readonly int fromColor2ShaderId;
	
		private readonly int toColor1ShaderId;
	
		private readonly int toColor2ShaderId;
	
		private readonly int progressShaderId;
	
		private readonly int scaleShaderId;
	
		/// <summary>Target color cached by the previous color animation so the triangle tile can be shown again from the last state.</summary>
		private Color lastColor1;
	
		private Color lastColor2;
	
		public static TransitionScene Instance { get; private set; }
	
		public static ExternalAudioClip ExternalRenderStartAudio { get; set; }
	
		public static ExternalAudioClip ExternalEnterGameplayAudio { get; set; }
	
		public static ExternalAudioClip ExternalGameplayLoadCompleteAudio { get; set; }
	
		public static ExternalAudioClip ExternalGeneralTransitionAudio { get; set; }
	
		public static ExternalAudioClip ExternalRetryAudio { get; set; }
	
		public GameObject TriangleTileGameObject => triangleTileImage.gameObject;
	
		public GameObject PlayRetryCountGameObject => playRetryCountParent;
	
		public GameObject InfoGameObject => infoParent;
	
		public GameObject DecorationGameObject => decorationParent;
	
		public int PlayRetryCountAnimationDurationMs => (int)(playRetryAnimator.Length * 1000f);
	
		public int InfoAnimationDurationMs => (int)(infoAnimator.Length * 1000f);
	
		public int DecorationAnimationDurationMs => (int)(decorationAnimator.Length * 1000f);
	
		public int TriangleTileAnimationDurationMs(bool inOutVariant)
		{
			float scaleDuration = inOutVariant ? scaleAnimationDurationInOut : scaleAnimationDurationOut;
			return (int)Mathf.Max(colorAnimationDuration, scaleDuration * 1000f);
		}
	
		public void UpdateCameraStatus()
		{
			GameObject cameraObject = transitionCamera.gameObject;
			GameObject triangleTileObject = triangleTileImage.gameObject;
			bool active = triangleTileObject.activeInHierarchy
				|| playRetryCountParent.activeInHierarchy
				|| infoParent.activeInHierarchy
				|| decorationParent.activeInHierarchy;
			cameraObject.SetActive(active);
		}
	
		public void EnterGreetingScene()
		{
			triangleTileImage.material.DOKill();
			AnimateTriangleTilesBetweenColors(preGreetingColor1, preGreetingColor2, greetingSceneColor1, greetingSceneColor2, saveColor: true);
			triangleTileImage.material.SetFloat(scaleShaderId, greetingTriangleScale);
		}
	
		public void EnterSelectScene()
		{
			Theme theme = themeGroup.LastSelectedTheme;
			triangleTileImage.material.DOKill();
			Color targetColor1 = color1.GetColor(theme);
			Color targetColor2 = color2.GetColor(theme);
			AnimateTriangleTilesBetweenColors(greetingSceneColor1, greetingSceneColor2, targetColor1, targetColor2, saveColor: true);
			AnimateTriangleTileScale(greetingTriangleScale, defaultTriangleScale, inOutVariant: true);
		}
	
		public void EnsureDefaultTriangleScale()
		{
			float currentScale = triangleTileImage.material.GetFloat(scaleShaderId);
			AnimateTriangleTileScale(currentScale, defaultTriangleScale, inOutVariant: false);
		}
	
		public async UniTask ShowTriangleTile(bool inOutVariant)
		{
			triangleTileImage.material.DOKill();
			Color fromColor1 = triangleTileImage.material.GetColor(toColor1ShaderId);
			Color fromColor2 = triangleTileImage.material.GetColor(toColor2ShaderId);
			AnimateTriangleTilesBetweenColors(fromColor1, fromColor2, lastColor1, lastColor2, saveColor: false);
			AnimateTriangleTileScale(defaultTriangleScale, zoomedTriangleScale, inOutVariant);
			float scaleDuration = inOutVariant ? scaleAnimationDurationInOut : scaleAnimationDurationOut;
			await UniTask.Delay((int)Mathf.Max(colorAnimationDuration, scaleDuration * 1000f));
		}
	
		public async UniTask HideTriangleTile(bool inOutVariant)
		{
			Color targetColor1 = new Color(lastColor1.r, lastColor1.g, lastColor1.b, 0f);
			Color targetColor2 = new Color(lastColor2.r, lastColor2.g, lastColor2.b, 0f);
			AnimateTriangleTilesBetweenColors(lastColor1, lastColor2, targetColor1, targetColor2, saveColor: false);
			AnimateTriangleTileScale(zoomedTriangleScale, defaultTriangleScale, inOutVariant);
			float scaleDuration = inOutVariant ? scaleAnimationDurationInOut : scaleAnimationDurationOut;
			await UniTask.Delay((int)Mathf.Max(colorAnimationDuration, scaleDuration * 1000f));
		}
	
		public UniTask ShowPlayRetryCount()
		{
			return ShowAnimation(playRetryAnimator);
		}
	
		public UniTask HidePlayRetryCount()
		{
			return HideAnimation(playRetryAnimator);
		}
	
		public UniTask ShowInfo()
		{
			return ShowAnimation(infoAnimator);
		}
	
		public UniTask HideInfo()
		{
			return HideAnimation(infoAnimator);
		}
	
		public UniTask ShowDecoration()
		{
			return ShowAnimation(decorationAnimator);
		}
	
		public UniTask HideDecoration()
		{
			return HideAnimation(decorationAnimator);
		}
	
		public void PlaySoundEffect(Sound sound)
		{
			ExternalAudioClip clip;
			switch (sound)
			{
				case Sound.RenderStart:
					clip = ExternalRenderStartAudio;
					break;
				case Sound.EnterGameplay:
					clip = ExternalEnterGameplayAudio;
					break;
				case Sound.GameplayLoadComplete:
					clip = ExternalGameplayLoadCompleteAudio;
					break;
				case Sound.Retry:
					clip = ExternalRetryAudio;
					break;
				case Sound.General:
					clip = ExternalGeneralTransitionAudio;
					break;
				default:
					return;
			}
	
			audioSource.PlayOneShot(clip.Value);
		}
	
		/// <summary>Binds all transition canvases to the given camera and blends its field of view from 50° to 65° as the aspect ratio widens past 9:16.</summary>
		public void SetTargetCamera(Camera camera, string layer = null, int order = 0)
		{
			foreach (Canvas canvas in canvases)
			{
				if (camera != null)
				{
					canvas.renderMode = RenderMode.ScreenSpaceCamera;
					canvas.worldCamera = camera;
					canvas.sortingLayerName = layer;
					canvas.sortingOrder = order;
					float aspect = (float)camera.pixelHeight / ((float)camera.pixelWidth * 0.0625f);
					float aspectFactor = Mathf.Clamp((aspect - 9f) / 3f, 0f, 1f);
					camera.fieldOfView = aspectFactor * 15f + 50f;
				}
				else
				{
					canvas.renderMode = RenderMode.ScreenSpaceOverlay;
				}
			}
		}
	
		private async UniTask ShowAnimation(ScriptedAnimator animator)
		{
			animator.Show();
			await UniTask.Delay((int)(animator.Length * 1000f));
		}
	
		private async UniTask HideAnimation(ScriptedAnimator animator)
		{
			animator.Hide();
			await UniTask.Delay((int)(animator.Length * 1000f));
		}
	
		private void Awake()
		{
			Instance = this;
			triangleTileImage.material = Object.Instantiate(triangleTileImage.material);
			themeGroup.OnValueChange.AddListener(OnThemeChange);
			Settings.ForceTheme.OnValueChanged.AddListener(OnForceThemeSettings);
	
			Option<Theme> overrideValue;
			switch (Settings.ForceTheme.Value)
			{
				case 1:
					overrideValue = Option<Theme>.Some(Theme.Light);
					break;
				case 2:
					overrideValue = Option<Theme>.Some(Theme.Dark);
					break;
				default:
					overrideValue = Option<Theme>.None();
					break;
			}
			themeGroup.OverrideValue = overrideValue;
	
			ExternalRenderStartAudio = new ExternalAudioClip(renderStartAudio, "AudioClips");
			ExternalEnterGameplayAudio = new ExternalAudioClip(enterGameplayAudio, "AudioClips");
			ExternalGameplayLoadCompleteAudio = new ExternalAudioClip(gameplayLoadCompleteAudio, "AudioClips");
			ExternalGeneralTransitionAudio = new ExternalAudioClip(generalTransitionAudio, "AudioClips");
			ExternalRetryAudio = new ExternalAudioClip(retryAudio, "AudioClips");
	
			ExternalRenderStartAudio.Load().Forget();
			ExternalEnterGameplayAudio.Load().Forget();
			ExternalGameplayLoadCompleteAudio.Load().Forget();
			ExternalGeneralTransitionAudio.Load().Forget();
			ExternalRetryAudio.Load().Forget();
	
			float aspect = (float)transitionCamera.pixelHeight / ((float)transitionCamera.pixelWidth * 0.0625f);
			float aspectFactor = Mathf.Clamp((aspect - 9f) / 3f, 0f, 1f);
			transitionCamera.fieldOfView = aspectFactor * 15f + 50f;
		}
	
		private void OnDestroy()
		{
			if (triangleTileImage != null)
			{
				Material material = triangleTileImage.material;
				if (material != null)
				{
					Object.Destroy(triangleTileImage.material);
				}
			}
	
			themeGroup.OnValueChange.RemoveListener(OnThemeChange);
			Settings.ForceTheme.OnValueChanged.RemoveListener(OnForceThemeSettings);
	
			ExternalRenderStartAudio.Unload();
			ExternalEnterGameplayAudio.Unload();
			ExternalGameplayLoadCompleteAudio.Unload();
			ExternalGeneralTransitionAudio.Unload();
			ExternalRetryAudio.Unload();
		}
	
		private void OnThemeChange(Theme theme)
		{
			triangleTileImage.material.DOKill();
			Color targetColor1 = color1.GetColor(theme);
			Color targetColor2 = color2.GetColor(theme);
			AnimateTriangleTilesBetweenColors(lastColor1, lastColor2, targetColor1, targetColor2, saveColor: true);
		}
	
		private void OnForceThemeSettings(int value)
		{
			Option<Theme> overrideValue;
			switch (Settings.ForceTheme.Value)
			{
				case 1:
					overrideValue = Option<Theme>.Some(Theme.Light);
					break;
				case 2:
					overrideValue = Option<Theme>.Some(Theme.Dark);
					break;
				default:
					overrideValue = Option<Theme>.None();
					break;
			}
			themeGroup.OverrideValue = overrideValue;
		}
	
		private void StopAllAnimations()
		{
			triangleTileImage.material.DOKill();
		}
	
		private void AnimateTriangleTilesBetweenColors(Color from1, Color from2, Color to1, Color to2, bool saveColor)
		{
			triangleTileImage.material.SetColor(fromColor1ShaderId, from1);
			triangleTileImage.material.SetColor(fromColor2ShaderId, from2);
			triangleTileImage.material.SetColor(toColor1ShaderId, to1);
			triangleTileImage.material.SetColor(toColor2ShaderId, to2);
			triangleTileImage.material.SetFloat(progressShaderId, 0f);
			triangleTileImage.material.DOFloat(2f, progressShaderId, colorAnimationDuration).SetEase(colorAnimationEase);
			if (saveColor)
			{
				lastColor1 = to1;
				lastColor2 = to2;
			}
		}
	
		private void AnimateTriangleTileScale(float fromScale, float toScale, bool inOutVariant)
		{
			triangleTileImage.material.SetFloat(scaleShaderId, fromScale);
			float duration = inOutVariant ? scaleAnimationDurationInOut : scaleAnimationDurationOut;
			Ease ease = inOutVariant ? scaleAnimationEaseInOut : scaleAnimationEaseOut;
			triangleTileImage.material.DOFloat(toScale, scaleShaderId, duration).SetEase(ease);
		}
	
		public TransitionScene()
		{
			fromColor1ShaderId = Shader.PropertyToID("_FromColor1");
			fromColor2ShaderId = Shader.PropertyToID("_FromColor2");
			toColor1ShaderId = Shader.PropertyToID("_ToColor1");
			toColor2ShaderId = Shader.PropertyToID("_ToColor2");
			progressShaderId = Shader.PropertyToID("_Progress");
			scaleShaderId = Shader.PropertyToID("_Scale");
		}
	}
	
}