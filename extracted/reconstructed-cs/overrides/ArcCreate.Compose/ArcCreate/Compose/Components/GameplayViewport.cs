using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class GameplayViewport : MonoBehaviour
{
	[SerializeField]
	private Camera editorCamera;

	[SerializeField]
	private RectTransform viewport;

	[SerializeField]
	private AspectRatioFitter aspectRatioFitter;

	[SerializeField]
	private float[] aspectRatios;

	private readonly Vector3[] corners = new Vector3[4];

	private void Update()
	{
		if (Services.Gameplay != null)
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
		if (Services.Gameplay != null)
		{
			Services.Gameplay.SetCameraEnabled(true);
		}
	}

	private void OnDisable()
	{
		if (Services.Gameplay != null)
		{
			Services.Gameplay.SetCameraEnabled(false);
		}
	}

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
