using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate.SceneTransition
{
	/// <summary>ScriptableObject that wraps a Sprite and raises OnValueChange with the new sprite whenever Value is reassigned; ReactiveImage subscribes to it to keep an Image in sync.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	[CreateAssetMenu(fileName = "Sprite", menuName = "ScriptableObject/Sprite")]
	public class SpriteSO : ScriptableObject
	{
		/// <summary>UnityEvent payload carrying the replacement Sprite after Value is set.</summary>
		public class OnChangeEvent : UnityEvent<Sprite>
		{
		}
	
		private Sprite value;
	
		public Sprite Value
		{
			get
			{
				return value;
			}
			set
			{
				OnChangeEvent onChangeEvent = OnValueChange;
				this.value = value;
				onChangeEvent.Invoke(value);
			}
		}
	
		public OnChangeEvent OnValueChange { get; set; } = new OnChangeEvent();
	}
	
}