using System;
using ArcCreate.Compose.Components;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Popups;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[RequireComponent(typeof(RectTransform))]
public class TextDialog : Dialog
{
	private RectTransform rect;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text contentText;

	[SerializeField]
	private RectTransform contentRect;

	[SerializeField]
	private GameObject buttonPrefab;

	[SerializeField]
	private Transform buttonParent;

	[SerializeField]
	private float extraHeight;

	[SerializeField]
	private float maxHeight;

	[SerializeField]
	private Color[] buttonColors;

	private void Awake()
	{
		rect = GetComponent<RectTransform>();
	}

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

	public override void Close()
	{
		base.Close();
		UnityEngine.Object.Destroy(gameObject);
	}

	private async UniTask SetBoxHeightCoroutine()
	{
		await UniTask.NextFrame();
		float size = Mathf.Min(maxHeight, contentRect.rect.height + extraHeight);
		rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
	}
}
