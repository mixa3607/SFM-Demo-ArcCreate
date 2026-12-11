using System;
using System.Collections.Generic;

namespace ArcCreate.Remote.Common;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-22-40-809Z-676748d3", Notes = 0)]
public class MessagePackager
{
	public const int ControlBytes = 2;

	public const int LengthBytes = 4;

	private readonly Queue<(RemoteControl control, byte[] message)> messageQueue;

	private readonly byte[] headerBytes;

	private byte[] messageBytes;

	private int headerBytesSoFar;

	private int messageBytesSoFar;

	public void ProcessMessage(byte[] buffer, int offset, int length)
	{
		if (length <= 0)
		{
			return;
		}
		int end = offset + length;
		while (headerBytesSoFar < Math.Min(headerBytes.Length, end))
		{
			headerBytes[headerBytesSoFar] = buffer[offset];
			headerBytesSoFar++;
			offset++;
		}
		headerBytesSoFar = Math.Min(headerBytes.Length, end);
		if (messageBytes == null)
		{
			if (headerBytesSoFar == headerBytes.Length)
			{
				uint messageLength = BitConverter.ToUInt32(headerBytes, 2);
				if (messageLength == 0)
				{
					byte[] controlBytes = new byte[ControlBytes];
					Array.Copy(headerBytes, controlBytes, ControlBytes);
					RemoteControl control = (RemoteControl)(short)BitConverter.ToUInt16(controlBytes, 0);
					messageQueue.Enqueue((control, new byte[0]));
					messageBytes = null;
					headerBytesSoFar = 0;
					messageBytesSoFar = 0;
					ProcessMessage(buffer, offset, end - offset);
					return;
				}
				messageBytes = new byte[messageLength];
				messageBytesSoFar = 0;
			}
			if (messageBytes == null)
			{
				return;
			}
		}
		if (offset >= end)
		{
			return;
		}
		while (true)
		{
			messageBytes[messageBytesSoFar] = buffer[offset];
			messageBytesSoFar++;
			if (messageBytesSoFar == messageBytes.Length)
			{
				break;
			}
			offset++;
			if (offset >= end)
			{
				return;
			}
		}
		byte[] controlBytes2 = new byte[ControlBytes];
		Array.Copy(headerBytes, controlBytes2, ControlBytes);
		RemoteControl control2 = (RemoteControl)(short)BitConverter.ToUInt16(controlBytes2, 0);
		messageQueue.Enqueue((control2, messageBytes));
		messageBytes = null;
		headerBytesSoFar = 0;
		messageBytesSoFar = 0;
		ProcessMessage(buffer, offset + 1, end - offset - 1);
	}

	public bool HasQueuedMessage(out RemoteControl control, out byte[] message)
	{
		if (messageQueue.Count > 0)
		{
			(control, message) = messageQueue.Dequeue();
			return true;
		}
		control = RemoteControl.Invalid;
		message = null;
		return false;
	}

	public byte[] CreateHeader(RemoteControl control, int length)
	{
		byte[] header = new byte[ControlBytes + LengthBytes];
		byte[] controlBytes = BitConverter.GetBytes((ushort)control);
		byte[] lengthBytes = BitConverter.GetBytes(length);
		Array.Copy(controlBytes, 0, header, 0, ControlBytes);
		Array.Copy(lengthBytes, 0, header, ControlBytes, LengthBytes);
		return header;
	}

	public MessagePackager()
	{
		messageQueue = new Queue<(RemoteControl control, byte[] message)>();
		headerBytes = new byte[ControlBytes + LengthBytes];
	}
}
