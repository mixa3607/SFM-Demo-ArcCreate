using TMPro;
using UnityEngine;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
[RequireComponent(typeof(TMP_Text))]
public class ReactiveText : MonoBehaviour
{
	[SerializeField]
	private StringSO stringSO;

	private TMP_Text cachedText;

	protected TMP_Text CachedText => cachedText;

	protected virtual void OnTextChange(string text)
	{
		cachedText.text = text;
	}

	private void Awake()
	{
		cachedText = GetComponent<TMP_Text>();
		stringSO.OnValueChange.AddListener(OnTextChange);
		OnTextChange(stringSO.Value);
	}

	private void OnDestroy()
	{
		stringSO.OnValueChange.RemoveListener(OnTextChange);
	}
}
