using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class CameraViewRow : MonoBehaviour
{
	[SerializeField]
	private Button mainButton;

	[SerializeField]
	private TMP_Text label;

	private CameraViewProperty data;

	private CameraViews manager;

	public void SetData(CameraViews manager, CameraViewProperty data)
	{
		this.manager = manager;
		this.data = data;
		label.text = I18n.S(this.data.Name);
	}

	private void OnLocale()
	{
		label.text = I18n.S(data.Name);
	}

	private void Awake()
	{
		mainButton.onClick.AddListener(Select);
		I18n.OnLocaleChanged += OnLocale;
	}

	private void OnDestroy()
	{
		mainButton.onClick.RemoveListener(Select);
		I18n.OnLocaleChanged -= OnLocale;
	}

	private void Select()
	{
		manager.Select(data);
	}
}
