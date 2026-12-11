using System;
using System.IO;

namespace ArcCreate.Utility.Base62;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public class BitStream : Stream
{
	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => true;

	public override long Length => Source.Length << 3;

	public override long Position { get; set; }

	private byte[] Source { get; set; }

	public BitStream(int capacity)
	{
		Source = new byte[capacity];
	}

	public BitStream(byte[] source)
	{
		Source = source;
	}

	public override void Flush()
	{
		NotImplementedException exception = new NotImplementedException();
		throw exception;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		long bitPosition = Position + offset;
		long sourceByte = bitPosition >> 3;
		int sourceBit = (int)(bitPosition & 7);
		int bufferByte = 0;
		int bufferBit = 0;
		while (bitPosition < Position + offset + count)
		{
			if (bitPosition >= Length)
			{
				break;
			}
			if ((Source[sourceByte] & (1 << (7 - sourceBit))) != 0)
			{
				buffer[bufferByte] |= (byte)(1 << (7 - bufferBit));
			}
			else
			{
				buffer[bufferByte] &= (byte)~(1 << (7 - bufferBit));
			}
			bitPosition++;
			sourceBit++;
			if (sourceBit == 8)
			{
				sourceBit = 0;
				sourceByte++;
			}
			bufferBit++;
			if (bufferBit == 8)
			{
				bufferBit = 0;
				bufferByte++;
			}
		}
		long startPosition = Position;
		Position = bitPosition;
		return (int)(bitPosition - startPosition - offset);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
			case SeekOrigin.Begin:
				Position = offset;
				break;
			case SeekOrigin.Current:
				Position += offset;
				break;
			case SeekOrigin.End:
				Position = Length + offset;
				break;
		}
		return Position;
	}

	public override void SetLength(long value)
	{
		NotImplementedException exception = new NotImplementedException();
		throw exception;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		long bitPosition = Position;
		if (bitPosition < Position + count)
		{
			int bufferByte = offset >> 3;
			int bufferBit = offset & 7;
			long sourceByte = bitPosition >> 3;
			int sourceBit = (int)(bitPosition & 7);
			while (true)
			{
				if (bitPosition >= Length)
				{
					break;
				}
				if ((buffer[bufferByte] & (1 << (7 - bufferBit))) != 0)
				{
					Source[sourceByte] |= (byte)(1 << (7 - sourceBit));
				}
				else
				{
					Source[sourceByte] &= (byte)~(1 << (7 - sourceBit));
				}
				bitPosition++;
				sourceBit++;
				if (sourceBit == 8)
				{
					sourceBit = 0;
					sourceByte++;
				}
				bufferBit++;
				if (bufferBit == 8)
				{
					bufferBit = 0;
					bufferByte++;
				}
				if (bitPosition >= Position + count)
				{
					break;
				}
			}
		}
		Position = bitPosition;
	}
}
