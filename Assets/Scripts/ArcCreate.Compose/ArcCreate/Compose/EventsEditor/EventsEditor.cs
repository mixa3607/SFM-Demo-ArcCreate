using System;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Drives the events editor's three tabbed panels (timing, camera, scenecontrol), highlighting the active tab and gating interaction on the selected timing group's editability.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class EventsEditor : MonoBehaviour
	{
		[SerializeField]
		private CanvasGroup canvasGroup;
	
		/// <summary>Image tint applied to the tab button of the currently visible section.</summary>
		[SerializeField]
		private Color highlightColor;
	
		/// <summary>Image tint applied to inactive tab buttons.</summary>
		[SerializeField]
		private Color normalColor;
	
		[SerializeField]
		private Button showTimingButton;
	
		[SerializeField]
		private Image showTimingImage;
	
		[SerializeField]
		private GameObject timingSection;
	
		[SerializeField]
		private Button showCameraButton;
	
		[SerializeField]
		private Image showCameraImage;
	
		[SerializeField]
		private GameObject cameraSection;
	
		[SerializeField]
		private Button showScenecontrolButton;
	
		[SerializeField]
		private Image showScenecontrolImage;
	
		[SerializeField]
		private GameObject scenecontrolSection;
	
		private void Awake()
		{
			showTimingButton.onClick.AddListener(OnShowTiming);
			showCameraButton.onClick.AddListener(OnShowCamera);
			showScenecontrolButton.onClick.AddListener(OnShowScenecontrol);
			Values.EditingTimingGroup.OnValueChange += OnTimingGroup;
			timingSection.SetActive(value: true);
			cameraSection.SetActive(value: false);
			scenecontrolSection.SetActive(value: false);
			showTimingImage.color = highlightColor;
			showCameraImage.color = normalColor;
			showScenecontrolImage.color = normalColor;
		}
	
		/// <summary>When Values.EditingTimingGroup changes, disables the canvas group's interaction unless the selected timing group's properties are marked Editable.</summary>
		private void OnTimingGroup(int tg)
		{
			IChartControl chart = Services.Gameplay.Chart;
			TimingGroup timingGroup = chart.GetTimingGroup(tg);
			canvasGroup.interactable = timingGroup.GroupProperties.Editable;
		}
	
		private void OnDestroy()
		{
			showTimingButton.onClick.RemoveListener(OnShowTiming);
			showCameraButton.onClick.RemoveListener(OnShowCamera);
			showScenecontrolButton.onClick.RemoveListener(OnShowScenecontrol);
			Values.EditingTimingGroup.OnValueChange -= OnTimingGroup;
		}
	
		private void OnShowTiming()
		{
			timingSection.SetActive(value: true);
			cameraSection.SetActive(value: false);
			scenecontrolSection.SetActive(value: false);
			showTimingImage.color = highlightColor;
			showCameraImage.color = normalColor;
			showScenecontrolImage.color = normalColor;
		}
	
		private void OnShowCamera()
		{
			timingSection.SetActive(value: false);
			cameraSection.SetActive(value: true);
			scenecontrolSection.SetActive(value: false);
			showTimingImage.color = normalColor;
			showCameraImage.color = highlightColor;
			showScenecontrolImage.color = normalColor;
		}
	
		private void OnShowScenecontrol()
		{
			timingSection.SetActive(value: false);
			cameraSection.SetActive(value: false);
			scenecontrolSection.SetActive(value: true);
			showTimingImage.color = normalColor;
			showCameraImage.color = normalColor;
			showScenecontrolImage.color = highlightColor;
		}
	}
	
}