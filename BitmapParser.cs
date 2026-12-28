using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace ResourceExtractor;

[SupportedOSPlatform("windows")]
public static class BitmapParser {
	public static Bitmap Parse(ref SpanReader reader, ImageHeader header, bool ignoreAlpha = false) {
		var result = new Bitmap(header.Width, header.Height, PixelFormat.Format32bppArgb);
		try {
			var raw = result.LockBits(new Rectangle(0, 0, result.Width, result.Height), ImageLockMode.WriteOnly, result.PixelFormat);

			var pixelCount = header.Height * header.Width;

			unsafe {
				var buffer = (byte*) raw.Scan0;

				Color[] palette = null;
				Span<byte> bitFields = null;
				var eightCount = header.BitCount == 8;
				if (eightCount) { // 8-bit, with palette
					palette = new Color[0x100];
					for (var i = 0; i < 0x100; ++i) {
						palette[i] = ReadColor(ref reader, 0x20);
					}

					bitFields = reader.ReadSpan<byte>(pixelCount);
				}

				for (var pixel = 0; pixel < pixelCount; ++pixel) {
					var color = eightCount ? palette[bitFields[pixel]] : ReadColor(ref reader, header.BitCount);
					buffer[4 * pixel + 0] = color.B;
					buffer[4 * pixel + 1] = color.G;
					buffer[4 * pixel + 2] = color.R;
					buffer[4 * pixel + 3] = ignoreAlpha ? (byte) 0xFF : color.A;
				}
			}

			result.UnlockBits(raw);

			result.RotateFlip(RotateFlipType.RotateNoneFlipY);
		} catch {
			result.Dispose();
			throw;
		}

		return result;
	}

	private static Color DecodeRGB565(ushort C) =>
		Color.FromArgb(((C & 0xF800) >> 11) * 0xFF / 0x1F, ((C & 0x07E0) >> 5) * 0xFF / 0x3F, (C & 0x001F) * 0xFF / 0x1F);

	public static Color ReadColor(ref SpanReader reader, int bitDepth) {
		switch (bitDepth) {
			case 8:
				return reader.ReadU8().Let(gray => Color.FromArgb(gray, gray, gray));
			case 16:
				return DecodeRGB565(reader.ReadU16());
			case 24: {
					var b = reader.ReadU8();
					var g = reader.ReadU8();
					var r = reader.ReadU8();
					return Color.FromArgb(0xFF, r, g, b);
				}
			case 32: {
					var b = reader.ReadU8();
					var g = reader.ReadU8();
					var r = reader.ReadU8();
					var a = reader.ReadU8();
					return Color.FromArgb(a < 0x80 ? 2 * a : 0xFF, r, g, b);
				}
			default:
				return Color.HotPink;
		}
	}
}
