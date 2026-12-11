using System.Collections.Generic;
using ArcCreate.Compose.Popups;
using ArcCreate.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class FaultNavigation : MonoBehaviour
{
	[SerializeField]
	private FastInputField inputField;

	[SerializeField]
	private TMP_Text warningCountText;

	[SerializeField]
	private TMP_Text errorCountText;

	[SerializeField]
	private Button nextButton;

	[SerializeField]
	private Button previousButton;

	private readonly List<ChartFault> faults = new List<ChartFault>();

	private int warningCount;

	private int errorCount;

	private int previousPos;

	public void Clear()
	{
		faults.Clear();
		warningCount = 0;
		errorCount = 0;
		UpdateDisplay();
	}

	public void RegisterFault(ChartFault fault)
	{
		faults.Add(fault);
		if (fault.Severity == Severity.Warning)
		{
			warningCount++;
		}
		else if (fault.Severity == Severity.Error)
		{
			errorCount++;
		}
		UpdateDisplay();
	}

	private void UpdateDisplay()
	{
		warningCountText.text = warningCount.ToString();
		errorCountText.text = errorCount.ToString();
	}

	private void Awake()
	{
		nextButton.onClick.AddListener(NextFault);
		previousButton.onClick.AddListener(PreviousFault);
	}

	private void OnDestroy()
	{
		nextButton.onClick.RemoveListener(NextFault);
		previousButton.onClick.RemoveListener(PreviousFault);
	}

	private void NextFault()
	{
		if (faults.Count == 0)
		{
			return;
		}
		int currentPos = previousPos;
		bool found = false;
		int bestDistance = int.MaxValue;
		ChartFault best = default(ChartFault);
		foreach (ChartFault fault in faults)
		{
			int position = inputField.GetCharacterPosition(fault.LineNumber.Or(0), fault.StartCharPos.Or(0));
			if (position > currentPos && position - currentPos < bestDistance)
			{
				bestDistance = position - currentPos;
				found = true;
				best = fault;
			}
		}
		if (!found)
		{
			int minPosition = int.MaxValue;
			foreach (ChartFault fault2 in faults)
			{
				int position2 = inputField.GetCharacterPosition(fault2.LineNumber.Or(0), fault2.StartCharPos.Or(0));
				if (position2 < minPosition)
				{
					minPosition = position2;
					found = true;
					best = fault2;
				}
			}
			if (!found)
			{
				return;
			}
		}
		int target = inputField.GetCharacterPosition(best.LineNumber.Or(0), best.StartCharPos.Or(0));
		inputField.SetCurrentPosition(target);
		previousPos = target;
	}

	private void PreviousFault()
	{
		if (faults.Count == 0)
		{
			return;
		}
		int currentPos = previousPos;
		bool found = false;
		int bestDistance = int.MaxValue;
		ChartFault best = default(ChartFault);
		foreach (ChartFault fault in faults)
		{
			int position = inputField.GetCharacterPosition(fault.LineNumber.Or(0), fault.StartCharPos.Or(0));
			if (position < currentPos && currentPos - position < bestDistance)
			{
				bestDistance = currentPos - position;
				found = true;
				best = fault;
			}
		}
		if (!found)
		{
			int maxPosition = int.MinValue;
			foreach (ChartFault fault2 in faults)
			{
				int position2 = inputField.GetCharacterPosition(fault2.LineNumber.Or(0), fault2.StartCharPos.Or(0));
				if (position2 > maxPosition)
				{
					maxPosition = position2;
					found = true;
					best = fault2;
				}
			}
			if (!found)
			{
				return;
			}
		}
		int target = inputField.GetCharacterPosition(best.LineNumber.Or(0), best.StartCharPos.Or(0));
		inputField.SetCurrentPosition(target);
		previousPos = target;
	}

	private void JumpToFault(ChartFault fault)
	{
		int position = inputField.GetCharacterPosition(fault.LineNumber.Or(0), fault.StartCharPos.Or(0));
		inputField.SetCurrentPosition(position);
		previousPos = position;
	}
}
