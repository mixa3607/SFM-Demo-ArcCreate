using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Table row that edits a single scenecontrol event's timing and arguments, committing changes through the history service.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class ScenecontrolRow : Row<ScenecontrolEvent>, IPointerClickHandler, IEventSystemHandler
	{
		[SerializeField]
		private GameObject highlight;
	
		[SerializeField]
		private GameObject highlightTiming;
	
		[SerializeField]
		private RectTransform fieldTransform;
	
		[SerializeField]
		private GameObject fieldPrefab;
	
		[SerializeField]
		private TMP_InputField timingField;
	
		[SerializeField]
		private RectTransform timingRect;
	
		/// <summary>Fraction of the row width reserved for the timing input when the event has arguments.</summary>
		[SerializeField]
		private float timingFieldRatio = 0.2f;
	
		private readonly List<TMP_InputField> fields = new List<TMP_InputField>();
	
		/// <summary>Total horizontal overflow of the argument fields, used to translate them when the table's scrollbar moves.</summary>
		private float scrollableLength;
	
		public override bool Highlighted
		{
			get
			{
				return highlight.activeSelf;
			}
			set
			{
				highlight.SetActive(value);
				highlightTiming.SetActive(value);
			}
		}
	
		public void OnPointerClick(PointerEventData eventData)
		{
			if (Reference != null)
			{
				Table.Selected = Reference;
			}
		}
	
		public override void RemoveReference()
		{
			Reference = null;
			highlight.SetActive(value: false);
			timingField.gameObject.SetActive(value: false);
			foreach (TMP_InputField field in fields)
			{
				field.gameObject.SetActive(value: false);
			}
		}
	
		public override void SetInteractable(bool interactable)
		{
			timingField.interactable = interactable;
			foreach (TMP_InputField field in fields)
			{
				field.interactable = interactable;
			}
			if (!interactable)
			{
				highlight.SetActive(value: false);
			}
		}
	
		/// <summary>Rebuilds one input field per event argument and sizes the timing field to share the row width.</summary>
		public void SetupFields(int paramCount, int maxNumVisibleFields)
		{
			foreach (TMP_InputField field in fields)
			{
				field.onEndEdit.RemoveAllListeners();
				field.onSelect.RemoveAllListeners();
				UnityEngine.Object.Destroy(field.gameObject);
			}
			fields.Clear();
			float ratio = ((paramCount != 0) ? timingFieldRatio : 1f);
			timingRect.anchorMin = Vector2.zero;
			timingRect.anchorMax = new Vector2(ratio, 1f);
			timingRect.offsetMin = Vector2.zero;
			timingRect.offsetMax = Vector2.zero;
			if (paramCount > 0)
			{
				float fieldWidth = Mathf.Max((1f - timingFieldRatio) / (float)maxNumVisibleFields, (1f - timingFieldRatio) / (float)paramCount);
				scrollableLength = (float)paramCount * fieldWidth - 1f + ratio;
				for (int i = 0; i < paramCount; i++)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(fieldPrefab, fieldTransform);
					RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
					rectTransform.anchorMin = new Vector2((float)i * fieldWidth + timingFieldRatio, 0f);
					rectTransform.anchorMax = new Vector2((float)(i + 1) * fieldWidth + timingFieldRatio, 1f);
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
					TMP_InputField inputField = gameObject.GetComponent<TMP_InputField>();
					inputField.onEndEdit.AddListener(OnEndEdit);
					inputField.onSelect.AddListener(OnFieldSelect);
					fields.Add(inputField);
				}
			}
			SetInteractable(timingField.interactable);
		}
	
		public void SetFieldOffsetX(float x)
		{
			fieldTransform.anchorMin = new Vector2((0f - x) * scrollableLength, 0f);
			fieldTransform.anchorMax = new Vector2(1f - x * scrollableLength, 1f);
		}
	
		public override void SetReference(ScenecontrolEvent datum)
		{
			Reference = datum;
			ScenecontrolTable table = Table as ScenecontrolTable;
			SetupFields(table.ArgCount, table.MaxNumVisibleFields);
			timingField.gameObject.SetActive(value: true);
			if (Reference == null)
			{
				foreach (TMP_InputField field in fields)
				{
					field.text = "";
				}
				timingField.text = "";
				return;
			}
			for (int i = 0; i < fields.Count; i++)
			{
				TMP_InputField inputField = fields[i];
				inputField.text = ((i < Reference.Arguments.Count) ? Reference.Arguments[i].ToString() : "0");
			}
			timingField.text = Reference.Timing.ToString();
		}
	
		/// <summary>Parses edited timing/arguments and, if they differ from the reference, applies the edit as a history command.</summary>
		private void RegisterChange(int timing, string[] args)
		{
			ScenecontrolEvent newValue = (ScenecontrolEvent)Reference.Clone();
			bool timingChanged = timing != newValue.Timing;
			bool argumentsChanged = args.Length != newValue.Arguments.Count;
			if (!argumentsChanged)
			{
				for (int i = 0; i < args.Length; i++)
				{
					if (args[i] != newValue.Arguments[i].ToString())
					{
						argumentsChanged = true;
						break;
					}
				}
			}
			if (timingChanged || argumentsChanged)
			{
				List<object> newArguments = new List<object>();
				foreach (string rawArg in args)
				{
					object parsedArg = rawArg;
					if (Evaluator.TryFloat(rawArg, out float value))
					{
						parsedArg = value;
					}
					newArguments.Add(parsedArg);
				}
				newValue.Arguments = newArguments;
				newValue.Timing = timing;
				Services.History.AddCommand(new EventCommand(I18n.S("Compose.Notify.History.EditScenecontrol"), null, null, new List<(ArcEvent, ArcEvent)>
				{
					(Reference, newValue)
				}));
			}
			for (int j = 0; j < args.Length; j++)
			{
				fields[j].text = newValue.Arguments[j].ToString();
			}
			timingField.text = timing.ToString();
		}
	
		private void OnEndEdit(string editedText)
		{
			if (Evaluator.TryInt(timingField.text, out int timing))
			{
				string[] args = fields.Select((TMP_InputField field) => field.text).ToArray();
				RegisterChange(timing, args);
			}
		}
	
		private void OnFieldSelect(string selectedText)
		{
			Table.Selected = Reference;
		}
	
		private void Awake()
		{
			timingField.onEndEdit.AddListener(OnEndEdit);
			timingField.onSelect.AddListener(OnFieldSelect);
		}
	
		private void OnDestroy()
		{
			timingField.onEndEdit.RemoveListener(OnEndEdit);
			timingField.onSelect.RemoveListener(OnFieldSelect);
			foreach (TMP_InputField field in fields)
			{
				field.onEndEdit.RemoveAllListeners();
				field.onSelect.RemoveAllListeners();
			}
		}
	}
	
}