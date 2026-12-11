using System;
using ArcCreate.Utility;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>MoonSharp singleton factory exposed to storyboard scripts as "Channel" for constructing ValueChannel graph nodes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyAlias("Channel")]
	[MoonSharpUserData]
	[EmmySingleton]
	[EmmyDoc("Class for creating different channels")]
	public class ValueChannelBuilder
	{
		[EmmyDoc("Create a keyframe channel")]
		public static KeyChannel Keyframe()
		{
			return new KeyChannel();
		}
	
		[EmmyAlias("FFT")]
		[EmmyDoc("Create a fast fourier transform channel that reacts to the system's audio")]
		public static FFTChannel FFT(int freqBandMin, int freqBandMax, float min, float max, float smoothness, float scalar)
		{
			return new FFTChannel(freqBandMin, freqBandMax, min, max, smoothness, scalar);
		}
	
		/// <summary>Creates a ClampChannel; the arguments are the clamped value, the minimum channel, and the maximum channel, in that order.</summary>
		[EmmyDoc("Create a channel that clamp between values")]
		public static ClampChannel Clamp(ValueChannel valueChannel, ValueChannel minChannel, ValueChannel maxChannel)
		{
			return new ClampChannel(valueChannel, minChannel, maxChannel);
		}
	
		[EmmyDoc("Create a conditional channel")]
		public static ConditionalChannel Condition(ValueChannel control, ValueChannel threshold, ValueChannel ifAbove, ValueChannel ifEqual, ValueChannel ifBelow)
		{
			return new ConditionalChannel(control, threshold, ifAbove, ifEqual, ifBelow);
		}
	
		[EmmyDoc("Create a constant channel")]
		public static ConstantChannel Constant(float value)
		{
			return new ConstantChannel(value);
		}
	
		[EmmyDoc("Create a periodic cosine channel")]
		public static CosChannel Cos(ValueChannel period, ValueChannel min, ValueChannel max, ValueChannel offset)
		{
			return new CosChannel(period, min, max, offset);
		}
	
		/// <summary>Creates an ExpChannel computing base raised to the power of the exponent channel at each timing point.</summary>
		[EmmyDoc("Create an exponential channel")]
		public static ExpChannel Exp(ValueChannel baseChannel, ValueChannel exp)
		{
			return new ExpChannel(baseChannel, exp);
		}
	
		[EmmyDoc("Create a channel that chooses max value between two channels")]
		public static MaxChannel Max(ValueChannel firstChannel, ValueChannel secondChannel)
		{
			return new MaxChannel(firstChannel, secondChannel);
		}
	
		[EmmyDoc("Create a channel that chooses min value between two channels")]
		public static MinChannel Min(ValueChannel firstChannel, ValueChannel secondChannel)
		{
			return new MinChannel(firstChannel, secondChannel);
		}
	
		[EmmyDoc("Create a perlin noise channel")]
		public static NoiseChannel Noise(ValueChannel frequency, ValueChannel min, ValueChannel max, ValueChannel offset, ValueChannel octave)
		{
			return new NoiseChannel(frequency, min, max, offset, octave);
		}
	
		[EmmyDoc("Create a random channel")]
		public static RandomChannel Random(int seed, ValueChannel min, ValueChannel max)
		{
			return new RandomChannel(seed, min, max);
		}
	
		[EmmyDoc("Create a saw channel that loop between values")]
		public static SawChannel Saw([EmmyChoice(new string[]
		{
			"linear", "l", "inconstant", "inconst", "cnsti", "outconstant", "outconst", "cnsto", "inoutconstant", "inoutconst",
			"cnstb", "insine", "si", "outsine", "so", "inoutsine", "b", "inquadratic", "inquad", "2i",
			"outquadratic", "outquad", "2o", "inoutquadratic", "inoutquad", "2b", "incubic", "3i", "outcubic", "outcube",
			"3o", "inoutcubic", "inoutcube", "3b", "inquartic", "inquart", "4i", "outquartic", "outquart", "4o",
			"inoutquartic", "inoutquart", "4b", "inquintic", "inquint", "5i", "outquintic", "outquint", "5o", "inoutquintic",
			"inoutquint", "5b", "inexponential", "inexpo", "exi", "outexponential", "outexpo", "exo", "inoutexponential", "inoutexpo",
			"exb", "incircle", "incirc", "ci", "outcircle", "outcirc", "co", "inoutcircle", "inoutcirc", "cb",
			"inback", "bki", "outback", "bko", "inoutback", "bkb", "inelastic", "eli", "outelastic", "elo",
			"inoutelastic", "elb", "inbounce", "bni", "outbounce", "bno", "inoutbounce", "bnb"
		})] string easing, ValueChannel period, ValueChannel min, ValueChannel max, ValueChannel offset)
		{
			return new SawChannel(easing, period, min, max, offset);
		}
	
		[EmmyDoc("Create a periodic sine channel")]
		public static SineChannel Sine(ValueChannel period, ValueChannel min, ValueChannel max, ValueChannel offset)
		{
			return new SineChannel(period, min, max, offset);
		}
	}
	
}