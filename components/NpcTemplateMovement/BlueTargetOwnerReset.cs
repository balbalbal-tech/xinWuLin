namespace Jianxia2.SourceComponents;

public static class BlueTargetOwnerReset
{
    // Complete 5e2022 normal path on observed owner bytes. No constructor or live binding.
    public static void Run5e2022(Span<byte> owner)
    {
        // NEW managed memory fence, checked before the first original store.
        if (owner.Length < 0xa2) throw new ArgumentException("Observed owner requires bytes through 0xa1.", nameof(owner));
        owner.Slice(0x08, 4).Clear();
        owner.Slice(0x0c, 4).Clear();
        owner[0x10] = 0;
        owner.Slice(0x00, 4).Clear();
        owner.Slice(0x04, 4).Clear();
        owner.Slice(0x78, 12).Clear();
        owner.Slice(0x84, 12).Clear();
        owner.Slice(0x90, 12).Clear();
        owner.Slice(0x9c, 6).Clear();
    }
}
