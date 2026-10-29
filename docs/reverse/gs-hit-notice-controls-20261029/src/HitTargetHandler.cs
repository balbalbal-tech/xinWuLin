namespace GsAiStaticRecovery.HitTarget;

/// <summary>Required reads, writes and calls against one already-admitted native backing.
/// No implementation may synthesize missing pointers, pool entries, UID or frame values.</summary>
public interface IHitTargetNative
{
    ulong ReadPointer(ulong address);
    int ReadInt32(ulong address);
    short ReadInt16(ulong address);
    void WriteInt32(ulong address, int value);
    ulong Lookup4BB42E(ulong pool, int index);
    uint Uid4B9ECA(ulong actor);
    int Index4D48BC(ulong actor);
}

public static class HitTargetHandler
{
    private const ulong GlobalGot = 0x1e8e4c8;

    /// <summary>Original E09C58..E09D90 fixed KActiveAttack2 handler only.
    /// The native strategy receiver is unused in this function. The caller must admit
    /// that exact constructor/vtable domain before selecting this specialization.</summary>
    public static int ApplyE09C58(IHitTargetNative native, ulong source, ulong victim)
    {
        System.ArgumentNullException.ThrowIfNull(native); // NEW managed API guard only.
        if (victim == 0) return 0;
        ulong selected = source;
        int index = WeightedTarget.WeightedTargetSelector.Select5E1F5C(new RecordView(native, victim));
        if (index > 0)
        {
            ulong global = native.ReadPointer(GlobalGot);
            ulong pool = native.ReadPointer(unchecked(global + 0x12a9e8));
            ulong found = native.Lookup4BB42E(pool, index);
            if (found != 0) selected = found; // missing highest winner falls back to source; no runner-up.
        }
        uint previousUid = unchecked((uint)native.ReadInt32(unchecked(victim + 0xefc)));
        if (previousUid != native.Uid4B9ECA(selected))
        {
            ulong global = native.ReadPointer(GlobalGot);
            int frame = native.ReadInt32(unchecked(global + 0x1c));
            native.WriteInt32(unchecked(victim + 0xf60), frame);
        }
        int previousEvent = native.ReadInt32(unchecked(victim + 0xf20));
        int selectionFrame = native.ReadInt32(unchecked(victim + 0xf60));
        if (previousEvent > selectionFrame)
        {
            int count = native.ReadInt32(unchecked(victim + 0xf68));
            native.WriteInt32(unchecked(victim + 0xf68), unchecked(count + 1));
        }
        native.WriteInt32(unchecked(victim + 0xf24), 0);
        uint uid = native.Uid4B9ECA(selected); // original second call, not cached.
        native.WriteInt32(unchecked(victim + 0xefc), unchecked((int)uid));
        int selectedIndex = native.Index4D48BC(selected);
        native.WriteInt32(unchecked(victim + 0xf00), selectedIndex);
        ulong finalGlobal = native.ReadPointer(GlobalGot); // original fresh global/frame read.
        int finalFrame = native.ReadInt32(unchecked(finalGlobal + 0x1c));
        native.WriteInt32(unchecked(victim + 0xf20), finalFrame);
        return 1;
    }

    private sealed class RecordView : WeightedTarget.IWeightedTargetMemory
    {
        private readonly IHitTargetNative native;
        private readonly ulong address;
        public RecordView(IHitTargetNative native, ulong victim)
        { this.native = native; address = unchecked(victim + 0x1240); }
        public int ReadInt32(int offset) => native.ReadInt32(unchecked(address + (ulong)offset));
        public short ReadInt16(int offset) => native.ReadInt16(unchecked(address + (ulong)offset));
    }
}
