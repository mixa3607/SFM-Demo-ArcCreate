using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Button instantiated by TextDialog for each ButtonSetting; shows the setting's label, then invokes its callback and closes the owning dialog when clicked.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class TextDialogButton : MonoBehaviour
	{
		[SerializeField]
		private Image image;
	
		[SerializeField]
		private Button button;
	
		[SerializeField]
		private TMP_Text contentText;
	
		private Action callback;
	
		private TextDialog dialog;
	
		public void Setup(string label, Action callback, Color color, TextDialog textDialog)
		{
			contentText.text = label;
			this.callback = callback;
			button.onClick.AddListener(OnClick);
			image.color = color;
			dialog = textDialog;
		}
	
		/// <summary>Runs the configured callback (if any) before closing the owning dialog, so callbacks may safely reference the dialog.</summary>
		private void OnClick()
		{
			if (callback != null)
			{
				callback();
			}
			dialog.Close();
		}
	}
	
}