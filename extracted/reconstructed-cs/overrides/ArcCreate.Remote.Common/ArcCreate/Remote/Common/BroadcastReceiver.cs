using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

namespace ArcCreate.Remote.Common;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-22-40-809Z-676748d3", Notes = 0)]
public class BroadcastReceiver : IDisposable
{
	public delegate void OnBroadcastDelegate(IPAddress ipAddress, string message);

	private readonly UdpClient udpClient;

	private readonly Thread thread;

	private readonly int port;

	public event OnBroadcastDelegate OnBroadcastReceived;

	public bool IsRunning { get; private set; }

	public BroadcastReceiver(int port)
	{
		this.port = port;
		IsRunning = true;
		IPEndPoint localEP = new IPEndPoint(IPAddress.Any, port);
		udpClient = new UdpClient();
		udpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
		udpClient.ExclusiveAddressUse = false;
		udpClient.Client.Bind(localEP);
		thread = new Thread(Receive)
		{
			IsBackground = true
		};
		thread.Start();
	}

	public void Dispose()
	{
		udpClient.Close();
		udpClient.Close();
		thread.Abort();
		IsRunning = false;
	}

	private void Receive()
	{
		IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, port);
		while (true)
		{
			try
			{
				byte[] bytes = udpClient.Receive(ref remoteEP);
				string message = Encoding.ASCII.GetString(bytes);
				OnBroadcastReceived?.Invoke(remoteEP.Address, message);
			}
			catch (Exception ex)
			{
				Debug.Log("Error receiving " + ex.Message);
			}
		}
	}
}
