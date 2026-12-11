using System;
using ArcCreate.Compose.Components;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Modal dialog showing a title and content, spawning one colored action button per ButtonSetting and auto-fitting its box to the content height.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public class TextDialog : Dialog
	{
		/// <summary>Cached root RectTransform whose vertical size is adjusted to fit the dialog content.</summary>
		private RectTransform rect;
	
		[SerializeField]
		private TMP_Text titleText;
	
		[SerializeField]
		private TMP_Text contentText;
	
		/// <summary>Measured after a single frame so text layout is final before computing dialog height.</summary>
		[SerializeField]
		private RectTransform contentRect;
	
		[SerializeField]
		private GameObject buttonPrefab;
	
		[SerializeField]
		private Transform buttonParent;
	
		/// <summary>Vertical padding added to the measured content height before clamping.</summary>
		[SerializeField]
		private float extraHeight;
	
		/// <summary>Upper bound applied to the auto-computed dialog height.</summary>
		[SerializeField]
		private float maxHeight;
	
		/// <summary>Color palette indexed by ButtonSetting.ButtonColor when tinting each spawned button.</summary>
		[SerializeField]
		private Color[] buttonColors;
	
		private void Awake()
		{
			rect = GetComponent<RectTransform>();
		}
	
		/// <summary>Opens the dialog, applies title/content, instantiates a TextDialogButton per setting, then schedules the height fit.</summary>
		public void Setup(string title, string content, ButtonSetting[] buttonSettings)
		{
			Open();
			titleText.text = title;
			contentText.text = content;
			for (int i = 0; i < buttonSettings.Length; i++)
			{
				ButtonSetting buttonSetting = buttonSettings[i];
				GameObject gameObject = UnityEngine.Object.Instantiate(buttonPrefab, buttonParent);
				TextDialogButton component = gameObject.GetComponent<TextDialogButton>();
				component.Setup(buttonSetting.Text, buttonSetting.Callback, buttonColors[(int)buttonSetting.ButtonColor], this);
			}
			SetBoxHeightCoroutine().Forget();
		}
	
		/// <summary>Closes via the base Dialog and then destroys this instantiated dialog GameObject.</summary>
		public override void Close()
		{
			base.Close();
			UnityEngine.Object.Destroy(gameObject);
		}
	
		/// <summary>Waits one frame for text layout, then sets dialog height to the content height plus extraHeight clamped to maxHeight.</summary>
		private async UniTask SetBoxHeightCoroutine()
		{
			await UniTask.NextFrame();
			float size = Mathf.Min(maxHeight, contentRect.rect.height + extraHeight);
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		}
	}
	
}