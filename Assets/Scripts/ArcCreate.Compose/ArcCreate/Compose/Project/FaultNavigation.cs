using System.Collections.Generic;
using ArcCreate.Compose.Popups;
using ArcCreate.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Collects chart faults reported by RawEditor and moves the raw editor caret between their positions, wrapping around at the ends of the document.</summary>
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
	
		/// <summary>All faults registered since the last Clear, which corresponds to one analyzer run over the raw chart text.</summary>
		private readonly List<ChartFault> faults = new List<ChartFault>();
	
		private int warningCount;
	
		private int errorCount;
	
		/// <summary>Character position of the caret from the last jump, used as the anchor for finding the next or previous fault.</summary>
		private int previousPos;
	
		public void Clear()
		{
			faults.Clear();
			warningCount = 0;
			errorCount = 0;
			UpdateDisplay();
		}
	
		/// <summary>Adds a fault to the navigation list, increments the matching severity counter, and refreshes the warning/error labels.</summary>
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
	
		/// <summary>Moves the caret to the closest fault after the current position, wrapping to the earliest fault when none lie ahead.</summary>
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
	
		/// <summary>Moves the caret to the closest fault before the current position, wrapping to the latest fault when none lie behind.</summary>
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
	
		/// <summary>Sets the caret directly to the given fault and records its position as the new navigation anchor.</summary>
		private void JumpToFault(ChartFault fault)
		{
			int position = inputField.GetCharacterPosition(fault.LineNumber.Or(0), fault.StartCharPos.Or(0));
			inputField.SetCurrentPosition(position);
			previousPos = position;
		}
	}
	
}