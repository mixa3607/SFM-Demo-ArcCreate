using System;
using System.Collections.Generic;

namespace ArcCreate.Remote.Common
{
	/// <summary>Incrementally parses a byte stream of [control:2][length:4] headers plus payloads into queued (RemoteControl, message) pairs, and builds outgoing headers for MessageChannel.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-22-40-809Z-676748d3", Notes = 0)]
	public class MessagePackager
	{
		/// <summary>Size of the big-endian RemoteControl field at the start of every message header.</summary>
		public const int ControlBytes = 2;
	
		/// <summary>Size of the little-endian uint payload-length field that follows the control field.</summary>
		public const int LengthBytes = 4;
	
		private readonly Queue<(RemoteControl control, byte[] message)> messageQueue;
	
		/// <summary>Staging buffer for the fixed-size header of the message currently being received.</summary>
		private readonly byte[] headerBytes;
	
		/// <summary>Payload buffer for the message currently being received, or null while awaiting a completed header.</summary>
		private byte[] messageBytes;
	
		private int headerBytesSoFar;
	
		private int messageBytesSoFar;
	
		/// <summary>Consumes a chunk of the incoming stream, buffering partial headers/payloads and enqueueing each fully received message.</summary>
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
	
		/// <summary>Dequeues the oldest received message, returning false and RemoteControl.Invalid when the queue is empty.</summary>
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
	
		/// <summary>Serializes a control value and payload length into a header prefix for an outgoing message.</summary>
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
	
}