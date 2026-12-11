using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Remote.Common
{
	/// <summary>Duplex TCP channel that pairs a background listener with a sender connection, framing traffic through MessagePackager and dispatching decoded messages to an IProtocol.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-22-40-809Z-676748d3", Notes = 1)]
	public class MessageChannel : IDisposable
	{
		private TcpListener listener;
	
		private TcpClient targetClient;
	
		private Thread listenerThread;
	
		private int listenOnPort;
	
		private int sendToPort;
	
		private IPAddress ip;
	
		private readonly IProtocol protocol;
	
		private readonly MessagePackager packager;
	
		/// <summary>Set by WaitForConnection so the next matching StartConnection message triggers the onConnected callback.</summary>
		private bool waitingForConnection;
	
		/// <summary>ASCII pairing code a remote sender must include in its StartConnection message to be accepted.</summary>
		private string code = string.Empty;
	
		/// <summary>Invoked with the remote address once an incoming connection presents the expected pairing code.</summary>
		private Action<IPAddress> onConnected;
	
		public event Action OnError;
	
		public bool IsRunning { get; private set; }
	
		public IPAddress IPAddress => ip;
	
		public int SendToPort => sendToPort;
	
		public MessageChannel(IProtocol protocol)
		{
			this.protocol = protocol;
			packager = new MessagePackager();
		}
	
		public void SetupListener(int listenOnPort)
		{
			this.listenOnPort = listenOnPort;
			if (IsRunning)
			{
				throw new InvalidOperationException("Message channel is already running");
			}
			Thread thread = new Thread(ListenForData);
			thread.IsBackground = true;
			listenerThread = thread;
			thread.Start();
		}
	
		/// <summary>Starts a background connect thread and, once connected or timed out, sends StartConnection carrying the pairing code before marking the channel running.</summary>
		public async UniTask SetupSender(IPAddress ip, int sendToPort, string code, int timeoutMs = 10000)
		{
			this.ip = ip;
			this.sendToPort = sendToPort;
			Thread connectThread = new Thread(TryConnectToTcpServer);
			connectThread.Start();
			UniTask timeout = UniTask.Delay(timeoutMs);
			while (targetClient == null && timeout.Status == UniTaskStatus.Pending)
			{
				await UniTask.NextFrame();
			}
			connectThread.Abort();
			if (targetClient == null)
			{
				await UniTask.FromException(new Exception(string.Format("Could not connect to target client {0}:{1}", ip, sendToPort)));
			}
			byte[] msg = ((code == null) ? null : Encoding.ASCII.GetBytes(code));
			SendMessage(RemoteControl.StartConnection, msg);
			IsRunning = true;
		}
	
		/// <summary>Arms the listener to accept the next connection whose StartConnection code matches and report its address.</summary>
		public void WaitForConnection(string code, Action<IPAddress> onConnected)
		{
			waitingForConnection = true;
			this.code = code;
			this.onConnected = onConnected;
		}
	
		public void UpdateCode(string code)
		{
			this.code = code;
		}
	
		/// <summary>Writes a framed header plus optional payload, silently skipping when no live target client is connected.</summary>
		public void SendMessage(RemoteControl control, byte[] msg)
		{
			try
			{
				if (targetClient == null || !targetClient.Connected)
				{
					return;
				}
				NetworkStream stream = targetClient.GetStream();
				if (!stream.CanWrite)
				{
					throw new Exception("Socket stream is not writable");
				}
				if (msg == null)
				{
					byte[] header = packager.CreateHeader(control, 0);
					stream.Write(header, 0, header.Length);
				}
				else
				{
					byte[] header = packager.CreateHeader(control, msg.Length);
					stream.Write(header, 0, header.Length);
					stream.Write(msg, 0, msg.Length);
				}
				stream.Flush();
			}
			catch (SocketException ex)
			{
				Debug.LogError("Socket exception: " + listenOnPort.ToString() + " " + ex?.ToString());
			}
		}
	
		public void Dispose()
		{
			IsRunning = false;
			if (targetClient != null)
			{
				targetClient.Close();
			}
			if (targetClient != null)
			{
				targetClient.Dispose();
			}
			listener.Stop();
			listenerThread.Abort();
		}
	
		private void TryConnectToTcpServer()
		{
			while (targetClient == null)
			{
				try
				{
					targetClient = new TcpClient(ip.ToString(), sendToPort);
				}
				catch (Exception ex)
				{
					Debug.LogError("On client connect exception " + ip.ToString() + ":" + sendToPort.ToString() + " " + ex?.ToString());
					targetClient = null;
				}
				Thread.Sleep(1000);
			}
		}
	
		/// <summary>Accept loop that reads frames into a 5 MiB buffer, handles connection handshakes, forwards messages to the protocol, and raises OnError on socket failure.</summary>
		private void ListenForData()
		{
			listener = new TcpListener(IPAddress.Any, listenOnPort);
			listener.Start();
			byte[] buffer = new byte[5242880];
			try
			{
				while (true)
				{
					using TcpClient tcpClient = listener.AcceptTcpClient();
					using NetworkStream stream = tcpClient.GetStream();
					while (true)
					{
						int read = stream.Read(buffer, 0, buffer.Length);
						if (read == 0)
						{
							break;
						}
						packager.ProcessMessage(buffer, 0, read);
						RemoteControl control;
						byte[] message;
						while (packager.HasQueuedMessage(out control, out message))
						{
							if (control == RemoteControl.StartConnection && waitingForConnection && (code == null || code == Encoding.ASCII.GetString(message)))
							{
								EndPoint remoteEndPoint = tcpClient.Client.RemoteEndPoint;
								ip = ((IPEndPoint)remoteEndPoint).Address;
								onConnected?.Invoke(ip);
							}
							protocol.Process(control, message);
						}
					}
				}
			}
			catch (InvalidOperationException ex)
			{
				Debug.LogError("Invalid operation exception: " + ex?.ToString());
			}
			catch (SocketException ex)
			{
				Debug.LogError("Socket exception: " + ex?.ToString());
				OnError?.Invoke();
			}
		}
	}
	
}