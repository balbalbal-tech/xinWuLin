using System.Buffers.Binary;
namespace Jianxia2.Client.UI;
// Source UI JSON currently references PNG files only. Runtime bounds are not
// historical content hashes/length pins; edited valid local PNGs remain usable.
internal static class SourceUiPngInput
{
 internal const int MaximumBytes=16*1024*1024;
 internal const uint MaximumDimension=4096;
 internal static void RequirePath(string path)
 {
  if(!path.StartsWith("res://assets/ui/",StringComparison.Ordinal)||!path.EndsWith(".png",StringComparison.OrdinalIgnoreCase)||
   path[6..].Contains('\\')||path[6..].Contains(':')||path.Any(char.IsControl)||path[6..].Split('/').Any(s=>s is "" or "." or ".."))
   throw new InvalidDataException("source_ui_png_path_or_type");
 }
 internal static (uint Width,uint Height) RequireHeader(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is <33 or >MaximumBytes||!bytes[..8].SequenceEqual(new byte[]{137,80,78,71,13,10,26,10})||
   BinaryPrimitives.ReadUInt32BigEndian(bytes[8..12])!=13||!bytes[12..16].SequenceEqual("IHDR"u8))
   throw new InvalidDataException("source_ui_png_header");
  uint width=BinaryPrimitives.ReadUInt32BigEndian(bytes[16..20]),height=BinaryPrimitives.ReadUInt32BigEndian(bytes[20..24]);
  if(width==0||height==0||width>MaximumDimension||height>MaximumDimension||(ulong)width*height>16UL*1024*1024)
   throw new InvalidDataException("source_ui_png_dimensions");
  return(width,height);
 }
}
