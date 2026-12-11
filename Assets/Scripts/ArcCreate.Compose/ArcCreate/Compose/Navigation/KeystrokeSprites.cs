using UnityEngine;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>ScriptableObject holding the mouse-button icons that KeystrokeDisplay swaps in for KeyCode.Mouse0/Mouse1/Mouse2 keystrokes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[CreateAssetMenu(fileName = "KeystrokeSprites", menuName = "ScriptableObject/KeystrokeSprites")]
	public class KeystrokeSprites : ScriptableObject
	{
		[SerializeField]
		private Sprite leftMouseSprite;
	
		[SerializeField]
		private Sprite midMouseSprite;
	
		[SerializeField]
		private Sprite rightMouseSprite;
	
		public Sprite LeftMouseSprite => leftMouseSprite;
	
		public Sprite MidMouseSprite => midMouseSprite;
	
		public Sprite RightMouseSprite => rightMouseSprite;
	}
	
}