using System;
using System.Collections.Generic;
using System.Linq;
using DynamicPanels;
using Google.MaterialDesign.Icons;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Owns the DynamicPanels custom-layout picker: persists named canvas layouts and the lock toggle in PlayerPrefs and spawns a PanelLayoutRow per saved layout.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 1)]
	public class PanelLayoutManager : MonoBehaviour, IItemNameDialogConsumer
	{
		/// <summary>PlayerPrefs key holding the JSON map of layout name to base64-serialized canvas data.</summary>
		private const string PlayerPrefKey = "Compose.CustomPanelLayout";
	
		/// <summary>PlayerPrefs key holding the panel-layout lock flag as an int (0 or 1).</summary>
		private const string PlayerPrefLayoutLockKey = "Compose.PanelLayoutLock";
	
		[SerializeField]
		private Button togglePickerButton;
	
		[SerializeField]
		private GameObject picker;
	
		[SerializeField]
		private DynamicPanelsCanvas canvas;
	
		[SerializeField]
		private Button defaultLayoutButton;
	
		[SerializeField]
		private Button saveLayoutButton;
	
		[SerializeField]
		private SaveItemNameDialog saveLayoutDialog;
	
		[SerializeField]
		private GameObject customLayoutRowPrefab;
	
		[SerializeField]
		private Transform customLayoutRowsParent;
	
		[SerializeField]
		private Toggle layoutLockToggle;
	
		[SerializeField]
		private MaterialIcon layoutLockIcon;
	
		private readonly List<PanelLayoutRow> rows = new List<PanelLayoutRow>();
	
		private Dictionary<string, byte[]> customLayouts = new Dictionary<string, byte[]>();
	
		private byte[] defaultLayoutData;
		private bool isQuitting;
	
		bool IItemNameDialogConsumer.IsValidName(string layoutName, out string reason)
		{
			if (customLayouts.ContainsKey(layoutName))
			{
				reason = I18n.S("Compose.Dialog.PanelLayout.DuplicateError");
				return false;
			}
			reason = string.Empty;
			return true;
		}
	
		void IItemNameDialogConsumer.SaveItem(string label)
		{
			byte[] serializedLayout = PanelSerialization.SerializeCanvasToArray(canvas);
			customLayouts.Add(label, serializedLayout);
			PanelLayoutRow component = UnityEngine.Object.Instantiate(customLayoutRowPrefab, customLayoutRowsParent).GetComponent<PanelLayoutRow>();
			rows.Add(component);
			component.SetData(this, serializedLayout, label);
		}
	
		internal void Remove(string label)
		{
			customLayouts.Remove(label);
			foreach (PanelLayoutRow row in rows)
			{
				if (row.Label == label)
				{
					UnityEngine.Object.Destroy(row.gameObject);
				}
			}
			rows.RemoveAll(layoutRow => layoutRow.Label == label);
		}
	
		/// <summary>Applies the given serialized canvas layout, restoring the previous layout if deserialization throws.</summary>
		internal void Select(byte[] data)
		{
			byte[] previousLayout = PanelSerialization.SerializeCanvasToArray(canvas);
			try
			{
				PanelSerialization.DeserializeCanvasFromArray(canvas, data);
			}
			catch (Exception e)
			{
				Debug.LogError(e);
				PanelSerialization.DeserializeCanvasFromArray(canvas, previousLayout);
			}
		}
	
		private void Awake()
		{
			defaultLayoutButton.onClick.AddListener(SetDefaultLayout);
			saveLayoutButton.onClick.AddListener(OnSaveLayoutButton);
			togglePickerButton.onClick.AddListener(TogglePicker);
			Application.quitting += SaveLayoutForNextSession;
			customLayouts = LoadCustomLayouts();
			foreach (KeyValuePair<string, byte[]> pair in customLayouts)
			{
				PanelLayoutRow component = UnityEngine.Object.Instantiate(customLayoutRowPrefab, customLayoutRowsParent).GetComponent<PanelLayoutRow>();
				rows.Add(component);
				component.SetData(this, pair.Value, pair.Key);
			}
			Application.quitting += SaveLayoutLockState;
			layoutLockToggle.onValueChanged.AddListener(ToggleLock);
			layoutLockToggle.isOn = LoadLayoutLockState();
			PanelNotificationCenter.OnStartedDraggingTab += OnTabDragStarted;
		}
	
		private void OnDestroy()
		{
			if (defaultLayoutButton != null) defaultLayoutButton.onClick.RemoveListener(SetDefaultLayout);
			if (saveLayoutButton != null) saveLayoutButton.onClick.RemoveListener(OnSaveLayoutButton);
			if (togglePickerButton != null) togglePickerButton.onClick.RemoveListener(TogglePicker);
			Application.quitting -= SaveLayoutForNextSession;
			if (!isQuitting && canvas != null && canvas.RectTransform != null)
			{
				PanelSerialization.SerializeCanvas(canvas);
			}
			if (customLayouts != null)
			{
				SaveCustomLayouts(customLayouts);
			}
			if (layoutLockToggle != null) layoutLockToggle.onValueChanged.RemoveListener(ToggleLock);
			PanelNotificationCenter.OnStartedDraggingTab -= OnTabDragStarted;
			Application.quitting -= SaveLayoutLockState;
			if (layoutLockToggle != null) SaveLayoutLockState();
		}
	
		/// <summary>Swaps the lock icon glyph and dims it to 75% shade when the layout lock is off.</summary>
		private void ToggleLock(bool isOn)
		{
			layoutLockIcon.iconUnicode = (isOn ? "e899" : "e898");
			float shade = (isOn ? 1f : 0.75f);
			layoutLockIcon.color = new Color(shade, shade, shade, 1f);
		}
	
		private void OnTabDragStarted(PanelTab tab)
		{
			if (tab != null && tab.Panel != null)
			{
				if (layoutLockToggle.isOn)
				{
					PanelManager instance = PanelManager.Instance;
					instance.CancelDraggingPanel();
				}
			}
		}
	
		private void TogglePicker()
		{
			picker.SetActive(!picker.activeSelf);
		}
	
		private void Start()
		{
			defaultLayoutData = PanelSerialization.SerializeCanvasToArray(canvas);
			PanelSerialization.DeserializeCanvas(canvas);
		}
	
		private void OnSaveLayoutButton()
		{
			TMP_InputField labelInput = saveLayoutDialog.GetComponentInChildren<TMP_InputField>(true);
			if (labelInput != null)
			{
				labelInput.text = string.Empty;
			}
			saveLayoutDialog.Open(this);
		}
	
		private void SetDefaultLayout()
		{
			PanelSerialization.DeserializeCanvasFromArray(canvas, defaultLayoutData);
		}
	
		private void SaveLayoutForNextSession()
		{
			isQuitting = true;
			if (canvas != null && canvas.RectTransform != null)
			{
				PanelSerialization.SerializeCanvas(canvas);
			}
		}
	
		private void LoadLayoutFromLastSession()
		{
			PanelSerialization.DeserializeCanvas(canvas);
		}
	
		private Dictionary<string, byte[]> LoadCustomLayouts()
		{
			string json = PlayerPrefs.GetString(PlayerPrefKey, null);
			if (!string.IsNullOrEmpty(json))
			{
				Dictionary<string, string> serializedLayouts = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
				if (serializedLayouts != null)
				{
					return serializedLayouts.ToDictionary(pair => pair.Key, pair => Convert.FromBase64String(pair.Value));
				}
			}
			return new Dictionary<string, byte[]>();
		}
	
		private void SaveCustomLayouts(Dictionary<string, byte[]> customLayouts)
		{
			Dictionary<string, string> serializedLayouts = customLayouts.ToDictionary(pair => pair.Key, pair => Convert.ToBase64String(pair.Value));
			PlayerPrefs.SetString(PlayerPrefKey, JsonConvert.SerializeObject(serializedLayouts));
		}
	
		private bool LoadLayoutLockState()
		{
			return Convert.ToBoolean(PlayerPrefs.GetInt(PlayerPrefLayoutLockKey));
		}
	
		private void SaveLayoutLockState()
		{
			PlayerPrefs.SetInt(PlayerPrefLayoutLockKey, layoutLockToggle.isOn ? 1 : 0);
		}
	}
	
}