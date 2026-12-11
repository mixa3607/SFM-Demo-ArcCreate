using System.IO;
using System.Text;

namespace ArcCreate.Utility.Base62
{
	/// <summary>Provides Base62 extension methods that pack arbitrary bytes into a 6-bit alphabet string and back via BitStream.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class EncodingExtensions
	{
		/// <summary>Six-bit alphabet where indexes 60 and 61 ('y' and 'z') act as escape markers for the reserved high-valued groups.</summary>
		private const string Base62CodingSpace = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
	
		/// <summary>Encodes the byte array into Base62, using 'y'/'z' escapes followed by a one-bit seek back for groups 30/31 and a partial final symbol for trailing bits.</summary>
		public static string ToBase62(this byte[] original)
		{
			StringBuilder sb = new StringBuilder();
			BitStream bitStream = new BitStream(original);
			byte[] buffer = new byte[1];
			while (true)
			{
				buffer[0] = 0;
				int read = bitStream.Read(buffer, 0, 6);
				switch (read)
				{
				case 6:
					if (buffer[0] >> 3 == 31)
					{
						sb.Append(Base62CodingSpace[61]);
						bitStream.Seek(-1L, SeekOrigin.Current);
					}
					else if (buffer[0] >> 3 == 30)
					{
						sb.Append(Base62CodingSpace[60]);
						bitStream.Seek(-1L, SeekOrigin.Current);
					}
					else
					{
						sb.Append(Base62CodingSpace[buffer[0] >> 2]);
					}
					continue;
				case 0:
					return sb.ToString();
				default:
					sb.Append(Base62CodingSpace[buffer[0] >> (8 - read)]);
					return sb.ToString();
				}
			}
		}
	
		/// <summary>Decodes a Base62 string into bytes, validating that the last symbol has no bits beyond the final partial group and throwing InvalidDataException otherwise.</summary>
		public static byte[] FromBase62(this string base62)
		{
			BitStream bitStream = new BitStream(new byte[base62.Length * 6 / 8]);
			for (int i = 0; i < base62.Length; i++)
			{
				int value = Base62CodingSpace.IndexOf(base62[i]);
				if (i != base62.Length - 1)
				{
					byte[] buffer = new byte[1];
					if (value == 61)
					{
						buffer[0] = 248;
						bitStream.Write(buffer, 0, 5);
					}
					else if (value == 60)
					{
						buffer[0] = 240;
						bitStream.Write(buffer, 0, 5);
					}
					else
					{
						buffer[0] = (byte)value;
						bitStream.Write(buffer, 2, 6);
					}
				}
				else
				{
					long remainder = bitStream.Position % 8;
					if (remainder == 0)
					{
						throw new InvalidDataException("an extra character was found");
					}
					if (value >> (int)(8 - remainder) > 0)
					{
						throw new InvalidDataException("invalid ending character was found");
					}
					byte[] lastBuffer = new byte[1];
					lastBuffer[0] = (byte)(value << (int)remainder);
					bitStream.Write(lastBuffer, 0, (int)(8 - remainder));
				}
			}
			byte[] result = new byte[bitStream.Position / 8];
			bitStream.Seek(0L, SeekOrigin.Begin);
			bitStream.Read(result, 0, result.Length * 8);
			return result;
		}
	}
	
}