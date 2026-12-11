using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>Two-handle timeline range selector that forwards the ordered min/max timing of its markers as OnValueChanged/OnEndEdit events.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class MarkerRange : MonoBehaviour
	{
		[SerializeField]
		private Marker marker1;
	
		[SerializeField]
		private Marker marker2;
	
		[SerializeField]
		private RectTransform area;
	
		private RectTransform marker1Rect;
	
		private RectTransform marker2Rect;
	
		public event Action<int, int> OnValueChanged;
	
		public event Action<int, int> OnEndEdit;
	
		public int Timing
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}
	
		public int EndTiming
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			private set;
		}
	
		/// <summary>Places both markers at the given timings and syncs the highlight area between them when the range is visible.</summary>
		public void SetTiming(int timing, int endTiming)
		{
			EndTiming = endTiming;
			Timing = timing;
			marker1.SetTiming(timing);
			marker2.SetTiming(endTiming);
			if (base.gameObject.activeInHierarchy)
			{
				float min = Mathf.Min(marker1Rect.anchoredPosition.x, marker2Rect.anchoredPosition.x);
				float max = Mathf.Max(marker1Rect.anchoredPosition.x, marker2Rect.anchoredPosition.x);
				area.anchoredPosition = new Vector2(min, area.anchoredPosition.y);
				area.sizeDelta = new Vector2(max - min, area.sizeDelta.y);
			}
		}
	
		private void Awake()
		{
			marker1.OnValueChanged += OnMarker;
			marker2.OnValueChanged += OnMarker;
			marker1.OnEndEdit += OnMarkerDebounced;
			marker2.OnEndEdit += OnMarkerDebounced;
			marker1Rect = marker1.GetComponent<RectTransform>();
			marker2Rect = marker2.GetComponent<RectTransform>();
		}
	
		private void OnDestroy()
		{
			marker1.OnValueChanged -= OnMarker;
			marker2.OnValueChanged -= OnMarker;
			marker1.OnEndEdit -= OnMarkerDebounced;
			marker2.OnEndEdit -= OnMarkerDebounced;
		}
	
		private void OnMarker(Marker sourceMarker, int sourceTiming)
		{
			int audioTiming1 = marker1.UseChartTiming ? marker1.ChartTiming : marker1.AudioTiming;
			int audioTiming2 = marker2.UseChartTiming ? marker2.ChartTiming : marker2.AudioTiming;
			int timing = Mathf.Min(audioTiming1, audioTiming2);
			int endTiming = Mathf.Max(audioTiming1, audioTiming2);
			Timing = timing;
			EndTiming = endTiming;
			OnValueChanged?.Invoke(timing, endTiming);
		}
	
		/// <summary>Fires OnEndEdit once a marker drag/edit finishes, so consumers only react to settled range values.</summary>
		private void OnMarkerDebounced(Marker sourceMarker, int sourceTiming)
		{
			int audioTiming1 = marker1.UseChartTiming ? marker1.ChartTiming : marker1.AudioTiming;
			int audioTiming2 = marker2.UseChartTiming ? marker2.ChartTiming : marker2.AudioTiming;
			int timing = Mathf.Min(audioTiming1, audioTiming2);
			int endTiming = Mathf.Max(audioTiming1, audioTiming2);
			Timing = timing;
			EndTiming = endTiming;
			OnEndEdit?.Invoke(timing, endTiming);
		}
	
		private void UpdateTiming()
		{
			int audioTiming1 = marker1.UseChartTiming ? marker1.ChartTiming : marker1.AudioTiming;
			int audioTiming2 = marker2.UseChartTiming ? marker2.ChartTiming : marker2.AudioTiming;
			Timing = Mathf.Min(audioTiming1, audioTiming2);
			EndTiming = Mathf.Max(audioTiming1, audioTiming2);
		}
	
		private void Update()
		{
			float min = Mathf.Min(marker1Rect.anchoredPosition.x, marker2Rect.anchoredPosition.x);
			float max = Mathf.Max(marker1Rect.anchoredPosition.x, marker2Rect.anchoredPosition.x);
			area.anchoredPosition = new Vector2(min, area.anchoredPosition.y);
			area.sizeDelta = new Vector2(max - min, area.sizeDelta.y);
		}
	}
	
}