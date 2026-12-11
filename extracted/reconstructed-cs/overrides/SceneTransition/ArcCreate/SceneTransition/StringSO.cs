using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
[CreateAssetMenu(fileName = "String", menuName = "ScriptableObject/String")]
public class StringSO : ScriptableObject
{
	public class OnChangeEvent : UnityEvent<string>
	{
	}

	private string value;

	public OnChangeEvent OnValueChange { get; set; } = new OnChangeEvent();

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
