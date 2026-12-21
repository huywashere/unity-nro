using System;
using System.Text;
using UnityEngine;

namespace Game1
{
	public class myReader
	{
		public sbyte[] buffer;

		private int posRead;

		private int posMark;

		private bool eofReported;

		private sbyte packetCommand;

		public myReader(sbyte[] data, sbyte packetCommand = 0)
		{
			buffer = data;
			this.packetCommand = packetCommand;
		}

		public sbyte readSByte()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			// Some map packets omit optional trailing fields. Do not let IL2CPP
			// turn an EOF read into an unrecoverable WebAssembly bounds trap.
			if (buffer == null || posRead < 0 || posRead >= buffer.Length)
			{
				if (!eofReported)
				{
					eofReported = true;
					Debug.LogWarning("NRO packet " + packetCommand + " EOF at " + posRead + "/" + (buffer == null ? 0 : buffer.Length));
				}
				throw new System.IO.EndOfStreamException("NRO packet " + packetCommand + " ended at " + posRead);
			}
#endif
			if (buffer != null && posRead >= 0 && posRead < buffer.Length)
			{
				return buffer[posRead++];
			}
			posRead = buffer == null ? 0 : buffer.Length;
			throw new Exception(" loi doc sbyte eof ");
		}

		public sbyte readByte()
		{
			return readSByte();
		}

		public void mark(int readlimit)
		{
			posMark = posRead;
		}

		public void reset()
		{
			posRead = posMark;
		}

		public byte readUnsignedByte()
		{
			return convertSbyteToByte(readSByte());
		}

		public short readShort()
		{
			short num = 0;
			for (int i = 0; i < 2; i++)
			{
				num <<= 8;
				short num2 = num;
				short num3 = 255;
				num = (short)(num2 | (num3 & readUnsignedByte()));
			}
			return num;
		}

		public ushort readUnsignedShort()
		{
			ushort num = 0;
			for (int i = 0; i < 2; i++)
			{
				num <<= 8;
				ushort num2 = num;
				ushort num3 = 255;
				num = (ushort)(num2 | (num3 & readUnsignedByte()));
			}
			return num;
		}

		public int readInt()
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				num <<= 8;
				int num2 = num;
				int num3 = 255;
				num = num2 | (num3 & readUnsignedByte());
			}
			return num;
		}

		public long readLong()
		{
			long num = 0L;
			for (int i = 0; i < 8; i++)
			{
				num <<= 8;
				long num2 = num;
				long num3 = 255L;
				num = num2 | (num3 & readUnsignedByte());
			}
			return num;
		}

		public bool readBool()
		{
			return readSByte() > 0;
		}

		public bool readBoolean()
		{
			return readSByte() > 0;
		}

		public string readStringUTF()
		{
			short num = readShort();
			if (num < 0 || num > available())
			{
				throw new System.IO.InvalidDataException("Invalid UTF length: " + num);
			}
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = convertSbyteToByte(readSByte());
			}
			return new UTF8Encoding().GetString(array);
		}

		public string readUTF()
		{
			return readStringUTF();
		}

		public int read(ref sbyte[] data)
		{
			if (data == null)
			{
				return 0;
			}
			if (data.Length > available())
			{
				throw new System.IO.EndOfStreamException("Not enough bytes for array");
			}
			int num = 0;
			for (int i = 0; i < data.Length; i++)
			{
				data[i] = readSByte();
				num++;
			}
			return num;
		}

		public void readFully(ref sbyte[] data)
		{
			if (data != null && data.Length + posRead <= buffer.Length)
			{
				for (int i = 0; i < data.Length; i++)
				{
					data[i] = readSByte();
				}
			}
		}

		public int available()
		{
			return buffer == null ? 0 : System.Math.Max(0, buffer.Length - posRead);
		}

		public static byte convertSbyteToByte(sbyte var)
		{
			if (var > 0)
			{
				return (byte)var;
			}
			return (byte)(var + 256);
		}

		public void Close()
		{
			buffer = null;
		}

		public void read(ref sbyte[] data, int arg1, int arg2)
		{
			if (data == null)
			{
				return;
			}
			if (arg1 < 0 || arg2 < 0 || arg1 > data.Length || arg2 > data.Length - arg1 || arg2 > available())
			{
				throw new System.IO.EndOfStreamException("Invalid array read range");
			}
			for (int i = 0; i < arg2; i++)
			{
				data[i + arg1] = readSByte();
			}
		}
	}
}
