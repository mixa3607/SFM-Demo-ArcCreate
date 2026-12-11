using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Gameplay.InputFeedback
{
	/// <summary>Renders lane-hit and float-line hit feedback each frame, and is registered as Services.InputFeedback.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class InputFeedbackService : MonoBehaviour, IInputFeedbackService
	{
		[SerializeField]
		private GameObject floatLinePrefab;
	
		[SerializeField]
		private GameObject laneHitPrefab;
	
		[SerializeField]
		private Transform laneHitParent;
	
		[SerializeField]
		private Transform floatLineParent;
	
		/// <summary>Sky input marker whose world y caps the vertical position of float-line feedback.</summary>
		[SerializeField]
		private Transform skyInput;
	
		[SerializeField]
		private int floatLinePoolCount = 4;
	
		/// <summary>Pool of float-line feedback transforms, created in Awake and fully recycled every frame.</summary>
		private Pool<Transform> floatLinePool;
	
		/// <summary>Lane hit sprites keyed by lane index; created lazily and faded out by UpdateInputFeedback.</summary>
		private readonly Dictionary<int, SpriteRenderer> laneFeedbacks = new Dictionary<int, SpriteRenderer>();
	
		/// <summary>Fades every lane feedback sprite by the per-frame alpha delta and returns all float-line feedbacks to the pool.</summary>
		public void UpdateInputFeedback()
		{
			float alphaDelta = Time.deltaTime / Values.LaneFeedbackFadeoutDuration * Values.LaneFeedbackMaxAlpha;
			foreach (SpriteRenderer feedback in laneFeedbacks.Values)
			{
				Color color = feedback.color;
				feedback.color = new Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = Mathf.Max(color.a - alphaDelta, 0f)
				};
			}
	
			floatLinePool.ReturnAll();
		}
	
		/// <summary>Flashes the lane hit sprite for a lane by resetting its alpha and placing it at the lane's world x, ignoring out-of-range lanes.</summary>
		public void LaneFeedback(int lane)
		{
			if (lane < Values.LaneFrom && lane > Values.LaneTo)
			{
				return;
			}
	
			SpriteRenderer feedback = GetLaneFeedback(lane);
			feedback.color = new Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = Values.LaneFeedbackMaxAlpha
			};
			feedback.transform.localPosition = new Vector3
			{
				x = ArcFormula.LaneToWorldX(lane),
				y = 0f,
				z = 0f
			};
		}
	
		/// <summary>Spawns a pooled float-line feedback at the given y clamped to the sky input height, skipping positions below Values.MinVerticalFeedbackY.</summary>
		public void FloatlineFeedback(float y)
		{
			if (y < Values.MinVerticalFeedbackY)
			{
				return;
			}
	
			Transform transform = floatLinePool.Get();
			float verticalY = Mathf.Min(y, skyInput.position.y);
			transform.localPosition = new Vector3
			{
				x = 0f,
				y = verticalY,
				z = 0f
			};
		}
	
		/// <summary>Returns the cached lane hit sprite for a lane, instantiating and caching one from laneHitPrefab on first use.</summary>
		private SpriteRenderer GetLaneFeedback(int lane)
		{
			if (laneFeedbacks.ContainsKey(lane))
			{
				return laneFeedbacks[lane];
			}
	
			GameObject laneHit = Object.Instantiate(laneHitPrefab, laneHitParent);
			SpriteRenderer feedback = laneHit.GetComponent<SpriteRenderer>();
			laneFeedbacks.Add(lane, feedback);
			return feedback;
		}
	
		private void Awake()
		{
			Pools.New<Transform>("FloatLineInputFeedback", floatLinePrefab, floatLineParent, floatLinePoolCount);
			floatLinePool = Pools.Get<Transform>("FloatLineInputFeedback");
		}
	
		private void OnDestroy()
		{
			Pools.Destroy<Transform>("FloatLineInputFeedback");
		}
	}
	
}