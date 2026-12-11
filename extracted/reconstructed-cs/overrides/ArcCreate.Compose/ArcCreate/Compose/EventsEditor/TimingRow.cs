using System.Collections.Generic;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class TimingRow : Row<TimingEvent>
{
	[SerializeField]
	private GameObject highlight;

	[SerializeField]
	private TMP_InputField timingField;

	[SerializeField]
	private TMP_InputField bpmField;

	[SerializeField]
	private TMP_InputField divisorField;

	public override bool Highlighted
	{
		get
		{
			return highlight.activeSelf;
		}
		set
		{
			highlight.SetActive(value);
		}
	}

	public override void RemoveReference()
	{
		Reference = null;
		timingField.SetTextWithoutNotify(string.Empty);
		bpmField.SetTextWithoutNotify(string.Empty);
		divisorField.SetTextWithoutNotify(string.Empty);
		highlight.SetActive(false);
	}

	public override void SetInteractable(bool interactable)
	{
		timingField.interactable = interactable && (Reference == null || Reference.Timing != 0);
		bpmField.interactable = interactable;
		divisorField.interactable = interactable;
		if (!interactable)
		{
			highlight.SetActive(false);
		}
	}

	public override void SetReference(TimingEvent datum)
	{
		Reference = datum;
		timingField.SetTextWithoutNotify(datum.Timing.ToString());
		bpmField.SetTextWithoutNotify(datum.Bpm.ToString());
		divisorField.SetTextWithoutNotify(datum.Divisor.ToString());
		timingField.interactable = datum.Timing != 0;
	}

	private void Awake()
	{
		timingField.onEndEdit.AddListener(OnField);
		bpmField.onEndEdit.AddListener(OnField);
		divisorField.onEndEdit.AddListener(OnField);
		timingField.onSelect.AddListener(OnFieldSelect);
		bpmField.onSelect.AddListener(OnFieldSelect);
		divisorField.onSelect.AddListener(OnFieldSelect);
	}

	private void OnDestroy()
	{
		timingField.onEndEdit.RemoveListener(OnField);
		bpmField.onEndEdit.RemoveListener(OnField);
		divisorField.onEndEdit.RemoveListener(OnField);
		timingField.onSelect.RemoveListener(OnFieldSelect);
		bpmField.onSelect.RemoveListener(OnFieldSelect);
		divisorField.onSelect.RemoveListener(OnFieldSelect);
	}

	private void OnFieldSelect(string arg)
	{
		Table.Selected = Reference;
	}

	private void OnField(string arg)
	{
		if (Evaluator.TryInt(timingField.text, out int timing)
			&& Evaluator.TryFloat(bpmField.text, out float bpm)
			&& Evaluator.TryFloat(divisorField.text, out float divisor))
		{
			TimingEvent reference = Reference;
			if (timing != reference.Timing
				|| bpm != reference.Bpm
				|| divisor != reference.Divisor)
			{
				TimingEvent timingEvent = new TimingEvent
				{
					Timing = reference.Timing != 0 ? (timing == 0 ? 1 : timing) : 0,
					Bpm = bpm,
					Divisor = divisor,
					TimingGroup = reference.TimingGroup,
				};

				List<(ArcEvent, ArcEvent)> update = new List<(ArcEvent, ArcEvent)>
				{
					(Reference, timingEvent),
				};
				Services.History.AddCommand(new EventCommand(
					I18n.S("Compose.Notify.History.EditTiming"),
					update: update));
				((TimingTable)Table).Rebuild();
			}
		}

		timingField.SetTextWithoutNotify(Reference.Timing.ToString());
		bpmField.SetTextWithoutNotify(Reference.Bpm.ToString());
		divisorField.SetTextWithoutNotify(Reference.Divisor.ToString());
		((TimingTable)Table).UpdateMarker();
	}
}
