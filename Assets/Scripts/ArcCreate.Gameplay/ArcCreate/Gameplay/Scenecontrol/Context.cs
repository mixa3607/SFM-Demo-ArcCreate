using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>MoonSharp-exposed singleton exposing game-state value channels (score, combo, timing, screen, BPM) plus editable lane bounds to scenecontrol scripts.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Class for accessing context value channels")]
	[EmmySingleton]
	[MoonSharpUserData]
	public class Context : ISerializableUnit, ISceneController
	{
		/// <summary>Left lane bound channel; defaults to 1 and is consumed by lane rendering via Values.LaneFrom.</summary>
		private ValueChannel laneFrom;
	
		/// <summary>Right lane bound channel; defaults to 4 and is consumed by lane rendering via Values.LaneTo.</summary>
		private ValueChannel laneTo;
	
		public static DropRateChannel DropRate => new DropRateChannel();
	
		public static GlobalOffsetChannel GlobalOffset => new GlobalOffsetChannel();
	
		public static CurrentScoreChannel CurrentScore => new CurrentScoreChannel();
	
		public static CurrentComboChannel CurrentCombo => new CurrentComboChannel();
	
		public static CurrentTimingChannel CurrentTiming => new CurrentTimingChannel();
	
		public static ScreenWidthChannel ScreenWidth => new ScreenWidthChannel();
	
		public static ScreenHeightChannel ScreenHeight => new ScreenHeightChannel();
	
		public static ProductChannel ScreenAspectRatio => ScreenWidth / ScreenHeight;
	
		public static ScreenIs16By9Channel Is16By9 => new ScreenIs16By9Channel();
	
		public static IsMirrorOnChannel IsMirrorOn => new IsMirrorOnChannel();
	
		public ValueChannel LaneFrom
		{
			get
			{
				return laneFrom;
			}
	
			set
			{
				laneFrom = value;
				Services.Scenecontrol.AddReferencedController(this);
			}
		}
	
		public ValueChannel LaneTo
		{
			get
			{
				return laneTo;
			}
	
			set
			{
				laneTo = value;
				Services.Scenecontrol.AddReferencedController(this);
			}
		}
	
		[MoonSharpHidden]
		public string SerializedType { get; set; }
	
		public static ProductChannel BeatLength(int timingGroup = 0)
		{
			return 60000f / Bpm(timingGroup);
		}
	
		public static BPMChannel Bpm(int timingGroup = 0)
		{
			return new BPMChannel(timingGroup);
		}
	
		public static DivisorChannel Divisor(int timingGroup = 0)
		{
			return new DivisorChannel(timingGroup);
		}
	
		public static FloorPositionChannel FloorPosition(int timingGroup = 0)
		{
			return new FloorPositionChannel(timingGroup);
		}
	
		[MoonSharpHidden]
		public List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object>
			{
				serialization.AddUnitAndGetId(laneFrom),
				serialization.AddUnitAndGetId(laneTo),
			};
		}
	
		[MoonSharpHidden]
		public void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			laneFrom = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			laneTo = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
		}
	
		/// <summary>Samples the lane bound channels at the given timing and publishes the results to Values.LaneFrom/LaneTo.</summary>
		[MoonSharpHidden]
		public void UpdateController(int timing)
		{
			Values.LaneFrom = laneFrom.ValueAt(timing);
			Values.LaneTo = laneTo.ValueAt(timing);
		}
	
		/// <summary>Restores lane bounds to their default 1..4 range when scenecontrol is cleared.</summary>
		[MoonSharpHidden]
		public void CleanController()
		{
			laneFrom = new ConstantChannel(1f);
			laneTo = new ConstantChannel(4f);
			Values.LaneFrom = 1f;
			Values.LaneTo = 4f;
		}
	
		public Context()
		{
			laneFrom = new ConstantChannel(1f);
			laneTo = new ConstantChannel(4f);
			SerializedType = "context";
		}
	}
	
}