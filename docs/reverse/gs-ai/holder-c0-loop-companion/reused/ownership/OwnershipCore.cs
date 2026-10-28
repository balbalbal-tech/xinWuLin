namespace GsAiStaticRecovery.Ownership;

// Full four-FDE static control projection. Void methods deliberately expose no
// native success/acceptance bit; an original C++ declaration is not recovered.
public static class OwnershipCore
{
    // 58B1BC..58B22A: callback before writes; no old==new or new-null guard.
    public static void SetCurrent58B1BC(IOwnershipHolder holder,
        IOwnershipStrategy? replacement, int setBaseline)
    {
        if (holder.ReadCurrentA8() != null) // 58B1D3: first current observation
        {
            IOwnershipStrategy tableOwner = holder.ReadCurrentA8()!; // 58B1E3
            IOwnershipVTable? table = tableOwner.ReadVtable00(); // 58B1EA
            IOwnershipCallback? callback = table!.ReadSlot30(); // 58B1F1
            IOwnershipStrategy? receiver = holder.ReadCurrentA8(); // 58B1F8
            callback!.Invoke(receiver); // 58B202: still no write to A8/B0
        }
        holder.WriteCurrentA8(replacement); // 58B20C
        if (setBaseline != 0)
            holder.WriteBaselineB0(replacement); // 58B221; negative flags count
    }

    // 58B248..58B2A4: this caller bounds the index; getter itself does not.
    public static void SwitchCurrent58B248(IOwnershipHolder holder, int index,
        IOwnershipRoots roots)
    {
        if (index < 0 || index > 23) return;
        if (holder.ReadCurrentA8() == null) return;
        IOwnershipGlobalAddress global = roots.ReadGlobal58B278();
        IOwnershipRegistry? registry = global.RegistryAddressAt(0x1308e8);
        IOwnershipStrategy? replacement = RegistryGet4F2EEE(registry, index);
        SetCurrent58B1BC(holder, replacement, 0); // fresh current reads inside
    }

    // 58B2A4..58B2D1: baseline is captured ONCE before SetCurrent observes current.
    public static void RestoreBaseline58B2A4(IOwnershipHolder holder)
    {
        IOwnershipStrategy? captured = holder.ReadBaselineB0();
        SetCurrent58B1BC(holder, captured, 0);
    }

    // 4F2EEE..4F2F19: only table-null is guarded. No index restriction here.
    public static IOwnershipStrategy? RegistryGet4F2EEE(
        IOwnershipRegistry? registry, int index)
    {
        if (registry == null) return null;
        return registry.ReadStrategyAtByteOffset((long)index * 8);
    }
}
