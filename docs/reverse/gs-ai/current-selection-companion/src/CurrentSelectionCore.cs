namespace GsAiStaticRecovery.CurrentSelection;

public static class CurrentSelectionCore
{
    // 5C115E..5C11F1 (147B). Selection1390/1392, NOT actual skill1388/138A.
    public static int TrySetCurrent5C115E(ISelectionActor actor, int id, int level,
        ISelectionNative native)
    {
        ISelectionContainer firstContainer = actor.SkillsAddressAt(0x14d8);
        if (OwnedSkill56D5EE(firstContainer, id, native) == 0) return 0;
        if (level <= 0) return 0; // ownership lookup is before this guard
        ISelectionContainer secondContainer = actor.SkillsAddressAt(0x14d8);
        if (OwnedSkillValue4F24E6(secondContainer, id, 1, native) < level) return 0;
        actor.WriteU16(0x1390, unchecked((ushort)id)); // 5C11CD, before BYTE write
        actor.WriteU8(0x1392, unchecked((byte)level)); // 5C11DD
        return 1;
    }

    // 56D5EE..56D63B (77B). ID domain differs from OwnedSkillValue below.
    public static int OwnedSkill56D5EE(ISelectionContainer container, int id,
        ISelectionNative native)
    {
        if (id <= 0 || id > 65535) return 0;
        ISelectionMap map = container.MapAddressAt(0x248);
        ISelectionInt32Cell? cell = native.Lookup4F3770(map, ref id);
        return cell!.ReadI32() > 0 ? 1 : 0; // no null guard on returned pointer
    }

    // 4F24E6..4F256A (132B). Only id==0 rejected; selector low BYTE is captured.
    public static int OwnedSkillValue4F24E6(ISelectionContainer container, int id,
        int selector, ISelectionNative native)
    {
        byte lowSelector = unchecked((byte)selector);
        if (id == 0) return 0;
        ISelectionMap map = container.MapAddressAt(0x248);
        ISelectionInt32Cell? cell = native.Lookup4F3770(map, ref id);
        int index = cell!.ReadI32(); // directly dereference; signed index captured
        if (index <= 0) return 0;
        long offset = ((long)index + 6) * 8 + (lowSelector != 0 ? 9 : 8);
        return container.ReadU8(offset); // MOVZX byte, result0..255
    }
}
