using UnityEngine;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
public class ReactiveTextWithTitle : ReactiveText
{
	[SerializeField]
	private GameObject title;

	protected override void OnTextChange(string text)
	{
		CachedText.text = text;
		title.SetActive(!string.IsNullOrEmpty(text));
	}
}
