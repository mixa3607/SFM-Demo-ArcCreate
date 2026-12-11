using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Keeps the gameplay camera's normalized viewport synced to this RectTransform's screen-space bounds and applies the configured aspect ratio.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class GameplayViewport : MonoBehaviour
	{
		/// <summary>Camera used to project the viewport's world corners into screen space each frame.</summary>
		[SerializeField]
		private Camera editorCamera;
	
		/// <summary>RectTransform whose world corners define the gameplay camera's normalized screen viewport.</summary>
		[SerializeField]
		private RectTransform viewport;
	
		[SerializeField]
		private AspectRatioFitter aspectRatioFitter;
	
		/// <summary>Aspect ratios indexed by the ViewportAspectRatioSetting; the last entry is the clamped fallback for out-of-range options.</summary>
		[SerializeField]
		private float[] aspectRatios;
	
		private readonly Vector3[] corners = new Vector3[4];
	
		private static bool HasLiveGameplay =>
			Services.Gameplay != null && (!(Services.Gameplay is UnityEngine.Object unityObj) || unityObj != null);

		/// <summary>Pushes the viewport rect and active state to the Gameplay service every frame while gameplay is loaded.</summary>
		private void Update()
		{
			if (HasLiveGameplay)
			{
				viewport.GetWorldCorners(corners);
				Vector3 bottomLeft = editorCamera.WorldToScreenPoint(corners[0]);
				Vector3 topRight = editorCamera.WorldToScreenPoint(corners[2]);
				float xMin = bottomLeft.x / Screen.width;
				float yMin = bottomLeft.y / Screen.height;
				float width = (topRight.x - bottomLeft.x) / Screen.width;
				float height = (topRight.y - bottomLeft.y) / Screen.height;
				Services.Gameplay.SetCameraViewportRect(new Rect(xMin, yMin, width, height));
				Services.Gameplay.SetCameraEnabled(gameObject.activeInHierarchy);
			}
		}
	
		private void OnEnable()
		{
			if (HasLiveGameplay)
			{
				Services.Gameplay.SetCameraEnabled(true);
			}
		}
	
		private void OnDisable()
		{
			if (HasLiveGameplay)
			{
				Services.Gameplay.SetCameraEnabled(false);
			}
		}
	
		/// <summary>Registers the aspect ratio listener and applies the saved aspect ratio on startup.</summary>
		private void Awake()
		{
			Settings.ViewportAspectRatioSetting.OnValueChanged.AddListener(OnAspectRatioSetting);
			int index = Settings.ViewportAspectRatioSetting.Value;
			if (index >= aspectRatios.Length - 1)
			{
				index = aspectRatios.Length - 1;
			}
			aspectRatioFitter.aspectRatio = aspectRatios[index];
		}
	
		private void OnDestroy()
		{
			Settings.ViewportAspectRatioSetting.OnValueChanged.RemoveListener(OnAspectRatioSetting);
		}
	
		/// <summary>Applies the aspect ratio for the selected option, clamping to the last entry when the option is out of range.</summary>
		private void OnAspectRatioSetting(int option)
		{
			int index = aspectRatios.Length - 1;
			if (option < index)
			{
				index = option;
			}
			aspectRatioFitter.aspectRatio = aspectRatios[index];
		}
	}
	
}