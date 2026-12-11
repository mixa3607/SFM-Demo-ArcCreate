using System;
using ArcCreate.Compose.Components;
using ArcCreate.Gameplay.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class ArcTypePickerWindow : MonoBehaviour
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private GameObject window;

	[SerializeField]
	private RectTransform canvasRect;

	[SerializeField]
	private float minDistanceFromBorder;

	[SerializeField]
	private OptionsPanel optionsPanel;

	private RectTransform rect;

	private ArcLineType type;

	public Action<ArcLineType> OnTypeChanged { get; set; }

	public object Owner { get; private set; }

	public ArcLineType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
			optionsPanel.SetValueWithoutNotify(value.ToLineTypeString());
			OnTypeChanged?.Invoke(type);
		}
	}

	public void OpenAt(Vector2 screenPosition, ArcLineType? setType, object caller)
	{
		window.SetActive(value: true);
		Owner = caller;
		EventSystem.current.SetSelectedGameObject(gameObject);
		if (setType.HasValue)
		{
			ArcLineType value = setType.Value;
			type = value;
			optionsPanel.SetValueWithoutNotify(value.ToLineTypeString());
		}
		else
		{
			optionsPanel.SetValueWithoutNotify(null);
		}

		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out var localPoint);

		float canvasWidth = canvasRect.rect.width;
		float canvasHeight = canvasRect.rect.height;
		float rectWidth = rect.rect.width;
		float rectHeight = rect.rect.height;
		Vector2 pivot = rect.pivot;

		float minX = (-0.5f * canvasWidth + minDistanceFromBorder) + pivot.x * rectWidth;
		float maxX = (0.5f * canvasWidth - minDistanceFromBorder) - (1f - pivot.x) * rectWidth;
		float minY = (-0.5f * canvasHeight + minDistanceFromBorder) + pivot.y * rectHeight;
		float maxY = (0.5f * canvasHeight - minDistanceFromBorder) - (1f - pivot.y) * rectHeight;

		Vector2 anchoredPosition = new Vector2(
			Mathf.Clamp(localPoint.x, minX, maxX),
			Mathf.Clamp(localPoint.y, minY, maxY));
		rect.anchoredPosition = anchoredPosition;
	}

	public void SetTypeWithoutNotify(ArcLineType value)
	{
		type = value;
		optionsPanel.SetValueWithoutNotify(value.ToLineTypeString());
	}

	private void CloseWindow()
	{
		window.SetActive(value: false);
	}

	private void Awake()
	{
		optionsPanel.OnSelect += OnOptionsPanel;
		rect = window.GetComponent<RectTransform>();
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		closeButton.onClick.AddListener(CloseWindow);
	}

	private void OnDestroy()
	{
		optionsPanel.OnSelect -= OnOptionsPanel;
		closeButton.onClick.RemoveListener(CloseWindow);
	}

	private void OnOptionsPanel(string typeString)
	{
		ArcLineType arcLineType = typeString.ToArcLineType();
		type = arcLineType;
		optionsPanel.SetValueWithoutNotify(arcLineType.ToLineTypeString());
		OnTypeChanged?.Invoke(type);
		window.SetActive(value: false);
	}
}
