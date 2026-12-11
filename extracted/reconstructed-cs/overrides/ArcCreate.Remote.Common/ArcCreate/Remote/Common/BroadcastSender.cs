using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ArcCreate.Remote.Common;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-52-44-200Z-6a176bc7", Notes = 0)]
public class BroadcastSender
{
	private readonly UdpClient udpClient;

	private readonly int port;

	public BroadcastSender(int port)
	{
		this.port = port;
	}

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

	public void Destroy()
	{
		udpClient.Dispose();
	}
}
