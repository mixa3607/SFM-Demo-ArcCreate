using UnityEngine;

namespace ArcCreate.SceneTransition
{
	/// <summary>ReactiveText variant that also shows its title GameObject only while the bound string is non-empty.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	public class ReactiveTextWithTitle : ReactiveText
	{
		/// <summary>Title object toggled active based on whether the reactive text is non-empty.</summary>
		[SerializeField]
		private GameObject title;
	
		protected override void OnTextChange(string newText)
		{
			CachedText.text = newText;
			title.SetActive(!string.IsNullOrEmpty(newText));
		}
	}
	
}