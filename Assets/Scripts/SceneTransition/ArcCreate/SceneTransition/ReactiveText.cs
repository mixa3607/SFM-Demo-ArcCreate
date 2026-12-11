using TMPro;
using UnityEngine;

namespace ArcCreate.SceneTransition
{
	/// <summary>Binds a StringSO value to the TMP_Text on this GameObject, refreshing the text whenever the scriptable object's OnValueChange event fires.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	[RequireComponent(typeof(TMP_Text))]
	public class ReactiveText : MonoBehaviour
	{
		/// <summary>Scriptable-object source of the displayed string; its OnValueChange event drives text updates.</summary>
		[SerializeField]
		private StringSO stringSO;
	
		private TMP_Text cachedText;
	
		protected TMP_Text CachedText => cachedText;
	
		/// <summary>Applies the current string value to the cached TMP_Text; overridden by subclasses to add extra reactions.</summary>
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
	
}