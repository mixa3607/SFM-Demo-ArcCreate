using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class RebuildLayoutOnEnable : MonoBehaviour
{
	[SerializeField]
	private RectTransform layout;

	private void OnEnable()
	{
		Rebuild().Forget();
	}

	private async UniTask Rebuild()
	{
		await UniTask.NextFrame();
		LayoutRebuilder.ForceRebuildLayoutImmediate(layout);
		layout.sizeDelta += Vector2.one;
	}
}
