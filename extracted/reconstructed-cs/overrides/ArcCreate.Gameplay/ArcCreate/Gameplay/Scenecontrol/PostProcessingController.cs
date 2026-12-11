using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[EmmyAlias("PostProcessingController")]
[MoonSharpUserData]
public abstract class PostProcessingController<T> : MonoBehaviour, IPostProcessing, ISceneController, ISerializableUnit where T : PostProcessEffectSettings
{
	[SerializeField]
	private PostProcessVolume volume;

	[MoonSharpHidden]
	private T targetEffect;

	public string SerializedType { get; set; }

	protected T TargetEffect => targetEffect;

	[MoonSharpHidden]
	public void Start()
	{
		volume.profile.TryGetSettings<T>(out targetEffect);
		targetEffect.enabled.Override(false);
		SetupDefault();
		Reset();
	}

	public abstract void EnableEffect(string[] effects);

	[MoonSharpHidden]
	public void TryUpdate(int timing)
	{
		if (targetEffect.enabled.overrideState)
		{
			UpdateController(timing);
		}
	}

	[MoonSharpHidden]
	public abstract void UpdateController(int timing);

	[MoonSharpHidden]
	public void CleanController()
	{
		targetEffect.enabled.Override(false);
		Reset();
	}

	[MoonSharpHidden]
	public abstract List<object> SerializeProperties(ScenecontrolSerialization serialization);

	[MoonSharpHidden]
	public abstract void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization);

	protected abstract void SetupDefault();

	protected abstract void Reset();
}
