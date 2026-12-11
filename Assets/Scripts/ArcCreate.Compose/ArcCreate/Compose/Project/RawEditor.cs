using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay;
using ArcCreate.Utility;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Raw chart text editor that loads a chart file, re-serializes it for editing, and highlights parse faults produced by ChartAnalyzer.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class RawEditor : MonoBehaviour
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private FastInputField inputField;
	
		/// <summary>Maximum chart file size in bytes; larger files keep the editor disabled and show disabledNotify instead.</summary>
		[SerializeField]
		private long maxFileLength = 1000000L;
	
		[SerializeField]
		private GameObject disabledNotify;
	
		[SerializeField]
		private FaultNavigation faultNavigation;
	
		[Header("Components")]
		[SerializeField]
		private GameObject lineHighlightPrefab;
	
		[SerializeField]
		private GameObject scrollHighlightPrefab;
	
		[SerializeField]
		private RectTransform lineHighlightParent;
	
		[SerializeField]
		private RectTransform scrollHighlightParent;
	
		private Pool<LineHighlightComponent> lineHighlightPool;
	
		private Pool<ScrollHighlightComponent> scrollHighlightPool;
	
		private string absoluteMainChartPath;
	
		private string rawChartData;
	
		private readonly ChartAnalyzer analyzer = new ChartAnalyzer();
	
		private bool analyzeOnNextEnable;
	
		private bool loadFromPathOnNextEnable;
	
		private bool reloadOnNextEnable;
	
		/// <summary>Set after the text is edited so the next end-edit applies the pending chart changes.</summary>
		private bool applyChangeOnNextEndEdit;
	
		private CancellationTokenSource cts = new CancellationTokenSource();
	
		public void LoadFromPath(string absoluteMainChartPath)
		{
			this.absoluteMainChartPath = absoluteMainChartPath;
			if (transform.parent.gameObject.activeInHierarchy)
			{
				FileInfo fileInfo = new FileInfo(absoluteMainChartPath);
				if (fileInfo.Length <= maxFileLength)
				{
					gameObject.SetActive(value: true);
					disabledNotify.SetActive(value: false);
					string chartText = File.ReadAllText(absoluteMainChartPath);
					rawChartData = chartText;
					inputField.text = chartText;
					Analyze();
				}
				else
				{
					gameObject.SetActive(value: false);
					disabledNotify.SetActive(value: true);
				}
			}
			else
			{
				loadFromPathOnNextEnable = true;
			}
		}
	
		private void ApplyChanges()
		{
			IAudioControl audio = Services.Gameplay.Audio;
			int audioTiming = audio.AudioTiming;
			RawEditorFileAccess fileAccess = new RawEditorFileAccess(rawChartData, absoluteMainChartPath);
			ChartReader reader = ChartReaderFactory.GetReader(fileAccess, absoluteMainChartPath);
			reader.Parse();
			string directoryName = Path.GetDirectoryName(absoluteMainChartPath);
			gameplayData.LoadChart(reader, directoryName);
			Services.Gameplay.Audio.AudioTiming = audioTiming;
		}
	
		private void Awake()
		{
			Values.OnEditAction += ReloadEditor;
			inputField.onEndEdit.AddListener(OnEndEdit);
			inputField.onValueChanged.AddListener(OnValueChanged);
			inputField.OnScrollVerticalChanged += OnInputFieldScrollVertical;
			inputField.OnScrollHorizontalChanged += OnInputFieldScrollHorizontal;
			inputField.textComponent.horizontalOverflow = HorizontalWrapMode.Overflow;
			inputField.textComponent.verticalOverflow = VerticalWrapMode.Truncate;
			lineHighlightPool = Pools.New<LineHighlightComponent>("RawEditor.LineHighlight", lineHighlightPrefab, lineHighlightParent, 10);
			scrollHighlightPool = Pools.New<ScrollHighlightComponent>("RawEditor.ScrollHighlight", scrollHighlightPrefab, scrollHighlightParent, 10);
		}
	
		private void OnDestroy()
		{
			Values.OnEditAction -= ReloadEditor;
			inputField.onEndEdit.RemoveListener(OnEndEdit);
			inputField.onValueChanged.RemoveListener(OnValueChanged);
			inputField.OnScrollVerticalChanged -= OnInputFieldScrollVertical;
			inputField.OnScrollHorizontalChanged -= OnInputFieldScrollHorizontal;
		}
	
		private void Update()
		{
			if (analyzer.CheckQueue(out ChartFault fault))
			{
				DisplayFault(fault);
			}
		}
	
		private void OnInputFieldScrollVertical(float y)
		{
			Vector2 anchoredPosition = lineHighlightParent.anchoredPosition;
			anchoredPosition.y = y;
			lineHighlightParent.anchoredPosition = anchoredPosition;
		}
	
		private void OnInputFieldScrollHorizontal(float x)
		{
			Vector2 anchoredPosition = lineHighlightParent.anchoredPosition;
			anchoredPosition.x = x;
			lineHighlightParent.anchoredPosition = anchoredPosition;
		}
	
		private void OnEnable()
		{
			if (reloadOnNextEnable)
			{
				if (gameObject.activeInHierarchy)
				{
					RawEventsBuilder rawEventsBuilder = new RawEventsBuilder();
					string fileName = Path.GetFileName(absoluteMainChartPath);
					List<(RawTimingGroup, IEnumerable<RawEvent>)> events = rawEventsBuilder.GetEvents(fileName, requireEditable: false);
					ChartSerializer chartSerializer = new ChartSerializer(null, "");
					string chartText = chartSerializer.WriteToString(absoluteMainChartPath, gameplayData.AudioOffset.Value, gameplayData.TimingPointDensityFactor.Value, events);
					rawChartData = chartText;
					inputField.text = chartText;
					Analyze();
				}
				loadFromPathOnNextEnable = false;
				reloadOnNextEnable = false;
				analyzeOnNextEnable = false;
			}
			if (loadFromPathOnNextEnable)
			{
				LoadFromPath(absoluteMainChartPath);
				loadFromPathOnNextEnable = false;
				analyzeOnNextEnable = false;
			}
			if (analyzeOnNextEnable)
			{
				Analyze();
				analyzeOnNextEnable = false;
			}
			lineHighlightParent.SetAsLastSibling();
		}
	
		private void ReloadEditor()
		{
			if (gameObject.activeInHierarchy)
			{
				RawEventsBuilder rawEventsBuilder = new RawEventsBuilder();
				string fileName = Path.GetFileName(absoluteMainChartPath);
				List<(RawTimingGroup, IEnumerable<RawEvent>)> events = rawEventsBuilder.GetEvents(fileName, requireEditable: false);
				ChartSerializer chartSerializer = new ChartSerializer(null, "");
				string chartText = chartSerializer.WriteToString(absoluteMainChartPath, gameplayData.AudioOffset.Value, gameplayData.TimingPointDensityFactor.Value, events);
				rawChartData = chartText;
				inputField.text = chartText;
				Analyze();
			}
			else
			{
				reloadOnNextEnable = true;
			}
		}
	
		private void UpdateDisplay()
		{
			inputField.text = rawChartData;
			Analyze();
		}
	
		private void Analyze()
		{
			if (gameObject.activeInHierarchy)
			{
				lineHighlightPool.ReturnAll();
				scrollHighlightPool.ReturnAll();
				faultNavigation.Clear();
				analyzer.Stop();
				analyzer.Start(rawChartData, absoluteMainChartPath);
			}
			else
			{
				analyzeOnNextEnable = true;
			}
		}
	
		private void OnEndEdit(string editedChartText)
		{
			if (applyChangeOnNextEndEdit)
			{
				applyChangeOnNextEndEdit = false;
				cts.Cancel();
				cts.Dispose();
				cts = new CancellationTokenSource();
				OnEndEditTask(editedChartText, cts.Token).Forget();
			}
		}
	
		private async UniTask OnEndEditTask(string editedChartText, CancellationToken ct)
		{
			rawChartData = editedChartText;
			ClearHighlights();
			analyzer.Stop();
			analyzer.Start(rawChartData, absoluteMainChartPath);
			while (!analyzer.HasError && !ct.IsCancellationRequested && !analyzer.IsComplete)
			{
				await UniTask.NextFrame();
			}
			if (!analyzer.HasError && !ct.IsCancellationRequested && analyzer.IsComplete)
			{
				ApplyChanges();
			}
		}
	
		private void OnValueChanged(string editedChartText)
		{
			if (gameObject.activeInHierarchy && editedChartText != rawChartData)
			{
				applyChangeOnNextEndEdit = true;
				cts.Cancel();
				cts.Dispose();
				cts = new CancellationTokenSource();
				OnValueChangedTask(editedChartText, cts.Token).Forget();
			}
		}
	
		/// <summary>Debounces text edits by one second before re-analyzing the edited chart data.</summary>
		private async UniTask OnValueChangedTask(string editedChartText, CancellationToken ct)
		{
			bool cancelled = await UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
			if (!cancelled)
			{
				rawChartData = editedChartText;
				ClearHighlights();
				analyzer.Stop();
				analyzer.Start(rawChartData, absoluteMainChartPath);
			}
		}
	
		private void DisplayFault(ChartFault fault)
		{
			LineHighlightComponent lineHighlightComponent = lineHighlightPool.Get();
			lineHighlightComponent.SetPosition(inputField.TextGenerator, inputField.PixelPerUnit, fault.LineNumber, fault.StartCharPos, fault.Length);
			lineHighlightComponent.SetContent(fault.Severity, fault.Description);
			ScrollHighlightComponent scrollHighlightComponent = scrollHighlightPool.Get();
			scrollHighlightComponent.SetPosition(inputField.TextGenerator, fault.LineNumber);
			scrollHighlightComponent.SetSeverity(fault.Severity);
			faultNavigation.RegisterFault(fault);
		}
	
		private void ClearHighlights()
		{
			lineHighlightPool.ReturnAll();
			scrollHighlightPool.ReturnAll();
			faultNavigation.Clear();
		}
	}
	
}