using DG.Tweening;
using UnityEngine;

namespace ArcCreate.Utility.Animation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public abstract class ScriptedAnimatorComponent : MonoBehaviour
{
	public abstract float AnimationLength { get; }

	public abstract Tween GetShowTween();

	public abstract Tween GetHideTween();

	public abstract void SetupComponents();

	public abstract void RegisterDefaultValues();

	public abstract void Reset();

	public abstract void HideImmediate();

	public abstract void ShowImmediate();
}
