using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Abstract scenecontrol channel whose operator overloads build composite channel trees (sum, product, negation, modulo) evaluated lazily via ValueAt.</summary>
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
	
		public static ValueChannel operator +(ValueChannel channel)
		{
			return channel;
		}
	
		public static NegateChannel operator -(ValueChannel channel)
		{
			return new NegateChannel(channel);
		}
	
		public static SumChannel operator +(ValueChannel left, ValueChannel right)
		{
			return new SumChannel(left, right);
		}
	
		public static SumChannel operator +(ValueChannel left, float right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(right);
			return left + constant;
		}
	
		public static SumChannel operator +(float left, ValueChannel right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(left);
			return right + constant;
		}
	
		public static SumChannel operator -(ValueChannel left, ValueChannel right)
		{
			NegateChannel negateChannel = -right;
			return new SumChannel(left, negateChannel);
		}
	
		public static SumChannel operator -(ValueChannel left, float right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(-right);
			return left + constant;
		}
	
		public static SumChannel operator -(float left, ValueChannel right)
		{
			NegateChannel negateChannel = -right;
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(left);
			return (ValueChannel)(object)negateChannel + constant;
		}
	
		public static ProductChannel operator *(ValueChannel left, float right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(right);
			return left * constant;
		}
	
		public static ProductChannel operator *(float left, ValueChannel right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(left);
			return right * constant;
		}
	
		public static ProductChannel operator *(ValueChannel left, ValueChannel right)
		{
			return new ProductChannel(left, right);
		}
	
		public static ProductChannel operator /(ValueChannel left, float right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(1f / right);
			return left * constant;
		}
	
		public static ProductChannel operator /(float left, ValueChannel right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(left);
			InverseChannel inverseChannel = new InverseChannel(right);
			return constant * (ValueChannel)(object)inverseChannel;
		}
	
		public static ProductChannel operator /(ValueChannel left, ValueChannel right)
		{
			return left * new InverseChannel(right);
		}
	
		public static ModuloChannel operator %(ValueChannel left, ValueChannel right)
		{
			return new ModuloChannel(left, right);
		}
	
		public static ModuloChannel operator %(float left, ValueChannel right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(left);
			return constant % right;
		}
	
		public static ModuloChannel operator %(ValueChannel left, float right)
		{
			ValueChannel constant = (ValueChannel)(object)new ConstantChannel(right);
			return left % constant;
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
	
		/// <summary>Recursively searches this channel and all its child channels, returning the first whose Name matches.</summary>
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
	
}