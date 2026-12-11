using DG.Tweening;
using UnityEngine;

namespace ArcCreate.Utility.Animation
{
	/// <summary>Slides the transform along its local Z axis to tween between the shown position (defaultZ) and the hidden position (defaultZ - animationMoveAmount).</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class ZAnimator : ScriptedAnimatorComponent
	{
		/// <summary>Distance along local Z that the element travels between the shown and hidden states.</summary>
		[SerializeField]
		private float animationMoveAmount = 100f;
	
		[SerializeField]
		private float delay;
	
		[SerializeField]
		private float animationDuration = 0.3f;
	
		/// <summary>DOTween easing curve applied to both the show and hide slides.</summary>
		[SerializeField]
		private Ease animationEase = Ease.OutCubic;
	
		/// <summary>Local Z position of the shown state; the hidden state rests at defaultZ - animationMoveAmount.</summary>
		[SerializeField]
		private float defaultZ;
	
		public override float AnimationLength => animationDuration + delay;
	
		public override Tween GetShowTween()
		{
			Vector3 localPosition = transform.localPosition;
			localPosition.z = defaultZ - animationMoveAmount;
			transform.localPosition = localPosition;
			return transform.DOLocalMoveZ(defaultZ, animationDuration)
				.SetEase(animationEase)
				.SetDelay(delay);
		}
	
		public override Tween GetHideTween()
		{
			Vector3 localPosition = transform.localPosition;
			localPosition.z = defaultZ;
			transform.localPosition = localPosition;
			return transform.DOLocalMoveZ(defaultZ - animationMoveAmount, animationDuration)
				.SetEase(animationEase)
				.SetDelay(delay);
		}
	
		public override void SetupComponents()
		{
		}
	
		public override void RegisterDefaultValues()
		{
		}
	
		public override void Reset()
		{
			Vector3 localPosition = transform.localPosition;
			localPosition.z = defaultZ;
			transform.localPosition = localPosition;
		}
	
		public override void HideImmediate()
		{
			Vector3 localPosition = transform.localPosition;
			localPosition.z = defaultZ - animationMoveAmount;
			transform.localPosition = localPosition;
		}
	
		public override void ShowImmediate()
		{
			Vector3 localPosition = transform.localPosition;
			localPosition.z = defaultZ;
			transform.localPosition = localPosition;
		}
	}
	
}