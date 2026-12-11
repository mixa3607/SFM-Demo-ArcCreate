using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate
{
	/// <summary>ScriptableObject holding a shared Color whose Value setter notifies OnValueChange listeners, letting consumers such as ReactiveColor recolor automatically.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	[CreateAssetMenu(fileName = "Color", menuName = "ScriptableObject/Color")]
	public class ColorSO : ScriptableObject
	{
		public class OnChangeEvent : UnityEvent<Color>
		{
		}
	
		private Color value;
	
		public Color Value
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
	
		/// <summary>Event invoked with the new Color whenever Value is assigned; ReactiveColor subscribes in Awake and unsubscribes in OnDestroy.</summary>
		public OnChangeEvent OnValueChange { get; set; } = new OnChangeEvent();
	}
	
}