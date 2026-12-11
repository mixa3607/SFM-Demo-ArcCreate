using ArcCreate.Gameplay.Audio;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.GameplayCamera;
using ArcCreate.Gameplay.Hitsound;
using ArcCreate.Gameplay.InputFeedback;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Gameplay.Particle;
using ArcCreate.Gameplay.Render;
using ArcCreate.Gameplay.Scenecontrol;
using ArcCreate.Gameplay.Score;
using ArcCreate.Gameplay.Skin;
using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Scene-level service locator that exposes the injected gameplay service components as static properties for cross-class access.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	internal class Services : MonoBehaviour
	{
		[SerializeField]
		private SkinService skin;
	
		[SerializeField]
		private AudioService audio;
	
		[SerializeField]
		private CameraService camera;
	
		[SerializeField]
		private ChartService chart;
	
		[SerializeField]
		private ParticleService particle;
	
		[SerializeField]
		private JudgementService judgement;
	
		[SerializeField]
		private InputFeedbackService inputFeedback;
	
		[SerializeField]
		private ScoreService score;
	
		[SerializeField]
		private ScenecontrolService scenecontrol;
	
		[SerializeField]
		private RenderService render;
	
		[SerializeField]
		private HitsoundService hitsound;
	
		public static ISkinService Skin { get; private set; }
	
		public static IChartService Chart { get; private set; }
	
		public static ICameraService Camera { get; private set; }
	
		public static IAudioService Audio { get; private set; }
	
		public static IParticleService Particle { get; private set; }
	
		public static IJudgementService Judgement { get; private set; }
	
		public static IInputFeedbackService InputFeedback { get; private set; }
	
		public static IScenecontrolService Scenecontrol { get; private set; }
	
		public static IScoreService Score { get; private set; }
	
		public static IRenderService Render { get; private set; }
	
		public static IHitsoundService Hitsound { get; private set; }
	
		/// <summary>Publishes each serialized service component to its static interface property on scene startup.</summary>
		private void Awake()
		{
			Skin = skin;
			Chart = chart;
			Particle = particle;
			Judgement = judgement;
			Audio = audio;
			Score = score;
			InputFeedback = inputFeedback;
			Scenecontrol = scenecontrol;
			Camera = camera;
			Render = render;
			Hitsound = hitsound;
		}
	}
	
}