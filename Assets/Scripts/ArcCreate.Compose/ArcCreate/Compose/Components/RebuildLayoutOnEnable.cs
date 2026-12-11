using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Forces a deferred layout rebuild of the assigned RectTransform one frame after the component is enabled.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class RebuildLayoutOnEnable : MonoBehaviour
	{
		/// <summary>RectTransform whose layout is force-rebuilt and given a one-pixel size nudge to trigger reflow.</summary>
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
	
}