using ArcCreate.Gameplay.Judgement.Input;
using ArcCreate.Utility;
using UnityEngine;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Owns the lane tap/hold and arc/arc-tap judgement request queues, dispatching them to the active input handler and pruning requests whose expiry timing has passed.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class JudgementService : MonoBehaviour, IJudgementService
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private Camera gameplayCamera;
	
		[SerializeField]
		private Transform skyInput;
	
		[SerializeField]
		private JudgementDebug debug;
	
		private readonly UnorderedList<LaneTapJudgementRequest> laneTapRequests;
	
		private readonly UnorderedList<LaneHoldJudgementRequest> laneHoldRequests;
	
		private readonly UnorderedList<ArcJudgementRequest> arcRequests;
	
		private readonly UnorderedList<ArcTapJudgementRequest> arcTapRequests;
	
		private readonly UnorderedList<LaneTapJudgementRequest> autoLaneTapRequests;
	
		private readonly UnorderedList<LaneHoldJudgementRequest> autoLaneHoldRequests;
	
		private readonly UnorderedList<ArcJudgementRequest> autoArcRequests;
	
		private readonly UnorderedList<ArcTapJudgementRequest> autoArcTapRequests;
	
		private IInputHandler inputHandler;
	
		private readonly IInputHandler autoHandler;
	
		private bool isAuto;
	
		public float SkyInputY => skyInput.position.y;
	
		public IJudgementDebug Debug { get; private set; }
	
		public void SetDebugDisplayMode(bool display)
		{
			IJudgementDebug judgementDebug = display ? (IJudgementDebug)debug : new NoOpJudgementDebug();
			Debug = judgementDebug;
			debug.gameObject.SetActive(display);
		}
	
		public void Request(LaneTapJudgementRequest request)
		{
			(request.Properties.Autoplay ? autoLaneTapRequests : laneTapRequests).Add(request);
		}
	
		public void Request(LaneHoldJudgementRequest request)
		{
			(request.Properties.Autoplay ? autoLaneHoldRequests : laneHoldRequests).Add(request);
		}
	
		public void Request(ArcJudgementRequest request)
		{
			(request.Properties.Autoplay ? autoArcRequests : arcRequests).Add(request);
		}
	
		public void Request(ArcTapJudgementRequest request)
		{
			(request.Properties.Autoplay ? autoArcTapRequests : arcTapRequests).Add(request);
		}
	
		public void ResetJudge()
		{
			laneTapRequests.Clear();
			laneHoldRequests.Clear();
			arcRequests.Clear();
			arcTapRequests.Clear();
			autoLaneTapRequests.Clear();
			autoLaneHoldRequests.Clear();
			autoArcRequests.Clear();
			autoArcTapRequests.Clear();
			if (inputHandler != null)
			{
				inputHandler.ResetJudge();
			}
			autoHandler.ResetJudge();
		}
	
		public void ProcessInput(int currentTiming)
		{
			if (!Services.Audio.IsPlayingAndNotStationary)
			{
				return;
			}
			bool autoplay = gameplayData.EnableAutoplayMode.Value;
			if (!(autoplay | isAuto))
			{
				PruneExpiredRequests(currentTiming);
			}
			IInputHandler handler = (autoplay ? autoHandler : inputHandler);
			handler.PollInput();
			handler.HandleTapRequests(currentTiming, laneTapRequests, arcTapRequests);
			handler.HandleLaneHoldRequests(currentTiming, laneHoldRequests);
			handler.HandleArcRequests(currentTiming, arcRequests);
			autoHandler.HandleTapRequests(currentTiming, autoLaneTapRequests, autoArcTapRequests);
			autoHandler.HandleLaneHoldRequests(currentTiming, autoLaneHoldRequests);
			autoHandler.HandleArcRequests(currentTiming, autoArcRequests);
		}
	
		public void RefreshInputHandler()
		{
			OnInputModeChange(Settings.InputMode.Value);
		}
	
		private void PruneExpiredRequests(int currentTiming)
		{
			for (int i = laneTapRequests.Count - 1; i >= 0; i--)
			{
				LaneTapJudgementRequest request = laneTapRequests[i];
				if (currentTiming >= request.ExpireAtTiming)
				{
					request.Receiver.ProcessLaneTapJudgement(currentTiming - request.AutoAtTiming, request.Properties);
					laneTapRequests.RemoveAt(i);
				}
			}
			for (int j = laneHoldRequests.Count - 1; j >= 0; j--)
			{
				LaneHoldJudgementRequest request2 = laneHoldRequests[j];
				if (currentTiming >= request2.ExpireAtTiming)
				{
					request2.Receiver.ProcessLaneHoldJudgement(isExpired: true, request2.IsJudgement, request2.Properties);
					laneHoldRequests.RemoveAt(j);
				}
			}
			for (int k = arcRequests.Count - 1; k >= 0; k--)
			{
				ArcJudgementRequest request3 = arcRequests[k];
				if (currentTiming >= request3.ExpireAtTiming)
				{
					request3.Receiver.ProcessArcJudgement(isExpired: true, request3.IsJudgement, request3.Properties);
					arcRequests.RemoveAt(k);
				}
			}
			for (int arcTapIndex = arcTapRequests.Count - 1; arcTapIndex >= 0; arcTapIndex--)
			{
				ArcTapJudgementRequest request4 = arcTapRequests[arcTapIndex];
				if (currentTiming >= request4.ExpireAtTiming)
				{
					request4.Receiver.ProcessArcTapJudgement(currentTiming - request4.AutoAtTiming, request4.Properties);
					arcTapRequests.RemoveAt(arcTapIndex);
				}
			}
		}
	
		private void Awake()
		{
			Settings.InputMode.OnValueChanged.AddListener(OnInputModeChange);
			OnInputModeChange(Settings.InputMode.Value);
			Vector3 origin = gameplayCamera.WorldToScreenPoint(Vector3.zero);
			float rightX = gameplayCamera.WorldToScreenPoint(new Vector3(4.25f, 0f, 0f)).x;
			float topY = gameplayCamera.WorldToScreenPoint(new Vector3(0f, 2.5f, 0f)).y;
			float halfWidth = (origin.x - rightX) * 0.5f;
			float height = topY - gameplayCamera.WorldToScreenPoint(Vector3.zero).y;
			Values.LaneScreenHitboxBase = new Vector2(halfWidth, height);
			Values.ScreenSizeBase = new Vector2(gameplayCamera.pixelWidth, gameplayCamera.pixelHeight);
			Values.ScreenSize = new Vector2(gameplayCamera.pixelWidth, gameplayCamera.pixelHeight);
		}
	
		private void OnDestroy()
		{
			Settings.InputMode.OnValueChanged.RemoveListener(OnInputModeChange);
		}
	
		/// <summary>Selects the input handler from the persisted input mode: 0/1 are autoplay handlers, 2 touch, 3 controller, 4 mouse, and anything else falls back to the idle handler.</summary>
		private void OnInputModeChange(int modeNum)
		{
			if (inputHandler != null)
			{
				inputHandler.ResetJudge();
			}
			if (modeNum == 0)
			{
				inputHandler = new AutoInputHandler();
				isAuto = true;
			}
			else if (modeNum == 1)
			{
				inputHandler = new AutoControllerInputHandler();
				isAuto = true;
			}
			else
			{
				inputHandler = modeNum switch
				{
					2 => new TouchInputHandler(),
					3 => new ControllerInputHandler(),
					4 => new MouseInputHandler(),
					_ => new IdleInputHandler(),
				};
				isAuto = false;
			}
		}
	
		public JudgementService()
		{
			laneTapRequests = new UnorderedList<LaneTapJudgementRequest>(32);
			laneHoldRequests = new UnorderedList<LaneHoldJudgementRequest>(32);
			arcRequests = new UnorderedList<ArcJudgementRequest>(32);
			arcTapRequests = new UnorderedList<ArcTapJudgementRequest>(32);
			autoLaneTapRequests = new UnorderedList<LaneTapJudgementRequest>(32);
			autoLaneHoldRequests = new UnorderedList<LaneHoldJudgementRequest>(32);
			autoArcRequests = new UnorderedList<ArcJudgementRequest>(32);
			autoArcTapRequests = new UnorderedList<ArcTapJudgementRequest>(32);
			autoHandler = new AutoInputHandler();
			Debug = new NoOpJudgementDebug();
		}
	}
	
}