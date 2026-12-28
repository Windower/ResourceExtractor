using System;
using System.Drawing;
using System.IO;
using System.Runtime.Versioning;

namespace ResourceExtractor; 

[SupportedOSPlatform("windows")]
public static class ImageParser {
	public static Bitmap Parse(Span<byte> bytes, bool ignoreAlpha = false) {
		var reader = new SpanReader(bytes);
		reader.Skip(0x30);
		var flag = reader.ReadU8();
		reader.Skip(0x10);
		var header = reader.Read<ImageHeader>();

		switch (header.Type) {
			case ImageType.DXT1:
			case ImageType.DXT2:
			case ImageType.DXT3:
			case ImageType.DXT4:
			case ImageType.DXT5:
				reader.Skip(8); // Unknown 8 bytes
				return DxtParser.Parse(ref reader, header, ignoreAlpha);
			case ImageType.Bitmap:
				return BitmapParser.Parse(ref reader, header, ignoreAlpha);
			default:
				throw new InvalidDataException(FormattableString.Invariant($"Image type {header.Type} not supported: {flag}"));
		}
	}
}
