using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate.SceneTransition
{
	/// <summary>ScriptableObject holding a string value whose changes are broadcast so ReactiveText and FitCharterAndAliasText can refresh bound TMP labels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	[CreateAssetMenu(fileName = "String", menuName = "ScriptableObject/String")]
	public class StringSO : ScriptableObject
	{
		public class OnChangeEvent : UnityEvent<string>
		{
		}
	
		/// <summary>Backing store for Value; only mutated through the property to keep listeners notified.</summary>
		private string value;
	
		/// <summary>Invoked with the new string after Value changes; consumers like ReactiveText subscribe in Awake and unsubscribe in OnDestroy.</summary>
		public OnChangeEvent OnValueChange { get; set; } = new OnChangeEvent();
	
		/// <summary>Setting the value updates the backing field before invoking OnValueChange so listeners can read the current value.</summary>
		public string Value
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
	}
	
}