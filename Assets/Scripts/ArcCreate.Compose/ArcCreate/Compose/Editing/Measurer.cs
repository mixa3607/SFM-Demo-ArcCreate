using System.Collections.Generic;
using ArcCreate.Compose.Cursor;
using ArcCreate.Compose.Grid;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay.Data;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Editing
{
	/// <summary>Editor tool in the "Measure" scope that tracks the cursor timing, finds the single selected arc spanning it, and copies rounded timing/x/y values to the system clipboard.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Measure")]
	public class Measurer : MonoBehaviour
	{
		[SerializeField]
		private RectTransform rect;
	
		[SerializeField]
		private RectTransform parentRect;
	
		/// <summary>Screen-space offset applied to the window's anchored position so the panel follows the mouse without covering the cursor.</summary>
		[SerializeField]
		private Vector2 delta;
	
		[SerializeField]
		private Button timingButton;
	
		[SerializeField]
		private Button positionButton;
	
		[SerializeField]
		private Button xButton;
	
		[SerializeField]
		private Button yButton;
	
		[SerializeField]
		private TMP_Text timingText;
	
		[SerializeField]
		private TMP_Text positionText;
	
		[SerializeField]
		private TMP_Text xText;
	
		[SerializeField]
		private TMP_Text yText;
	
		/// <summary>Snapshot of the arc-type notes from the current selection, taken each time the measurer opens.</summary>
		private readonly List<Arc> selectedArcs = new List<Arc>();
	
		private int currentTiming;
	
		private float currentX;
	
		private float currentY;
	
		/// <summary>Set by any copy button so the outer interaction loop exits and hides the window.</summary>
		private bool actionButtonPressed;
	
		/// <summary>Runs the measurer interaction loop, feeding cursor timing updates to the readout until a copy/confirm/close subaction ends the session.</summary>
		[EditorAction("Start", false, new string[] { "e" })]
		[RequireGameplayLoaded]
		[SubAction("CopyTiming", false, new string[] { "t" })]
		[SubAction("CopyPosition", false, new string[] { "c" })]
		[SubAction("CopyX", false, new string[] { "x" })]
		[SubAction("CopyY", false, new string[] { "y" })]
		[SubAction("Confirm", false, new string[] { "<mouse1>" })]
		[SubAction("Restart", false, new string[] { "e" })]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[SubAction("Close", false, new string[] { "<mouse1>", "<esc>" })]
		[KeybindHint("CopyTiming", Priority = 2004)]
		[KeybindHint("CopyPosition", Priority = 2003)]
		[KeybindHint("CopyX", Priority = 2002)]
		[KeybindHint("CopyY", Priority = 2001)]
		[KeybindHint(null, Priority = 2000)]
		[KeybindHint("Confirm", Priority = 999999)]
		[KeybindHint("Cancel", Priority = 999998)]
		[KeybindHint("Restart", Exclude = true)]
		[KeybindHint("Close", Exclude = true)]
		[WhitelistScopes(new[] { typeof(CursorService), typeof(GridService), typeof(TimelineService) })]
		public async UniTask OpenMeasurer(EditorAction editorAction)
		{
			SubAction copyTiming = editorAction.GetSubAction("CopyTiming");
			SubAction copyPosition = editorAction.GetSubAction("CopyPosition");
			SubAction copyX = editorAction.GetSubAction("CopyX");
			SubAction copyY = editorAction.GetSubAction("CopyY");
			SubAction confirm = editorAction.GetSubAction("Confirm");
			SubAction cancel = editorAction.GetSubAction("Cancel");
			SubAction restart = editorAction.GetSubAction("Restart");
			SubAction close = editorAction.GetSubAction("Close");
	
			bool exited = false;
			while (!exited)
			{
				rect.gameObject.SetActive(true);
				selectedArcs.Clear();
				foreach (Note note in Services.Selection.SelectedNotes)
				{
					if (note is Arc arc)
					{
						selectedArcs.Add(arc);
					}
				}
	
				_ = confirm.WasExecuted;
				_ = cancel.WasExecuted;
				_ = await Services.Cursor.RequestTimingSelection(confirm, cancel, UpdateWindow);
				await UniTask.NextFrame();
				_ = close.WasExecuted;
	
				while (true)
				{
					if (copyTiming.WasExecuted && timingButton.gameObject.activeSelf)
					{
						GUIUtility.systemCopyBuffer = currentTiming.ToString();
						rect.gameObject.SetActive(false);
						Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyTiming"));
						actionButtonPressed = true;
					}
	
					if (copyPosition.WasExecuted && positionButton.gameObject.activeSelf)
					{
						GUIUtility.systemCopyBuffer = string.Format("{0},{1}", currentX, currentY);
						rect.gameObject.SetActive(false);
						Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyPosition"));
						actionButtonPressed = true;
					}
	
					if (copyX.WasExecuted && xButton.gameObject.activeSelf)
					{
						GUIUtility.systemCopyBuffer = currentX.ToString();
						rect.gameObject.SetActive(false);
						Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyX"));
						actionButtonPressed = true;
					}
	
					if (copyY.WasExecuted && yButton.gameObject.activeSelf)
					{
						GUIUtility.systemCopyBuffer = currentY.ToString();
						rect.gameObject.SetActive(false);
						Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyY"));
						actionButtonPressed = true;
					}
	
					if (restart.WasExecuted)
					{
						break;
					}
	
					if (close.WasExecuted && EventSystem.current.currentSelectedGameObject == null)
					{
						exited = true;
						break;
					}
	
					if (actionButtonPressed)
					{
						exited = true;
						break;
					}
	
					await UniTask.NextFrame();
				}
			}
	
			actionButtonPressed = false;
			rect.gameObject.SetActive(false);
		}
	
		public void CloseMeasurer()
		{
			rect.gameObject.SetActive(false);
		}
	
		/// <summary>Refreshes the readout for the given cursor timing, enabling the position buttons only when exactly one selected arc spans that timing.</summary>
		private void UpdateWindow(int timing)
		{
			timingText.text = timing.ToString();
			currentTiming = timing;
	
			Arc selectedArc = null;
			for (int i = 0; i < selectedArcs.Count; i++)
			{
				Arc arc = selectedArcs[i];
				if (arc.Timing <= timing && timing <= arc.EndTiming)
				{
					if (selectedArc != null)
					{
						selectedArc = null;
						break;
					}
	
					selectedArc = arc;
				}
			}
	
			positionButton.gameObject.SetActive(selectedArc != null);
			xButton.gameObject.SetActive(selectedArc != null);
			yButton.gameObject.SetActive(selectedArc != null);
	
			if (selectedArc != null)
			{
				float x = selectedArc.ArcXAt(timing);
				float y = selectedArc.ArcYAt(timing);
				currentX = Mathf.Round(x * 1000f) / 1000f;
				currentY = Mathf.Round(y * 1000f) / 1000f;
	
				positionText.text = string.Format("{0},{1}", currentX, currentY);
				xText.text = currentX.ToString();
				yText.text = currentY.ToString();
			}
	
			RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, Input.mousePosition, null, out Vector2 localPoint);
			rect.anchoredPosition = delta + localPoint;
		}
	
		private void Awake()
		{
			timingButton.onClick.AddListener(CopyTimingToClipboard);
			positionButton.onClick.AddListener(CopyPositionToClipboard);
			xButton.onClick.AddListener(CopyXToClipboard);
			yButton.onClick.AddListener(CopyYToClipboard);
		}
	
		private void OnDestroy()
		{
			timingButton.onClick.RemoveListener(CopyTimingToClipboard);
			positionButton.onClick.RemoveListener(CopyPositionToClipboard);
			xButton.onClick.RemoveListener(CopyXToClipboard);
			yButton.onClick.RemoveListener(CopyYToClipboard);
		}
	
		private void CopyTimingToClipboard()
		{
			if (timingButton.gameObject.activeSelf)
			{
				GUIUtility.systemCopyBuffer = currentTiming.ToString();
				rect.gameObject.SetActive(false);
				Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyTiming"));
				actionButtonPressed = true;
			}
		}
	
		private void CopyPositionToClipboard()
		{
			if (positionButton.gameObject.activeSelf)
			{
				GUIUtility.systemCopyBuffer = string.Format("{0},{1}", currentX, currentY);
				rect.gameObject.SetActive(false);
				Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyPosition"));
				actionButtonPressed = true;
			}
		}
	
		private void CopyXToClipboard()
		{
			if (xButton.gameObject.activeSelf)
			{
				GUIUtility.systemCopyBuffer = currentX.ToString();
				rect.gameObject.SetActive(false);
				Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyX"));
				actionButtonPressed = true;
			}
		}
	
		private void CopyYToClipboard()
		{
			if (yButton.gameObject.activeSelf)
			{
				GUIUtility.systemCopyBuffer = currentY.ToString();
				rect.gameObject.SetActive(false);
				Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Measurer.CopyY"));
				actionButtonPressed = true;
			}
		}
	}
	
}