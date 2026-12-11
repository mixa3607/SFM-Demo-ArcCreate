using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Modal dialog that prompts for a name and delegates validation and persistence to its IItemNameDialogConsumer (e.g. PanelLayoutManager).</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class SaveItemNameDialog : Dialog
	{
		[SerializeField]
		private Button confirm;
	
		[SerializeField]
		private Button cancel;
	
		[SerializeField]
		private TMP_InputField labelInput;
	
		/// <summary>Error label shown with the consumer's rejection reason when the entered name is invalid.</summary>
		[SerializeField]
		private TMP_Text duplicateError;
	
		private IItemNameDialogConsumer consumer;
	
		public void Open(IItemNameDialogConsumer consumer)
		{
			this.consumer = consumer;
			labelInput.text = string.Empty;
			Open();
		}
	
		private void Awake()
		{
			confirm.onClick.AddListener(OnConfirm);
			cancel.onClick.AddListener(OnCancel);
			labelInput.onValueChanged.AddListener(OnLabelInputChange);
		}
	
		/// <summary>Re-validates the typed name on every edit and toggles the duplicate-error label.</summary>
		private void OnLabelInputChange(string inputText)
		{
			if (consumer.IsValidName(inputText, out var reason))
			{
				duplicateError.gameObject.SetActive(value: false);
			}
			else
			{
				duplicateError.gameObject.SetActive(value: true);
				duplicateError.text = reason;
			}
		}
	
		private void OnCancel()
		{
			Close();
		}
	
		/// <summary>Saves the item through the consumer and closes the dialog only when the final name passes validation.</summary>
		private void OnConfirm()
		{
			if (consumer.IsValidName(labelInput.text, out var reason))
			{
				consumer.SaveItem(labelInput.text);
				Close();
			}
		}
	}
	
}