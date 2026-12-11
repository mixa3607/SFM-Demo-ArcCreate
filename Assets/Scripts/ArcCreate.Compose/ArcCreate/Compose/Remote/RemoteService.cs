using System;
using System.Net;
using System.Text;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Timeline;
using ArcCreate.Remote.Common;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Remote
{
	/// <summary>Compose-side controller for the remote-control session: broadcasts discovery codes, connects to the remote app, and drives state-dependent UI.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class RemoteService : MonoBehaviour, IProtocol
	{
		private enum RemoteState
		{
			Idle,
			Broadcasting,
			Connected,
			Sending
		}
	
		[SerializeField]
		[Header("Icons")]
		private GameObject idleIndicator;
	
		[SerializeField]
		private GameObject broadcastingIndicator;
	
		[SerializeField]
		private GameObject connectedIndicator;
	
		[SerializeField]
		private GameObject sendingIndicator;
	
		[Header("Buttons")]
		[SerializeField]
		private Button startBroadcastButton;
	
		[SerializeField]
		private Button abortBroadcastButton;
	
		[SerializeField]
		private Button broadcastAgainButton;
	
		[SerializeField]
		private Button stopSessionButton;
	
		[SerializeField]
		private Button manualIPButton;
	
		[SerializeField]
		private TMP_InputField manualIPField;
	
		[Header("Others")]
		[SerializeField]
		private TMP_Text descriptionText;
	
		[SerializeField]
		private RemoteDataSender remoteDataSender;
	
		[SerializeField]
		private Marker remoteCurrentTiming;
	
		[SerializeField]
		private RectTransform layout;
	
		[SerializeField]
		private GameObject manualIpFrame;
	
		/// <summary>Six-digit pairing code broadcast to discovery that must match the code returned by the remote client.</summary>
		private string code = "------";
	
		/// <summary>UDP broadcaster that advertises pairing codes on port 16161.</summary>
		private readonly BroadcastSender broadcastSender = new BroadcastSender(16161);
	
		/// <summary>Active message channel to the remote app; also receives inbound abort and timing messages handled by Process.</summary>
		private MessageChannel channel;
	
		/// <summary>HTTP host serving chart, audio, and jacket files to the remote app on port 34743.</summary>
		private FileHoster fileHoster;
	
		private RemoteState state;
	
		public bool IsConnected => state == RemoteState.Connected;
	
		/// <summary>Dispatches inbound remote-control messages, resetting the session on abort and syncing the shared marker on timing updates.</summary>
		public void Process(RemoteControl control, byte[] message)
		{
			switch (control)
			{
			case RemoteControl.Abort:
				OnTargetDisconnect().Forget();
				break;
			case RemoteControl.CurrentTiming:
				SetRemoteMarkerTiming(BitConverter.ToInt32(message, 0)).Forget();
				break;
			}
		}
	
		/// <summary>Applies a session state to indicator icons, button availability, and the localized description text.</summary>
		private void SetState(RemoteState state)
		{
			this.state = state;
			idleIndicator.SetActive(state == RemoteState.Idle);
			broadcastingIndicator.SetActive(state == RemoteState.Broadcasting);
			connectedIndicator.SetActive(state == RemoteState.Connected);
			sendingIndicator.SetActive(state == RemoteState.Sending);
			manualIpFrame.SetActive(state == RemoteState.Idle);
			manualIPButton.interactable = state == RemoteState.Idle;
			manualIPField.interactable = state == RemoteState.Idle;
			startBroadcastButton.gameObject.SetActive(state == RemoteState.Idle);
			abortBroadcastButton.gameObject.SetActive(state == RemoteState.Broadcasting);
			broadcastAgainButton.gameObject.SetActive(state == RemoteState.Broadcasting);
			stopSessionButton.gameObject.SetActive(state == RemoteState.Connected);
			if (state == RemoteState.Idle)
			{
				descriptionText.text = I18n.S("Remote.Description.Idle");
			}
			else if (state == RemoteState.Broadcasting)
			{
				descriptionText.text = I18n.S("Remote.Description.Broadcasting", new object[] { code });
			}
			else
			{
				descriptionText.text = I18n.S("Remote.Description.Connected", new object[] { channel.IPAddress, channel.SendToPort });
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(layout);
		}
	
		private void Awake()
		{
			startBroadcastButton.onClick.AddListener(StartBroadcast);
			abortBroadcastButton.onClick.AddListener(StopSession);
			broadcastAgainButton.onClick.AddListener(BroadcastAgain);
			stopSessionButton.onClick.AddListener(StopSession);
			manualIPButton.onClick.AddListener(StartManualIP);
			manualIPField.onSubmit.AddListener(StartManualIPField);
			I18n.OnLocaleChanged += OnLocaleChanged;
			SetState(RemoteState.Idle);
		}
	
		private void OnDestroy()
		{
			startBroadcastButton.onClick.RemoveListener(StartBroadcast);
			abortBroadcastButton.onClick.RemoveListener(StopSession);
			broadcastAgainButton.onClick.RemoveListener(BroadcastAgain);
			stopSessionButton.onClick.RemoveListener(StopSession);
			manualIPButton.onClick.RemoveListener(StartManualIP);
			manualIPField.onSubmit.RemoveListener(StartManualIPField);
			I18n.OnLocaleChanged -= OnLocaleChanged;
			Dispose();
		}
	
		private void OnLocaleChanged()
		{
			SetState(state);
		}
	
		/// <summary>Connects to a user-entered IP address, notifying an error popup when the address fails to parse.</summary>
		private void StartManualIPField(string ipstr)
		{
			DisposeAny();
			if (!IPAddress.TryParse(ipstr, out IPAddress address))
			{
				Services.Popups.Notify(Severity.Error, I18n.S("Remote.Exception.InvalidIP"));
				return;
			}
			channel = new MessageChannel(this);
			channel.OnError += OnChannelError;
			channel.SetupListener(61616);
			StartSession(address, null).Forget();
			manualIPButton.interactable = false;
			manualIPField.interactable = false;
		}
	
		private void StartManualIP()
		{
			StartManualIPField(manualIPField.text);
		}
	
		/// <summary>Generates and broadcasts a new pairing code, then listens for a remote client on port 61616.</summary>
		private void StartBroadcast()
		{
			code = GenerateRandomMessage();
			broadcastSender.Broadcast(code);
			DisposeAny();
			SetState(RemoteState.Broadcasting);
			channel = new MessageChannel(this);
			channel.OnError += OnChannelError;
			channel.SetupListener(61616);
			channel.WaitForConnection(code, OnClientConnect);
			Debug.Log(string.Format("Compose: Sent broadcast to port {0} {1}", 16161, code));
			Debug.Log(string.Format("Compose: Start listening on port {0}", 61616));
		}
	
		private void BroadcastAgain()
		{
			code = GenerateRandomMessage();
			broadcastSender.Broadcast(code);
			channel.UpdateCode(code);
			Debug.Log(string.Format("Compose: Sent broadcast to port {0} {1}", 16161, code));
			SetState(RemoteState.Broadcasting);
		}
	
		private async UniTask StartSession(IPAddress ipAddress, string code)
		{
			await SwitchToMainThreadAsync();
			if (fileHoster != null && fileHoster.IsRunning)
			{
				fileHoster.Dispose();
				fileHoster = null;
			}
			await channel.SetupSender(ipAddress, 16161, code);
			fileHoster = new FileHoster(34743, remoteDataSender);
			while (!fileHoster.IsRunning)
			{
				await UniTask.NextFrame();
			}
			remoteDataSender.SetTarget(channel);
			SetState(RemoteState.Connected);
			Debug.Log(string.Format("Compose: Started session with {0}:{1} {2}", ipAddress, 16161, code));
		}
	
		private void StopSession()
		{
			Dispose();
			remoteDataSender.RemoveTarget();
			SetState(RemoteState.Idle);
			Debug.Log("Compose: Stopped session");
		}
	
		private void Dispose()
		{
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.Abort, Encoding.ASCII.GetBytes("From Compose"));
			}
			broadcastSender.Broadcast("abort");
			DisposeAny();
		}
	
		private async UniTask OnTargetDisconnect()
		{
			await SwitchToMainThreadAsync();
			DisposeAny();
			SetState(RemoteState.Idle);
			broadcastSender.Broadcast("abort");
			remoteDataSender.RemoveTarget();
			Debug.Log("Compose: Target disconnected");
			Services.Popups.Notify(Severity.Info, I18n.S("Remote.State.TargetDisconnected.Compose"));
		}
	
		private void OnChannelError()
		{
			OnTargetDisconnect().Forget();
		}
	
		private string GenerateRandomMessage()
		{
			return UnityEngine.Random.Range(0, 999999).ToString("D6");
		}
	
		private void OnClientConnect(IPAddress ipAddress)
		{
			StartSession(ipAddress, code).Forget();
		}
	
		private void DisposeAny()
		{
			if (channel != null && channel.IsRunning)
			{
				channel.Dispose();
				channel.OnError -= OnChannelError;
				channel = null;
			}
			if (fileHoster != null && fileHoster.IsRunning)
			{
				fileHoster.Dispose();
				fileHoster = null;
			}
		}
	
		/// <summary>Moves the shared remote timing marker unless the user is currently dragging it.</summary>
		private async UniTask SetRemoteMarkerTiming(int timing)
		{
			await SwitchToMainThreadAsync();
			if (!remoteCurrentTiming.IsDragging)
			{
				remoteCurrentTiming.SetTiming(timing);
			}
		}
	
		private static async UniTask SwitchToMainThreadAsync()
		{
			SwitchToMainThreadAwaitable.Awaiter awaiter = UniTask.SwitchToMainThread().GetAwaiter();
			if (!awaiter.IsCompleted)
			{
				UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
				awaiter.UnsafeOnCompleted(() => completionSource.TrySetResult());
				await completionSource.Task;
			}
			awaiter.GetResult();
		}
	}
	
}