using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.SceneTransition
{
	/// <summary>Keeps the attached UI Image's sprite in sync with a shared SpriteSO, subscribing in Awake and unsubscribing in OnDestroy.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	[RequireComponent(typeof(Image))]
	public class ReactiveImage : MonoBehaviour
	{
		/// <summary>Scriptable sprite source whose value changes are mirrored onto the cached Image.</summary>
		[SerializeField]
		private SpriteSO spriteSO;
	
		private Image cachedImage;
	
		private void Awake()
		{
			cachedImage = GetComponent<Image>();
			if (spriteSO != null)
			{
				UnityAction<Sprite> call = OnSpriteChange;
				spriteSO.OnValueChange.AddListener(call);
				cachedImage.sprite = spriteSO.Value;
			}
		}
	
		private void OnDestroy()
		{
			if (spriteSO != null)
			{
				UnityAction<Sprite> call = OnSpriteChange;
				spriteSO.OnValueChange.RemoveListener(call);
			}
		}
	
		private void OnSpriteChange(Sprite sprite)
		{
			cachedImage.sprite = sprite;
		}
	}
	
}