using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class ImageHelper
{
	public class Size
	{
		public int Width { get; private set; }

		public int Height { get; private set; }

		public Size(int width, int height)
		{
			Width = width;
			Height = height;
		}
	}

	private const string errorMessage = "Could not recognise image format.";

	private static Dictionary<byte[], Func<BinaryReader, Size>> imageFormatDecoders = new Dictionary<byte[], Func<BinaryReader, Size>>
	{
		{
			new byte[2] { 66, 77 },
			DecodeBitmap
		},
		{
			new byte[6] { 71, 73, 70, 56, 55, 97 },
			DecodeGif
		},
		{
			new byte[6] { 71, 73, 70, 56, 57, 97 },
			DecodeGif
		},
		{
			new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 },
			DecodePng
		},
		{
			new byte[2] { 255, 216 },
			DecodeJfif
		}
	};

	public static Size GetDimensions(string path)
	{
		using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(path)))
		{
			try
			{
				return GetDimensions(binaryReader);
			}
			catch (ArgumentException ex)
			{
				if (ex.Message.StartsWith("Could not recognise image format."))
				{
					throw new ArgumentException("Could not recognise image format.", "path", ex);
				}
				throw ex;
			}
		}
	}

	public static Size GetDimensions(BinaryReader binaryReader)
	{
		int num = imageFormatDecoders.Keys.OrderByDescending((byte[] x) => x.Length).First().Length;
		byte[] array = new byte[num];
		for (int num2 = 0; num2 < num; num2++)
		{
			array[num2] = binaryReader.ReadByte();
			foreach (KeyValuePair<byte[], Func<BinaryReader, Size>> imageFormatDecoder in imageFormatDecoders)
			{
				if (array.StartsWith(imageFormatDecoder.Key))
				{
					return imageFormatDecoder.Value(binaryReader);
				}
			}
		}
		throw new ArgumentException("Could not recognise image format.", "binaryReader");
	}

	private static bool StartsWith(this byte[] thisBytes, byte[] thatBytes)
	{
		for (int i = 0; i < thatBytes.Length; i++)
		{
			if (thisBytes[i] != thatBytes[i])
			{
				return false;
			}
		}
		return true;
	}

	private static short ReadLittleEndianInt16(this BinaryReader binaryReader)
	{
		byte[] array = new byte[2];
		for (int i = 0; i < 2; i++)
		{
			array[1 - i] = binaryReader.ReadByte();
		}
		return BitConverter.ToInt16(array, 0);
	}

	private static int ReadLittleEndianInt32(this BinaryReader binaryReader)
	{
		byte[] array = new byte[4];
		for (int i = 0; i < 4; i++)
		{
			array[3 - i] = binaryReader.ReadByte();
		}
		return BitConverter.ToInt32(array, 0);
	}

	private static Size DecodeBitmap(BinaryReader binaryReader)
	{
		binaryReader.ReadBytes(16);
		int width = binaryReader.ReadInt32();
		int height = binaryReader.ReadInt32();
		return new Size(width, height);
	}

	private static Size DecodeGif(BinaryReader binaryReader)
	{
		int width = binaryReader.ReadInt16();
		int height = binaryReader.ReadInt16();
		return new Size(width, height);
	}

	private static Size DecodePng(BinaryReader binaryReader)
	{
		binaryReader.ReadBytes(8);
		int width = binaryReader.ReadLittleEndianInt32();
		int height = binaryReader.ReadLittleEndianInt32();
		return new Size(width, height);
	}

	private static Size DecodeJfif(BinaryReader binaryReader)
	{
		while (binaryReader.ReadByte() == byte.MaxValue)
		{
			byte b = binaryReader.ReadByte();
			short num = binaryReader.ReadLittleEndianInt16();
			if (b == 192)
			{
				binaryReader.ReadByte();
				int height = binaryReader.ReadLittleEndianInt16();
				int width = binaryReader.ReadLittleEndianInt16();
				return new Size(width, height);
			}
			binaryReader.ReadBytes(num - 2);
		}
		throw new ArgumentException("Could not recognise image format.");
	}
}
