using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[EmmyDoc("Class for accessing context value channels")]
[EmmySingleton]
[MoonSharpUserData]
public class Context : ISerializableUnit, ISceneController
{
	private ValueChannel laneFrom;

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

	[MoonSharpHidden]
	public void UpdateController(int timing)
	{
		Values.LaneFrom = laneFrom.ValueAt(timing);
		Values.LaneTo = laneTo.ValueAt(timing);
	}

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
