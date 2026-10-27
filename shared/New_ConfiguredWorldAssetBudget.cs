using System.Buffers.Binary;
using System.Security.Cryptography;
namespace Jianxia2.Shared.ConfiguredWorld;

// Opt-in NEW-world input budget. Legacy loaders/profile guards are not changed.
public static class NewConfiguredWorldAssetBudget
{
    public const int MapBytes=64*1024*1024,SidecarBytes=4*1024*1024,TextureBytes=16*1024*1024,DecodedSidecarBytes=64*1024*1024;
    private const string LargeMap="res://assets/maps/10035_tianboyangfu/map.json";
    private const string LargeRendering="res://assets/maps/10035_tianboyangfu/rendering.json.gz";
    private const int LargeRenderingExactBytes=4_732_697;
    private const string LargeRenderingSha="76afa8304962c41b90c9de947d3fe3131b36b20642451d20abae9573e1b45e99";
    public static int MaximumBytes(string resourcePath)
    {
        if(string.IsNullOrEmpty(resourcePath)||!resourcePath.StartsWith("res://assets/maps/",StringComparison.Ordinal)||resourcePath.Length>256||resourcePath[6..].Contains(':')||resourcePath.Contains('\\')||resourcePath.Split('/').Any(x=>x is "." or ".."))throw new InvalidDataException("configured_world_asset_path");
        if(resourcePath==LargeMap)return 80*1024*1024;
        if(resourcePath==LargeRendering)return 8*1024*1024;
        if(resourcePath.StartsWith("res://assets/maps/textures/",StringComparison.Ordinal)&&resourcePath.EndsWith(".png",StringComparison.Ordinal))return TextureBytes;
        if(resourcePath.EndsWith("/map.json",StringComparison.Ordinal))return MapBytes;
        if(resourcePath.EndsWith("/navigation.json.gz",StringComparison.Ordinal)||resourcePath.EndsWith("/ground.json.gz",StringComparison.Ordinal)||resourcePath.EndsWith("/rendering.json.gz",StringComparison.Ordinal))return SidecarBytes;
        throw new InvalidDataException("configured_world_asset_kind");
    }
    public static void Validate(string resourcePath,ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length is <1||bytes.Length>MaximumBytes(resourcePath))throw new InvalidDataException("configured_world_asset_size");
        // Map35 JSON keeps its raw byte budget and downstream JSON/bundle identity checks, not an exact text pin.
        // The binary rendering exception still binds exact identity, even below the ordinary cap.
        if(resourcePath==LargeRendering)
        {
            if(bytes.Length!=LargeRenderingExactBytes||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=LargeRenderingSha)throw new InvalidDataException("configured_world_large_asset_exact_pin");
        }
        if(resourcePath.EndsWith(".png",StringComparison.Ordinal))
        {
            ReadOnlySpan<byte> signature=[137,80,78,71,13,10,26,10];
            if(bytes.Length<33||!bytes[..8].SequenceEqual(signature)||!bytes.Slice(12,4).SequenceEqual("IHDR"u8))throw new InvalidDataException("configured_world_texture_format");
            uint width=BinaryPrimitives.ReadUInt32BigEndian(bytes.Slice(16,4)),height=BinaryPrimitives.ReadUInt32BigEndian(bytes.Slice(20,4));
            if(width is 0 or >8192||height is 0 or >8192||(ulong)width*height>16_777_216)throw new InvalidDataException("configured_world_texture_dimensions");
        }
    }
    public static byte[] Read(string localPath,string resourcePath)
    {
        using var file=new FileStream(localPath,FileMode.Open,FileAccess.Read,FileShare.Read);long length=file.Length;
        if(length is <1||length>MaximumBytes(resourcePath))throw new InvalidDataException("configured_world_asset_size");
        var bytes=new byte[(int)length];file.ReadExactly(bytes);if(file.ReadByte()!=-1)throw new InvalidDataException("configured_world_asset_changed");Validate(resourcePath,bytes);return bytes;
    }
}
