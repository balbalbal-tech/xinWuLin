using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;

/// <summary>e23670/e2d462 body reset on an exclusively owned managed object image.
/// Does not unlink +f8, invoke callbacks, release a pool slot, or destroy an object.</summary>
public static class MissileBodyReset
{
    public const int ImageSize=0x120;
    public static void Apply(Span<byte> ownedImage)
    {
        // NEW safety guard before any write; native code takes an actual object pointer.
        if(ownedImage.Length!=ImageSize)throw new ArgumentException("Exact 0x120 object image required",nameof(ownedImage));
        ownedImage.Slice(8,0xf0).Clear(); //e2d462 -> memset(this+8,0,0xf0)
        BinaryPrimitives.WriteInt32LittleEndian(ownedImage.Slice(0x2c,4),-1);
        BinaryPrimitives.WriteInt32LittleEndian(ownedImage.Slice(0x90,4),-1);
        BinaryPrimitives.WriteInt32LittleEndian(ownedImage.Slice(0x5c,4),-1);
    }
}
