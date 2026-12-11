using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 1)]
[EmmyDoc("A generic channel that defines a value for a given input timing value")]
[MoonSharpUserData]
public abstract class ValueChannel : ISerializableUnit
{
	[MoonSharpHidden]
	public static ValueChannel ConstantZeroChannel { get; }

	[MoonSharpHidden]
	public static ValueChannel ConstantOneChannel { get; }

	[EmmyDoc("The name of the channel")]
	public string Name { get; set; }

	public static ValueChannel operator +(ValueChannel a)
	{
		return a;
	}

	public static NegateChannel operator -(ValueChannel a)
	{
		return new NegateChannel(a);
	}

	public static SumChannel operator +(ValueChannel a, ValueChannel b)
	{
		return new SumChannel(a, b);
	}

	public static SumChannel operator +(ValueChannel a, float b)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(b);
		return a + constant;
	}

	public static SumChannel operator +(float b, ValueChannel a)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(b);
		return a + constant;
	}

	public static SumChannel operator -(ValueChannel a, ValueChannel b)
	{
		NegateChannel negateChannel = -b;
		return new SumChannel(a, negateChannel);
	}

	public static SumChannel operator -(ValueChannel a, float b)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(-b);
		return a + constant;
	}

	public static SumChannel operator -(float b, ValueChannel a)
	{
		NegateChannel negateChannel = -a;
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(b);
		return (ValueChannel)(object)negateChannel + constant;
	}

	public static ProductChannel operator *(ValueChannel a, float b)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(b);
		return a * constant;
	}

	public static ProductChannel operator *(float b, ValueChannel a)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(b);
		return a * constant;
	}

	public static ProductChannel operator *(ValueChannel a, ValueChannel b)
	{
		return new ProductChannel(a, b);
	}

	public static ProductChannel operator /(ValueChannel a, float b)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(1f / b);
		return a * constant;
	}

	public static ProductChannel operator /(float b, ValueChannel a)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(b);
		InverseChannel inverseChannel = new InverseChannel(a);
		return constant * (ValueChannel)(object)inverseChannel;
	}

	public static ProductChannel operator /(ValueChannel a, ValueChannel b)
	{
		return a * new InverseChannel(b);
	}

	public static ModuloChannel operator %(ValueChannel a, ValueChannel b)
	{
		return new ModuloChannel(a, b);
	}

	public static ModuloChannel operator %(float a, ValueChannel b)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(a);
		return constant % b;
	}

	public static ModuloChannel operator %(ValueChannel a, float b)
	{
		ValueChannel constant = (ValueChannel)(object)new ConstantChannel(b);
		return a % constant;
	}

	[EmmyDoc("Gets the value of this channel at the provided timing point")]
	public abstract float ValueAt(int timing);

	[MoonSharpHidden]
	public virtual void Reset()
	{
	}

	[MoonSharpHidden]
	public virtual void Destroy()
	{
	}

	[MoonSharpHidden]
	public abstract List<object> SerializeProperties(ScenecontrolSerialization serialization);

	[MoonSharpHidden]
	public abstract void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization);

	[EmmyDoc("Find a channel with the provided name in the components of this channel")]
	public ValueChannel Find(string name)
	{
		if (Name == name)
		{
			return this;
		}

		foreach (ValueChannel child in GetChildrenChannels())
		{
			ValueChannel found = child.Find(name);
			if (found != null)
			{
				return found;
			}
		}

		return null;
	}

	protected abstract IEnumerable<ValueChannel> GetChildrenChannels();

	void ISerializableUnit.DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
	{
		DeserializeProperties(properties, deserialization);
	}

	static ValueChannel()
	{
		ConstantZeroChannel = (ValueChannel)(object)new ConstantChannel(0f);
		ConstantOneChannel = (ValueChannel)(object)new ConstantChannel(1f);
	}
}
