using System;

namespace ArcCreate;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-39-35-483Z-78b913fe", Notes = 0)]
public class State<T>
{
	private T value;

	public event Action<T> OnValueChange;

	public T Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			OnValueChange?.Invoke(value);
		}
	}

	public State()
	{
		value = default;
	}

	public State(T defaultValue)
	{
		value = defaultValue;
	}

	public void SetValueWithoutNotify(T value)
	{
		this.value = value;
	}
}
