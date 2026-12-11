using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ArcCreate.Remote.Common
{
	/// <summary>Sends ASCII payloads as UDP broadcasts to a fixed port, using a throwaway client per message so callers need no socket state.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-52-44-200Z-6a176bc7", Notes = 0)]
	public class BroadcastSender
	{
		/// <summary>Instance only kept so Destroy can release it; Broadcast never sends through this client.</summary>
		private readonly UdpClient udpClient;
	
		/// <summary>Destination UDP port for every broadcast sent by this instance.</summary>
		private readonly int port;
	
		public BroadcastSender(int port)
		{
			this.port = port;
		}
	
		/// <summary>Creates a temporary UdpClient with ReuseAddress enabled and broadcasts the ASCII-encoded message, then disposes the client.</summary>
		public void Broadcast(string msg)
		{
			UdpClient udpClient = new UdpClient();
			udpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
			IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, port);
			Encoding aSCII = Encoding.ASCII;
			byte[] bytes = aSCII.GetBytes(msg);
			udpClient.EnableBroadcast = true;
			udpClient.Send(bytes, bytes.Length, endPoint);
			udpClient.Dispose();
		}
	
		/// <summary>Disposes the long-lived UdpClient instance held by the field.</summary>
		public void Destroy()
		{
			udpClient.Dispose();
		}
	}
	
}