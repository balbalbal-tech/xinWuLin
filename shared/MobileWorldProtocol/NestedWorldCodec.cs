// Explicit sequential readers/writers generated from the accepted pinned-source contract.
namespace Jianxia2.MobileWorldProtocol;

public static partial class MobileWorldCodec
{
    private static LocatableTail ReadLocatableTail(PacketReader r)
    {
        var v = new LocatableTail();
        v.InstanceGuidConsumedDiscarded = r.Instance();
        v.Position = r.Vec3();
        v.Direction = r.Vec3();
        v.ModelId = r.U32();
        v.SpawnElapsedMilliseconds = r.U32();
        v.LifeTimeMilliseconds = r.I32();
        v.MasterGuid = r.Guid();
        if (v.MasterGuid.Raw != 0)
        {
            v.MasterName = r.String16();
        }
        v.AttachGuid = r.Guid();
        if (v.AttachGuid.Raw != 0)
        {
            v.AttachNode = r.String16();
        }
        return v;
    }

    private static void WriteLocatableTail(PacketWriter w, LocatableTail v)
    {
        if (v is null) throw new ProtocolException("Missing LocatableTail.");
        w.Instance(v.InstanceGuidConsumedDiscarded);
        w.Vec3(v.Position);
        w.Vec3(v.Direction);
        w.U32(v.ModelId);
        w.U32(v.SpawnElapsedMilliseconds);
        w.I32(v.LifeTimeMilliseconds);
        w.Guid(v.MasterGuid);
        if (v.MasterGuid.Raw != 0)
        {
            w.String16(v.MasterName);
        }
        w.Guid(v.AttachGuid);
        if (v.AttachGuid.Raw != 0)
        {
            w.String16(v.AttachNode);
        }
    }

    private static UnitMove ReadUnitMove(PacketReader r)
    {
        var v = new UnitMove();
        v.IsMoving = r.Bool();
        if (v.IsMoving)
        {
            v.FacePosition = r.Vec3();
        }
        if (v.IsMoving)
        {
            v.TargetPosition = r.Vec3();
        }
        if (v.IsMoving)
        {
            v.KeepDistance = r.F32();
        }
        if (v.IsMoving)
        {
            v.MovePathIndex = r.U32();
        }
        if (v.IsMoving)
        {
            int count1 = r.Count(r.U32(), 12);
            v.Points = new List<Vector3f>(count1);
            for (int i = 0; i < count1; i++) v.Points.Add(r.Vec3());
        }
        v.IsTurning = r.Bool();
        if (v.IsTurning)
        {
            v.TargetDirection = r.Vec3();
        }
        return v;
    }

    private static void WriteUnitMove(PacketWriter w, UnitMove v)
    {
        if (v is null) throw new ProtocolException("Missing UnitMove.");
        w.Bool(v.IsMoving);
        if (v.IsMoving)
        {
            w.Vec3(v.FacePosition);
        }
        if (v.IsMoving)
        {
            w.Vec3(v.TargetPosition);
        }
        if (v.IsMoving)
        {
            w.F32(v.KeepDistance);
        }
        if (v.IsMoving)
        {
            w.U32(v.MovePathIndex);
        }
        if (v.IsMoving)
        {
            if (v.Points is null) throw new ProtocolException("Missing UnitMove.Points.");
            w.CheckCount(v.Points.Count, 4294967295u);
            w.U32((uint)v.Points.Count);
            foreach (var item in v.Points) w.Vec3(item);
        }
        w.Bool(v.IsTurning);
        if (v.IsTurning)
        {
            w.Vec3(v.TargetDirection);
        }
    }

    private static PlayerPath ReadPlayerPath(PacketReader r)
    {
        var v = new PlayerPath();
        v.TargetPosition = r.Vec3();
        v.KeepDistance = r.F32();
        v.MovePathIndex = r.U32();
        int count1 = r.Count(r.U32(), 12);
        v.Points = new List<Vector3f>(count1);
        for (int i = 0; i < count1; i++) v.Points.Add(r.Vec3());
        return v;
    }

    private static void WritePlayerPath(PacketWriter w, PlayerPath v)
    {
        if (v is null) throw new ProtocolException("Missing PlayerPath.");
        w.Vec3(v.TargetPosition);
        w.F32(v.KeepDistance);
        w.U32(v.MovePathIndex);
        if (v.Points is null) throw new ProtocolException("Missing PlayerPath.Points.");
        w.CheckCount(v.Points.Count, 4294967295u);
        w.U32((uint)v.Points.Count);
        foreach (var item in v.Points) w.Vec3(item);
    }

    private static Buff ReadBuff(PacketReader r)
    {
        var v = new Buff();
        v.BuffKey = r.U32();
        v.CasterGuid = r.Guid();
        v.SpellInstanceGuid = r.U64();
        v.SpellId = r.U32();
        v.SpellLevel = r.U32();
        v.EffectIndex = r.U32();
        v.IsInAura = r.Bool();
        v.Duration = r.U64();
        v.SurplusTime = r.U64();
        v.ExtraArgs = r.String16();
        return v;
    }

    private static void WriteBuff(PacketWriter w, Buff v)
    {
        if (v is null) throw new ProtocolException("Missing Buff.");
        w.U32(v.BuffKey);
        w.Guid(v.CasterGuid);
        w.U64(v.SpellInstanceGuid);
        w.U32(v.SpellId);
        w.U32(v.SpellLevel);
        w.U32(v.EffectIndex);
        w.Bool(v.IsInAura);
        w.U64(v.Duration);
        w.U64(v.SurplusTime);
        w.String16(v.ExtraArgs);
    }

    private static Cooldown ReadCooldown(PacketReader r)
    {
        var v = new Cooldown();
        v.CooldownKey = r.U32();
        v.RecoveryTime = r.U64();
        v.StorageMax = r.U32();
        v.ElapsedStartTime = r.I64();
        v.MoreCount = r.F32();
        v.CdTime = r.I32();
        v.CdPctTime = r.I32();
        v.ExtraMax = r.F32();
        v.ExtraRecover = r.F32();
        return v;
    }

    private static void WriteCooldown(PacketWriter w, Cooldown v)
    {
        if (v is null) throw new ProtocolException("Missing Cooldown.");
        w.U32(v.CooldownKey);
        w.U64(v.RecoveryTime);
        w.U32(v.StorageMax);
        w.I64(v.ElapsedStartTime);
        w.F32(v.MoreCount);
        w.I32(v.CdTime);
        w.I32(v.CdPctTime);
        w.F32(v.ExtraMax);
        w.F32(v.ExtraRecover);
    }

    private static CooldownGroups ReadCooldownGroups(PacketReader r)
    {
        var v = new CooldownGroups();
        for (int i = 0; i < 3; i++) v.Groups[i] = ReadCooldownGroup(r);
        return v;
    }

    private static void WriteCooldownGroups(PacketWriter w, CooldownGroups v)
    {
        if (v is null) throw new ProtocolException("Missing CooldownGroups.");
        if (v.Groups is null) throw new ProtocolException("Missing CooldownGroups.Groups.");
        if (v.Groups.Length != 3) throw new ProtocolException("CooldownGroups.Groups must contain 3 elements.");
        foreach (var item in v.Groups) WriteCooldownGroup(w, item);
    }

    private static CooldownGroup ReadCooldownGroup(PacketReader r)
    {
        var v = new CooldownGroup();
        int count1 = r.Count(r.U16(), 44);
        v.Cooldowns = new List<Cooldown>(count1);
        for (int i = 0; i < count1; i++) v.Cooldowns.Add(ReadCooldown(r));
        return v;
    }

    private static void WriteCooldownGroup(PacketWriter w, CooldownGroup v)
    {
        if (v is null) throw new ProtocolException("Missing CooldownGroup.");
        if (v.Cooldowns is null) throw new ProtocolException("Missing CooldownGroup.Cooldowns.");
        w.CheckCount(v.Cooldowns.Count, 65535u);
        w.U16((ushort)v.Cooldowns.Count);
        foreach (var item in v.Cooldowns) WriteCooldown(w, item);
    }

    private static UnitTail ReadUnitTail(PacketReader r)
    {
        var v = new UnitTail();
        v.CharPrototypeId = r.U32();
        v.IsDead = r.Bool();
        v.IsInCombat = r.Bool();
        v.Move = ReadUnitMove(r);
        int count1 = r.Count(r.U16(), 51);
        v.Buffs = new List<Buff>(count1);
        for (int i = 0; i < count1; i++) v.Buffs.Add(ReadBuff(r));
        v.CooldownGroups = ReadCooldownGroups(r);
        return v;
    }

    private static void WriteUnitTail(PacketWriter w, UnitTail v)
    {
        if (v is null) throw new ProtocolException("Missing UnitTail.");
        w.U32(v.CharPrototypeId);
        w.Bool(v.IsDead);
        w.Bool(v.IsInCombat);
        WriteUnitMove(w, v.Move);
        if (v.Buffs is null) throw new ProtocolException("Missing UnitTail.Buffs.");
        w.CheckCount(v.Buffs.Count, 65535u);
        w.U16((ushort)v.Buffs.Count);
        foreach (var item in v.Buffs) WriteBuff(w, item);
        WriteCooldownGroups(w, v.CooldownGroups);
    }

    private static CreatureTail ReadCreatureTail(PacketReader r)
    {
        var v = new CreatureTail();
        v.SpawnId = r.U32();
        v.NameOverride = r.String16();
        return v;
    }

    private static void WriteCreatureTail(PacketWriter w, CreatureTail v)
    {
        if (v is null) throw new ProtocolException("Missing CreatureTail.");
        w.U32(v.SpawnId);
        w.String16(v.NameOverride);
    }

    private static ItemInSlot ReadItemInSlot(PacketReader r)
    {
        var v = new ItemInSlot();
        v.Slot = r.U32();
        v.Item = ReadItemProp(r);
        return v;
    }

    private static void WriteItemInSlot(PacketWriter w, ItemInSlot v)
    {
        if (v is null) throw new ProtocolException("Missing ItemInSlot.");
        w.U32(v.Slot);
        WriteItemProp(w, v.Item);
    }

    private static Interactive ReadInteractive(PacketReader r)
    {
        var v = new Interactive();
        v.IsInteracting = r.Bool();
        v.LastInteractingTime = r.U64();
        if (v.IsInteracting)
        {
            v.ActionId = r.U32();
        }
        if (v.IsInteracting)
        {
            v.IsFollower = r.Bool();
        }
        if (v.IsInteracting)
        {
            v.OtherGuid = r.Guid();
        }
        if (v.IsInteracting)
        {
            v.TextAppearance = r.String16();
        }
        return v;
    }

    private static void WriteInteractive(PacketWriter w, Interactive v)
    {
        if (v is null) throw new ProtocolException("Missing Interactive.");
        w.Bool(v.IsInteracting);
        w.U64(v.LastInteractingTime);
        if (v.IsInteracting)
        {
            w.U32(v.ActionId);
        }
        if (v.IsInteracting)
        {
            w.Bool(v.IsFollower);
        }
        if (v.IsInteracting)
        {
            w.Guid(v.OtherGuid);
        }
        if (v.IsInteracting)
        {
            w.String16(v.TextAppearance);
        }
    }

    private static PlayerTail ReadPlayerTail(PacketReader r)
    {
        var v = new PlayerTail();
        v.Slogan = r.String16();
        v.Name = r.String16();
        v.CreateConfigId = r.U32();
        v.GuildId = r.U32();
        v.GuildName = r.String16();
        v.GuildTitle = r.I8();
        v.GuildNickname = r.String16();
        v.HasPlayerNavPath = r.Bool();
        if (v.HasPlayerNavPath)
        {
            v.PlayerNavPath = ReadPlayerPath(r);
        }
        int count1 = r.Count(r.U16(), 32);
        v.VisibleEquipment = new List<ItemInSlot>(count1);
        for (int i = 0; i < count1; i++) v.VisibleEquipment.Add(ReadItemInSlot(r));
        v.Interactive = ReadInteractive(r);
        v.EquippedTitleId = r.U32();
        v.TitleUsesNickname = r.Bool();
        if (v.TitleUsesNickname)
        {
            v.TitleNickname = r.String16();
        }
        return v;
    }

    private static void WritePlayerTail(PacketWriter w, PlayerTail v)
    {
        if (v is null) throw new ProtocolException("Missing PlayerTail.");
        w.String16(v.Slogan);
        w.String16(v.Name);
        w.U32(v.CreateConfigId);
        w.U32(v.GuildId);
        w.String16(v.GuildName);
        w.I8(v.GuildTitle);
        w.String16(v.GuildNickname);
        w.Bool(v.HasPlayerNavPath);
        if (v.HasPlayerNavPath)
        {
            WritePlayerPath(w, v.PlayerNavPath);
        }
        if (v.VisibleEquipment is null) throw new ProtocolException("Missing PlayerTail.VisibleEquipment.");
        w.CheckCount(v.VisibleEquipment.Count, 65535u);
        w.U16((ushort)v.VisibleEquipment.Count);
        foreach (var item in v.VisibleEquipment) WriteItemInSlot(w, item);
        WriteInteractive(w, v.Interactive);
        w.U32(v.EquippedTitleId);
        w.Bool(v.TitleUsesNickname);
        if (v.TitleUsesNickname)
        {
            w.String16(v.TitleNickname);
        }
    }

    private static Inventory ReadInventory(PacketReader r)
    {
        var v = new Inventory();
        v.BagCapacity = r.U32();
        v.BankCapacity = r.U32();
        v.LifeBagCapacity = r.U32();
        v.SeaPearlBagCapacity = r.U32();
        v.ElementSealBagCapacity = r.U32();
        int count1 = r.Count(r.U16(), 32);
        v.Equipment = new List<ItemInSlot>(count1);
        for (int i = 0; i < count1; i++) v.Equipment.Add(ReadItemInSlot(r));
        int count2 = r.Count(r.U16(), 32);
        v.Bag = new List<ItemInSlot>(count2);
        for (int i = 0; i < count2; i++) v.Bag.Add(ReadItemInSlot(r));
        int count3 = r.Count(r.U16(), 32);
        v.Bank = new List<ItemInSlot>(count3);
        for (int i = 0; i < count3; i++) v.Bank.Add(ReadItemInSlot(r));
        int count4 = r.Count(r.U16(), 32);
        v.LifeBag = new List<ItemInSlot>(count4);
        for (int i = 0; i < count4; i++) v.LifeBag.Add(ReadItemInSlot(r));
        int count5 = r.Count(r.U16(), 32);
        v.SeaPearlBag = new List<ItemInSlot>(count5);
        for (int i = 0; i < count5; i++) v.SeaPearlBag.Add(ReadItemInSlot(r));
        int count6 = r.Count(r.U16(), 32);
        v.ElementSealBag = new List<ItemInSlot>(count6);
        for (int i = 0; i < count6; i++) v.ElementSealBag.Add(ReadItemInSlot(r));
        int count7 = r.Count(r.U16(), 32);
        v.WardrobeBag = new List<ItemInSlot>(count7);
        for (int i = 0; i < count7; i++) v.WardrobeBag.Add(ReadItemInSlot(r));
        return v;
    }

    private static void WriteInventory(PacketWriter w, Inventory v)
    {
        if (v is null) throw new ProtocolException("Missing Inventory.");
        w.U32(v.BagCapacity);
        w.U32(v.BankCapacity);
        w.U32(v.LifeBagCapacity);
        w.U32(v.SeaPearlBagCapacity);
        w.U32(v.ElementSealBagCapacity);
        if (v.Equipment is null) throw new ProtocolException("Missing Inventory.Equipment.");
        w.CheckCount(v.Equipment.Count, 65535u);
        w.U16((ushort)v.Equipment.Count);
        foreach (var item in v.Equipment) WriteItemInSlot(w, item);
        if (v.Bag is null) throw new ProtocolException("Missing Inventory.Bag.");
        w.CheckCount(v.Bag.Count, 65535u);
        w.U16((ushort)v.Bag.Count);
        foreach (var item in v.Bag) WriteItemInSlot(w, item);
        if (v.Bank is null) throw new ProtocolException("Missing Inventory.Bank.");
        w.CheckCount(v.Bank.Count, 65535u);
        w.U16((ushort)v.Bank.Count);
        foreach (var item in v.Bank) WriteItemInSlot(w, item);
        if (v.LifeBag is null) throw new ProtocolException("Missing Inventory.LifeBag.");
        w.CheckCount(v.LifeBag.Count, 65535u);
        w.U16((ushort)v.LifeBag.Count);
        foreach (var item in v.LifeBag) WriteItemInSlot(w, item);
        if (v.SeaPearlBag is null) throw new ProtocolException("Missing Inventory.SeaPearlBag.");
        w.CheckCount(v.SeaPearlBag.Count, 65535u);
        w.U16((ushort)v.SeaPearlBag.Count);
        foreach (var item in v.SeaPearlBag) WriteItemInSlot(w, item);
        if (v.ElementSealBag is null) throw new ProtocolException("Missing Inventory.ElementSealBag.");
        w.CheckCount(v.ElementSealBag.Count, 65535u);
        w.U16((ushort)v.ElementSealBag.Count);
        foreach (var item in v.ElementSealBag) WriteItemInSlot(w, item);
        if (v.WardrobeBag is null) throw new ProtocolException("Missing Inventory.WardrobeBag.");
        w.CheckCount(v.WardrobeBag.Count, 65535u);
        w.U16((ushort)v.WardrobeBag.Count);
        foreach (var item in v.WardrobeBag) WriteItemInSlot(w, item);
    }

    private static Modifier ReadModifier(PacketReader r)
    {
        var v = new Modifier();
        v.SpellId = r.U32();
        v.CastCostHP = r.I64();
        v.CastCostHPPct = r.F32();
        v.CastCostMP = r.I64();
        v.CastCostMPPct = r.F32();
        v.CastDist = r.F32();
        v.CastDistPct = r.F32();
        v.MissileSpeed = r.F32();
        v.CastSpeed = r.F32();
        v.EffectRange0 = r.F32();
        v.EffectRange1 = r.F32();
        v.EffectLevel = r.I32();
        return v;
    }

    private static void WriteModifier(PacketWriter w, Modifier v)
    {
        if (v is null) throw new ProtocolException("Missing Modifier.");
        w.U32(v.SpellId);
        w.I64(v.CastCostHP);
        w.F32(v.CastCostHPPct);
        w.I64(v.CastCostMP);
        w.F32(v.CastCostMPPct);
        w.F32(v.CastDist);
        w.F32(v.CastDistPct);
        w.F32(v.MissileSpeed);
        w.F32(v.CastSpeed);
        w.F32(v.EffectRange0);
        w.F32(v.EffectRange1);
        w.I32(v.EffectLevel);
    }

    private static Replacement ReadReplacement(PacketReader r)
    {
        var v = new Replacement();
        v.Discarded0 = r.U32();
        v.Discarded1 = r.U32();
        v.Discarded2 = r.U32();
        return v;
    }

    private static void WriteReplacement(PacketWriter w, Replacement v)
    {
        if (v is null) throw new ProtocolException("Missing Replacement.");
        w.U32(v.Discarded0);
        w.U32(v.Discarded1);
        w.U32(v.Discarded2);
    }

    private static HeroTail ReadHeroTail(PacketReader r)
    {
        var v = new HeroTail();
        v.Inventory = ReadInventory(r);
        v.Quests = ReadQuestStorage(r);
        int count1 = r.Count(r.U16(), 4);
        v.UnlockedFunctions = new List<uint>(count1);
        for (int i = 0; i < count1; i++) v.UnlockedFunctions.Add(r.U32());
        int count2 = r.Count(r.U16(), 51);
        v.HeroBuffs = new List<Buff>(count2);
        for (int i = 0; i < count2; i++) v.HeroBuffs.Add(ReadBuff(r));
        v.HeroCooldownGroups = ReadCooldownGroups(r);
        int count3 = r.Count(r.U16(), 56);
        v.Modifiers = new List<Modifier>(count3);
        for (int i = 0; i < count3; i++) v.Modifiers.Add(ReadModifier(r));
        int count4 = r.Count(r.U16(), 12);
        v.Replacements = new List<Replacement>(count4);
        for (int i = 0; i < count4; i++) v.Replacements.Add(ReadReplacement(r));
        v.IsStealthLogin = r.Bool();
        return v;
    }

    private static void WriteHeroTail(PacketWriter w, HeroTail v)
    {
        if (v is null) throw new ProtocolException("Missing HeroTail.");
        WriteInventory(w, v.Inventory);
        WriteQuestStorage(w, v.Quests);
        if (v.UnlockedFunctions is null) throw new ProtocolException("Missing HeroTail.UnlockedFunctions.");
        w.CheckCount(v.UnlockedFunctions.Count, 65535u);
        w.U16((ushort)v.UnlockedFunctions.Count);
        foreach (var item in v.UnlockedFunctions) w.U32(item);
        if (v.HeroBuffs is null) throw new ProtocolException("Missing HeroTail.HeroBuffs.");
        w.CheckCount(v.HeroBuffs.Count, 65535u);
        w.U16((ushort)v.HeroBuffs.Count);
        foreach (var item in v.HeroBuffs) WriteBuff(w, item);
        WriteCooldownGroups(w, v.HeroCooldownGroups);
        if (v.Modifiers is null) throw new ProtocolException("Missing HeroTail.Modifiers.");
        w.CheckCount(v.Modifiers.Count, 65535u);
        w.U16((ushort)v.Modifiers.Count);
        foreach (var item in v.Modifiers) WriteModifier(w, item);
        if (v.Replacements is null) throw new ProtocolException("Missing HeroTail.Replacements.");
        w.CheckCount(v.Replacements.Count, 65535u);
        w.U16((ushort)v.Replacements.Count);
        foreach (var item in v.Replacements) WriteReplacement(w, item);
        w.Bool(v.IsStealthLogin);
    }

    private static KeyDouble ReadKeyDouble(PacketReader r)
    {
        var v = new KeyDouble();
        v.Key = r.U32();
        v.Value = r.F64();
        return v;
    }

    private static void WriteKeyDouble(PacketWriter w, KeyDouble v)
    {
        if (v is null) throw new ProtocolException("Missing KeyDouble.");
        w.U32(v.Key);
        w.F64(v.Value);
    }

    private static ByteU32 ReadByteU32(PacketReader r)
    {
        var v = new ByteU32();
        v.Key = r.U8();
        v.Value = r.U32();
        return v;
    }

    private static void WriteByteU32(PacketWriter w, ByteU32 v)
    {
        if (v is null) throw new ProtocolException("Missing ByteU32.");
        w.U8(v.Key);
        w.U32(v.Value);
    }

    private static U32Pair ReadU32Pair(PacketReader r)
    {
        var v = new U32Pair();
        v.First = r.U32();
        v.Second = r.U32();
        return v;
    }

    private static void WriteU32Pair(PacketWriter w, U32Pair v)
    {
        if (v is null) throw new ProtocolException("Missing U32Pair.");
        w.U32(v.First);
        w.U32(v.Second);
    }

    private static StringPair ReadStringPair(PacketReader r)
    {
        var v = new StringPair();
        v.Key = r.String16();
        v.Value = r.String16();
        return v;
    }

    private static void WriteStringPair(PacketWriter w, StringPair v)
    {
        if (v is null) throw new ProtocolException("Missing StringPair.");
        w.String16(v.Key);
        w.String16(v.Value);
    }

    private static U16Byte ReadU16Byte(PacketReader r)
    {
        var v = new U16Byte();
        v.Key = r.U16();
        v.Value = r.U8();
        return v;
    }

    private static void WriteU16Byte(PacketWriter w, U16Byte v)
    {
        if (v is null) throw new ProtocolException("Missing U16Byte.");
        w.U16(v.Key);
        w.U8(v.Value);
    }

    private static MountEquipAttribute ReadMountEquipAttribute(PacketReader r)
    {
        var v = new MountEquipAttribute();
        v.First = r.U32();
        v.Second = r.U32();
        v.Third = r.U8();
        return v;
    }

    private static void WriteMountEquipAttribute(PacketWriter w, MountEquipAttribute v)
    {
        if (v is null) throw new ProtocolException("Missing MountEquipAttribute.");
        w.U32(v.First);
        w.U32(v.Second);
        w.U8(v.Third);
    }

    private static LingShi ReadLingShi(PacketReader r)
    {
        var v = new LingShi();
        v.Id = r.U32();
        v.LingQi = r.U32();
        v.PropertyText = r.String16();
        v.Level = r.U32();
        int count1 = r.Count(r.U8(), 8);
        v.Attributes = new List<double>(count1);
        for (int i = 0; i < count1; i++) v.Attributes.Add(r.F64());
        return v;
    }

    private static void WriteLingShi(PacketWriter w, LingShi v)
    {
        if (v is null) throw new ProtocolException("Missing LingShi.");
        w.U32(v.Id);
        w.U32(v.LingQi);
        w.String16(v.PropertyText);
        w.U32(v.Level);
        if (v.Attributes is null) throw new ProtocolException("Missing LingShi.Attributes.");
        w.CheckCount(v.Attributes.Count, 255u);
        w.U8((byte)v.Attributes.Count);
        foreach (var item in v.Attributes) w.F64(item);
    }

    private static ItemProp ReadItemProp(PacketReader r)
    {
        var v = new ItemProp();
        v.SerialNumber = r.U32();
        v.Guid = r.U32();
        v.TypeId = r.U32();
        v.Count = r.U32();
        v.Owner = r.U32();
        v.Creator = r.U32();
        v.Status = r.U32();
        if ((v.Status & (1u << 0)) != 0)
        {
            v.ExpireTime = r.I64();
        }
        if ((v.Status & (1u << 1)) != 0)
        {
            v.ConsumableUseCount = r.U32();
        }
        if ((v.Status & (1u << 2)) != 0)
        {
            v.TransactionCount = r.U32();
        }
        if ((v.Status & (1u << 3)) != 0)
        {
            int count1 = r.Count(r.U8(), 4);
            v.StringArgs = new List<StringPair>(count1);
            for (int i = 0; i < count1; i++) v.StringArgs.Add(ReadStringPair(r));
        }
        if ((v.Status & (1u << 4)) != 0)
        {
            v.ForgeLevel = r.U32();
            v.ForgePoint = r.U32();
            v.Durability = r.U32();
            v.DurabilityMax = r.U32();
            int count2 = r.Count(r.U8(), 2);
            v.DurableStatus = new List<ushort>(count2);
            for (int i = 0; i < count2; i++) v.DurableStatus.Add(r.U16());
            int count3 = r.Count(r.U8(), 12);
            v.Attributes = new List<KeyDouble>(count3);
            for (int i = 0; i < count3; i++) v.Attributes.Add(ReadKeyDouble(r));
            int count4 = r.Count(r.U8(), 12);
            v.RandomAttributes = new List<KeyDouble>(count4);
            for (int i = 0; i < count4; i++) v.RandomAttributes.Add(ReadKeyDouble(r));
            v.UnlockHole = r.Bool();
            int count5 = r.Count(r.U8(), 5);
            v.StarGems = new List<ByteU32>(count5);
            for (int i = 0; i < count5; i++) v.StarGems.Add(ReadByteU32(r));
        }
        if ((v.Status & (1u << 8)) != 0)
        {
            v.RareBookLevel = r.U32();
            v.RareBookExp = r.U64();
            int count6 = r.Count(r.U8(), 8);
            v.RareBookAddition = new List<U32Pair>(count6);
            for (int i = 0; i < count6; i++) v.RareBookAddition.Add(ReadU32Pair(r));
            int count7 = r.Count(r.U8(), 8);
            v.RareBookQuality = new List<U32Pair>(count7);
            for (int i = 0; i < count7; i++) v.RareBookQuality.Add(ReadU32Pair(r));
            int count8 = r.Count(r.U8(), 4);
            v.RareBookEssentials = new List<uint>(count8);
            for (int i = 0; i < count8; i++) v.RareBookEssentials.Add(r.U32());
        }
        if ((v.Status & (1u << 10)) != 0)
        {
            int count9 = r.Count(r.U8(), 4);
            v.ZhengWuAttribute = new List<uint>(count9);
            for (int i = 0; i < count9; i++) v.ZhengWuAttribute.Add(r.U32());
            int count10 = r.Count(r.U8(), 1);
            v.ZhengWuCount = new List<byte>(count10);
            for (int i = 0; i < count10; i++) v.ZhengWuCount.Add(r.U8());
            int count11 = r.Count(r.U8(), 4);
            v.ZhengWuExp = new List<uint>(count11);
            for (int i = 0; i < count11; i++) v.ZhengWuExp.Add(r.U32());
        }
        if ((v.Status & (1u << 11)) != 0)
        {
            v.DurabilityAgain11 = r.U32();
            v.DurabilityMaxAgain11 = r.U32();
        }
        if ((v.Status & (1u << 13)) != 0)
        {
            v.DurabilityAgain13 = r.U32();
            v.DurabilityMaxAgain13 = r.U32();
            v.GuMuHunger = r.U32();
            int count12 = r.Count(r.U8(), 4);
            v.GuMuAbility = new List<uint>(count12);
            for (int i = 0; i < count12; i++) v.GuMuAbility.Add(r.U32());
            int count13 = r.Count(r.U8(), 4);
            v.GuMuRate = new List<uint>(count13);
            for (int i = 0; i < count13; i++) v.GuMuRate.Add(r.U32());
        }
        if ((v.Status & (1u << 14)) != 0)
        {
            v.TianYiLevel = r.U32();
            v.TianYiFailCount = r.U32();
            int count14 = r.Count(r.U8(), 3);
            v.TianYiAttrs = new List<U16Byte>(count14);
            for (int i = 0; i < count14; i++) v.TianYiAttrs.Add(ReadU16Byte(r));
        }
        if ((v.Status & (1u << 15)) != 0)
        {
            v.SwordLevel = r.U32();
        }
        if ((v.Status & (1u << 17)) != 0)
        {
            v.MartenLevel = r.U32();
            v.MartenSpirituality = r.U32();
            v.MartenTrainingDegree = r.U32();
            v.MartenQuality = r.U32();
            v.MartenHunger = r.U32();
            v.MartenHungerTime = r.U32();
            v.MartenHungerTipsTime = r.U32();
            v.MartenSpellId = r.U32();
        }
        if ((v.Status & (1u << 16)) != 0)
        {
            v.GlyphsLevel = r.U32();
            v.GlyphsQuality = r.U32();
            int count15 = r.Count(r.U8(), 4);
            v.GlyphsAttrIds = new List<uint>(count15);
            for (int i = 0; i < count15; i++) v.GlyphsAttrIds.Add(r.U32());
        }
        if ((v.Status & (1u << 20)) != 0)
        {
            int count16 = r.Count(r.U8(), 9);
            v.MountEquipAttrs = new List<MountEquipAttribute>(count16);
            for (int i = 0; i < count16; i++) v.MountEquipAttrs.Add(ReadMountEquipAttribute(r));
        }
        if ((v.Status & (1u << 21)) != 0)
        {
            v.FengShiFuId = r.U32();
        }
        if ((v.Status & (1u << 18)) != 0)
        {
            int count17 = r.Count(r.U8(), 15);
            v.LingShi = new List<LingShi>(count17);
            for (int i = 0; i < count17; i++) v.LingShi.Add(ReadLingShi(r));
        }
        if ((v.Status & (1u << 19)) != 0)
        {
            v.LingQi = r.U32();
            v.LingShiAttrType = r.U32();
            v.LingLv = r.U32();
            int count18 = r.Count(r.U8(), 8);
            v.LingShiRatios = new List<double>(count18);
            for (int i = 0; i < count18; i++) v.LingShiRatios.Add(r.F64());
        }
        if ((v.Status & (1u << 22)) != 0)
        {
            v.ElementSealLevel = r.U32();
            v.ElementSealRefineLevel = r.U32();
            v.ElementSealRefineRate = r.U32();
            int count19 = r.Count(r.U8(), 4);
            v.ElementZAttrIds = new List<uint>(count19);
            for (int i = 0; i < count19; i++) v.ElementZAttrIds.Add(r.U32());
            int count20 = r.Count(r.U8(), 8);
            v.ElementFAttrIdAndLevels = new List<U32Pair>(count20);
            for (int i = 0; i < count20; i++) v.ElementFAttrIdAndLevels.Add(ReadU32Pair(r));
        }
        if ((v.Status & (1u << 23)) != 0)
        {
            v.SeaPearlRefineTime = r.U32();
            int count21 = r.Count(r.U8(), 4);
            v.SeaPearlIds = new List<uint>(count21);
            for (int i = 0; i < count21; i++) v.SeaPearlIds.Add(r.U32());
            int count22 = r.Count(r.U8(), 8);
            v.SeaPearlIdAndLevels = new List<U32Pair>(count22);
            for (int i = 0; i < count22; i++) v.SeaPearlIdAndLevels.Add(ReadU32Pair(r));
        }
        return v;
    }

    private static void WriteItemProp(PacketWriter w, ItemProp v)
    {
        if (v is null) throw new ProtocolException("Missing ItemProp.");
        w.U32(v.SerialNumber);
        w.U32(v.Guid);
        w.U32(v.TypeId);
        w.U32(v.Count);
        w.U32(v.Owner);
        w.U32(v.Creator);
        w.U32(v.Status);
        if ((v.Status & (1u << 0)) != 0)
        {
            w.I64(v.ExpireTime);
        }
        if ((v.Status & (1u << 1)) != 0)
        {
            w.U32(v.ConsumableUseCount);
        }
        if ((v.Status & (1u << 2)) != 0)
        {
            w.U32(v.TransactionCount);
        }
        if ((v.Status & (1u << 3)) != 0)
        {
            if (v.StringArgs is null) throw new ProtocolException("Missing ItemProp.StringArgs.");
            w.CheckCount(v.StringArgs.Count, 255u);
            w.U8((byte)v.StringArgs.Count);
            foreach (var item in v.StringArgs) WriteStringPair(w, item);
        }
        if ((v.Status & (1u << 4)) != 0)
        {
            w.U32(v.ForgeLevel);
            w.U32(v.ForgePoint);
            w.U32(v.Durability);
            w.U32(v.DurabilityMax);
            if (v.DurableStatus is null) throw new ProtocolException("Missing ItemProp.DurableStatus.");
            w.CheckCount(v.DurableStatus.Count, 255u);
            w.U8((byte)v.DurableStatus.Count);
            foreach (var item in v.DurableStatus) w.U16(item);
            if (v.Attributes is null) throw new ProtocolException("Missing ItemProp.Attributes.");
            w.CheckCount(v.Attributes.Count, 255u);
            w.U8((byte)v.Attributes.Count);
            foreach (var item in v.Attributes) WriteKeyDouble(w, item);
            if (v.RandomAttributes is null) throw new ProtocolException("Missing ItemProp.RandomAttributes.");
            w.CheckCount(v.RandomAttributes.Count, 255u);
            w.U8((byte)v.RandomAttributes.Count);
            foreach (var item in v.RandomAttributes) WriteKeyDouble(w, item);
            w.Bool(v.UnlockHole);
            if (v.StarGems is null) throw new ProtocolException("Missing ItemProp.StarGems.");
            w.CheckCount(v.StarGems.Count, 255u);
            w.U8((byte)v.StarGems.Count);
            foreach (var item in v.StarGems) WriteByteU32(w, item);
        }
        if ((v.Status & (1u << 8)) != 0)
        {
            w.U32(v.RareBookLevel);
            w.U64(v.RareBookExp);
            if (v.RareBookAddition is null) throw new ProtocolException("Missing ItemProp.RareBookAddition.");
            w.CheckCount(v.RareBookAddition.Count, 255u);
            w.U8((byte)v.RareBookAddition.Count);
            foreach (var item in v.RareBookAddition) WriteU32Pair(w, item);
            if (v.RareBookQuality is null) throw new ProtocolException("Missing ItemProp.RareBookQuality.");
            w.CheckCount(v.RareBookQuality.Count, 255u);
            w.U8((byte)v.RareBookQuality.Count);
            foreach (var item in v.RareBookQuality) WriteU32Pair(w, item);
            if (v.RareBookEssentials is null) throw new ProtocolException("Missing ItemProp.RareBookEssentials.");
            w.CheckCount(v.RareBookEssentials.Count, 255u);
            w.U8((byte)v.RareBookEssentials.Count);
            foreach (var item in v.RareBookEssentials) w.U32(item);
        }
        if ((v.Status & (1u << 10)) != 0)
        {
            if (v.ZhengWuAttribute is null) throw new ProtocolException("Missing ItemProp.ZhengWuAttribute.");
            w.CheckCount(v.ZhengWuAttribute.Count, 255u);
            w.U8((byte)v.ZhengWuAttribute.Count);
            foreach (var item in v.ZhengWuAttribute) w.U32(item);
            if (v.ZhengWuCount is null) throw new ProtocolException("Missing ItemProp.ZhengWuCount.");
            w.CheckCount(v.ZhengWuCount.Count, 255u);
            w.U8((byte)v.ZhengWuCount.Count);
            foreach (var item in v.ZhengWuCount) w.U8(item);
            if (v.ZhengWuExp is null) throw new ProtocolException("Missing ItemProp.ZhengWuExp.");
            w.CheckCount(v.ZhengWuExp.Count, 255u);
            w.U8((byte)v.ZhengWuExp.Count);
            foreach (var item in v.ZhengWuExp) w.U32(item);
        }
        if ((v.Status & (1u << 11)) != 0)
        {
            w.U32(v.DurabilityAgain11);
            w.U32(v.DurabilityMaxAgain11);
        }
        if ((v.Status & (1u << 13)) != 0)
        {
            w.U32(v.DurabilityAgain13);
            w.U32(v.DurabilityMaxAgain13);
            w.U32(v.GuMuHunger);
            if (v.GuMuAbility is null) throw new ProtocolException("Missing ItemProp.GuMuAbility.");
            w.CheckCount(v.GuMuAbility.Count, 255u);
            w.U8((byte)v.GuMuAbility.Count);
            foreach (var item in v.GuMuAbility) w.U32(item);
            if (v.GuMuRate is null) throw new ProtocolException("Missing ItemProp.GuMuRate.");
            w.CheckCount(v.GuMuRate.Count, 255u);
            w.U8((byte)v.GuMuRate.Count);
            foreach (var item in v.GuMuRate) w.U32(item);
        }
        if ((v.Status & (1u << 14)) != 0)
        {
            w.U32(v.TianYiLevel);
            w.U32(v.TianYiFailCount);
            if (v.TianYiAttrs is null) throw new ProtocolException("Missing ItemProp.TianYiAttrs.");
            w.CheckCount(v.TianYiAttrs.Count, 255u);
            w.U8((byte)v.TianYiAttrs.Count);
            foreach (var item in v.TianYiAttrs) WriteU16Byte(w, item);
        }
        if ((v.Status & (1u << 15)) != 0)
        {
            w.U32(v.SwordLevel);
        }
        if ((v.Status & (1u << 17)) != 0)
        {
            w.U32(v.MartenLevel);
            w.U32(v.MartenSpirituality);
            w.U32(v.MartenTrainingDegree);
            w.U32(v.MartenQuality);
            w.U32(v.MartenHunger);
            w.U32(v.MartenHungerTime);
            w.U32(v.MartenHungerTipsTime);
            w.U32(v.MartenSpellId);
        }
        if ((v.Status & (1u << 16)) != 0)
        {
            w.U32(v.GlyphsLevel);
            w.U32(v.GlyphsQuality);
            if (v.GlyphsAttrIds is null) throw new ProtocolException("Missing ItemProp.GlyphsAttrIds.");
            w.CheckCount(v.GlyphsAttrIds.Count, 255u);
            w.U8((byte)v.GlyphsAttrIds.Count);
            foreach (var item in v.GlyphsAttrIds) w.U32(item);
        }
        if ((v.Status & (1u << 20)) != 0)
        {
            if (v.MountEquipAttrs is null) throw new ProtocolException("Missing ItemProp.MountEquipAttrs.");
            w.CheckCount(v.MountEquipAttrs.Count, 255u);
            w.U8((byte)v.MountEquipAttrs.Count);
            foreach (var item in v.MountEquipAttrs) WriteMountEquipAttribute(w, item);
        }
        if ((v.Status & (1u << 21)) != 0)
        {
            w.U32(v.FengShiFuId);
        }
        if ((v.Status & (1u << 18)) != 0)
        {
            if (v.LingShi is null) throw new ProtocolException("Missing ItemProp.LingShi.");
            w.CheckCount(v.LingShi.Count, 255u);
            w.U8((byte)v.LingShi.Count);
            foreach (var item in v.LingShi) WriteLingShi(w, item);
        }
        if ((v.Status & (1u << 19)) != 0)
        {
            w.U32(v.LingQi);
            w.U32(v.LingShiAttrType);
            w.U32(v.LingLv);
            if (v.LingShiRatios is null) throw new ProtocolException("Missing ItemProp.LingShiRatios.");
            w.CheckCount(v.LingShiRatios.Count, 255u);
            w.U8((byte)v.LingShiRatios.Count);
            foreach (var item in v.LingShiRatios) w.F64(item);
        }
        if ((v.Status & (1u << 22)) != 0)
        {
            w.U32(v.ElementSealLevel);
            w.U32(v.ElementSealRefineLevel);
            w.U32(v.ElementSealRefineRate);
            if (v.ElementZAttrIds is null) throw new ProtocolException("Missing ItemProp.ElementZAttrIds.");
            w.CheckCount(v.ElementZAttrIds.Count, 255u);
            w.U8((byte)v.ElementZAttrIds.Count);
            foreach (var item in v.ElementZAttrIds) w.U32(item);
            if (v.ElementFAttrIdAndLevels is null) throw new ProtocolException("Missing ItemProp.ElementFAttrIdAndLevels.");
            w.CheckCount(v.ElementFAttrIdAndLevels.Count, 255u);
            w.U8((byte)v.ElementFAttrIdAndLevels.Count);
            foreach (var item in v.ElementFAttrIdAndLevels) WriteU32Pair(w, item);
        }
        if ((v.Status & (1u << 23)) != 0)
        {
            w.U32(v.SeaPearlRefineTime);
            if (v.SeaPearlIds is null) throw new ProtocolException("Missing ItemProp.SeaPearlIds.");
            w.CheckCount(v.SeaPearlIds.Count, 255u);
            w.U8((byte)v.SeaPearlIds.Count);
            foreach (var item in v.SeaPearlIds) w.U32(item);
            if (v.SeaPearlIdAndLevels is null) throw new ProtocolException("Missing ItemProp.SeaPearlIdAndLevels.");
            w.CheckCount(v.SeaPearlIdAndLevels.Count, 255u);
            w.U8((byte)v.SeaPearlIdAndLevels.Count);
            foreach (var item in v.SeaPearlIdAndLevels) WriteU32Pair(w, item);
        }
    }

    private static QuestConditionProgress ReadQuestConditionProgress(PacketReader r)
    {
        var v = new QuestConditionProgress();
        v.Progress = r.I64();
        v.UserData = r.I64();
        return v;
    }

    private static void WriteQuestConditionProgress(PacketWriter w, QuestConditionProgress v)
    {
        if (v is null) throw new ProtocolException("Missing QuestConditionProgress.");
        w.I64(v.Progress);
        w.I64(v.UserData);
    }

    private static QuestByteLong ReadQuestByteLong(PacketReader r)
    {
        var v = new QuestByteLong();
        v.Key = r.U8();
        v.Value = r.I64();
        return v;
    }

    private static void WriteQuestByteLong(PacketWriter w, QuestByteLong v)
    {
        if (v is null) throw new ProtocolException("Missing QuestByteLong.");
        w.U8(v.Key);
        w.I64(v.Value);
    }

    private static QuestProp ReadQuestProp(PacketReader r)
    {
        var v = new QuestProp();
        v.DiscardedFirst = r.U32();
        v.QuestTypeId = r.U32();
        v.Status = r.U32();
        v.AcceptTime = r.I64();
        v.ExpireTime = r.I64();
        int count1 = r.Count(r.U8(), 16);
        v.ConditionProgress = new List<QuestConditionProgress>(count1);
        for (int i = 0; i < count1; i++) v.ConditionProgress.Add(ReadQuestConditionProgress(r));
        int count2 = r.Count(r.U8(), 9);
        v.Arguments = new List<QuestByteLong>(count2);
        for (int i = 0; i < count2; i++) v.Arguments.Add(ReadQuestByteLong(r));
        int count3 = r.Count(r.U8(), 4);
        v.StringArguments = new List<StringPair>(count3);
        for (int i = 0; i < count3; i++) v.StringArguments.Add(ReadStringPair(r));
        return v;
    }

    private static void WriteQuestProp(PacketWriter w, QuestProp v)
    {
        if (v is null) throw new ProtocolException("Missing QuestProp.");
        w.U32(v.DiscardedFirst);
        w.U32(v.QuestTypeId);
        w.U32(v.Status);
        w.I64(v.AcceptTime);
        w.I64(v.ExpireTime);
        if (v.ConditionProgress is null) throw new ProtocolException("Missing QuestProp.ConditionProgress.");
        w.CheckCount(v.ConditionProgress.Count, 255u);
        w.U8((byte)v.ConditionProgress.Count);
        foreach (var item in v.ConditionProgress) WriteQuestConditionProgress(w, item);
        if (v.Arguments is null) throw new ProtocolException("Missing QuestProp.Arguments.");
        w.CheckCount(v.Arguments.Count, 255u);
        w.U8((byte)v.Arguments.Count);
        foreach (var item in v.Arguments) WriteQuestByteLong(w, item);
        if (v.StringArguments is null) throw new ProtocolException("Missing QuestProp.StringArguments.");
        w.CheckCount(v.StringArguments.Count, 255u);
        w.U8((byte)v.StringArguments.Count);
        foreach (var item in v.StringArguments) WriteStringPair(w, item);
    }

    private static QuestObjInst ReadQuestObjInst(PacketReader r)
    {
        var v = new QuestObjInst();
        v.ObjectType = r.U32();
        v.ObjectId = r.U32();
        return v;
    }

    private static void WriteQuestObjInst(PacketWriter w, QuestObjInst v)
    {
        if (v is null) throw new ProtocolException("Missing QuestObjInst.");
        w.U32(v.ObjectType);
        w.U32(v.ObjectId);
    }

    private static QuestCondition ReadQuestCondition(PacketReader r)
    {
        var v = new QuestCondition();
        v.ConditionType = r.U32();
        int count1 = r.Count(r.VarU32(), 4);
        v.ConditionIds = new List<uint>(count1);
        for (int i = 0; i < count1; i++) v.ConditionIds.Add(r.U32());
        v.ConditionNum = r.U64();
        int count2 = r.Count(r.VarU32(), 4);
        v.ConditionArgs = new List<uint>(count2);
        for (int i = 0; i < count2; i++) v.ConditionArgs.Add(r.U32());
        int count3 = r.Count(r.VarU32(), 1);
        v.ConditionFlags = new List<bool>(count3);
        for (int i = 0; i < count3; i++) v.ConditionFlags.Add(r.Bool());
        v.NavInfo = ReadQuestObjInst(r);
        return v;
    }

    private static void WriteQuestCondition(PacketWriter w, QuestCondition v)
    {
        if (v is null) throw new ProtocolException("Missing QuestCondition.");
        w.U32(v.ConditionType);
        if (v.ConditionIds is null) throw new ProtocolException("Missing QuestCondition.ConditionIds.");
        w.CheckCount(v.ConditionIds.Count, 4294967295u);
        w.VarU32((uint)v.ConditionIds.Count);
        foreach (var item in v.ConditionIds) w.U32(item);
        w.U64(v.ConditionNum);
        if (v.ConditionArgs is null) throw new ProtocolException("Missing QuestCondition.ConditionArgs.");
        w.CheckCount(v.ConditionArgs.Count, 4294967295u);
        w.VarU32((uint)v.ConditionArgs.Count);
        foreach (var item in v.ConditionArgs) w.U32(item);
        if (v.ConditionFlags is null) throw new ProtocolException("Missing QuestCondition.ConditionFlags.");
        w.CheckCount(v.ConditionFlags.Count, 4294967295u);
        w.VarU32((uint)v.ConditionFlags.Count);
        foreach (var item in v.ConditionFlags) w.Bool(item);
        WriteQuestObjInst(w, v.NavInfo);
    }

    private static QuestChequeReward ReadQuestChequeReward(PacketReader r)
    {
        var v = new QuestChequeReward();
        v.ChequeType = r.U8();
        v.ChequeValue = r.U64();
        v.IsExtra = r.Bool();
        v.Chance = r.F32();
        return v;
    }

    private static void WriteQuestChequeReward(PacketWriter w, QuestChequeReward v)
    {
        if (v is null) throw new ProtocolException("Missing QuestChequeReward.");
        w.U8(v.ChequeType);
        w.U64(v.ChequeValue);
        w.Bool(v.IsExtra);
        w.F32(v.Chance);
    }

    private static QuestItemReward ReadQuestItemReward(PacketReader r)
    {
        var v = new QuestItemReward();
        v.ItemTypeId = r.U32();
        v.ItemCount = r.U32();
        v.ReqCareer = r.U32();
        v.ReqGender = r.U32();
        v.IsExtra = r.Bool();
        v.IsBinding = r.Bool();
        v.Chance = r.F32();
        return v;
    }

    private static void WriteQuestItemReward(PacketWriter w, QuestItemReward v)
    {
        if (v is null) throw new ProtocolException("Missing QuestItemReward.");
        w.U32(v.ItemTypeId);
        w.U32(v.ItemCount);
        w.U32(v.ReqCareer);
        w.U32(v.ReqGender);
        w.Bool(v.IsExtra);
        w.Bool(v.IsBinding);
        w.F32(v.Chance);
    }

    private static QuestPrivateTail ReadQuestPrivateTail(PacketReader r, uint status)
    {
        var v = new QuestPrivateTail();
        if ((status & 0x20000) != 0)
        {
            int count1 = r.Count(r.U8(), 23);
            v.Conditions = new List<QuestCondition>(count1);
            for (int i = 0; i < count1; i++) v.Conditions.Add(ReadQuestCondition(r));
        }
        if ((status & 0x40000) != 0)
        {
            int count2 = r.Count(r.U16(), 14);
            v.ChequeRewards = new List<QuestChequeReward>(count2);
            for (int i = 0; i < count2; i++) v.ChequeRewards.Add(ReadQuestChequeReward(r));
            int count3 = r.Count(r.U16(), 22);
            v.ItemRewards = new List<QuestItemReward>(count3);
            for (int i = 0; i < count3; i++) v.ItemRewards.Add(ReadQuestItemReward(r));
        }
        if ((status & 0x80000) != 0)
        {
            for (int i = 0; i < 5; i++) v.BeforeDialogues[i] = r.U32();
            for (int i = 0; i < 5; i++) v.AfterDialogues[i] = r.U32();
        }
        if ((status & 0x100000) != 0)
        {
            v.SubClass = r.U32();
        }
        if ((status & 0x200000) != 0)
        {
            v.Verifier = ReadQuestObjInst(r);
        }
        return v;
    }

    private static void WriteQuestPrivateTail(PacketWriter w, QuestPrivateTail v, uint status)
    {
        if (v is null) throw new ProtocolException("Missing QuestPrivateTail.");
        if ((status & 0x20000) != 0)
        {
            if (v.Conditions is null) throw new ProtocolException("Missing QuestPrivateTail.Conditions.");
            w.CheckCount(v.Conditions.Count, 255u);
            w.U8((byte)v.Conditions.Count);
            foreach (var item in v.Conditions) WriteQuestCondition(w, item);
        }
        if ((status & 0x40000) != 0)
        {
            if (v.ChequeRewards is null) throw new ProtocolException("Missing QuestPrivateTail.ChequeRewards.");
            w.CheckCount(v.ChequeRewards.Count, 65535u);
            w.U16((ushort)v.ChequeRewards.Count);
            foreach (var item in v.ChequeRewards) WriteQuestChequeReward(w, item);
            if (v.ItemRewards is null) throw new ProtocolException("Missing QuestPrivateTail.ItemRewards.");
            w.CheckCount(v.ItemRewards.Count, 65535u);
            w.U16((ushort)v.ItemRewards.Count);
            foreach (var item in v.ItemRewards) WriteQuestItemReward(w, item);
        }
        if ((status & 0x80000) != 0)
        {
            if (v.BeforeDialogues is null) throw new ProtocolException("Missing QuestPrivateTail.BeforeDialogues.");
            if (v.BeforeDialogues.Length != 5) throw new ProtocolException("QuestPrivateTail.BeforeDialogues must contain 5 elements.");
            foreach (var item in v.BeforeDialogues) w.U32(item);
            if (v.AfterDialogues is null) throw new ProtocolException("Missing QuestPrivateTail.AfterDialogues.");
            if (v.AfterDialogues.Length != 5) throw new ProtocolException("QuestPrivateTail.AfterDialogues must contain 5 elements.");
            foreach (var item in v.AfterDialogues) w.U32(item);
        }
        if ((status & 0x100000) != 0)
        {
            w.U32(v.SubClass);
        }
        if ((status & 0x200000) != 0)
        {
            WriteQuestObjInst(w, v.Verifier);
        }
    }

    private static QuestRecord ReadQuestRecord(PacketReader r)
    {
        var v = new QuestRecord();
        v.QuestProp = ReadQuestProp(r);
        if ((v.QuestProp.Status & 0x10000) != 0)
        {
            v.PrivateTail = ReadQuestPrivateTail(r, v.QuestProp.Status);
        }
        return v;
    }

    private static void WriteQuestRecord(PacketWriter w, QuestRecord v)
    {
        if (v is null) throw new ProtocolException("Missing QuestRecord.");
        WriteQuestProp(w, v.QuestProp);
        if ((v.QuestProp.Status & 0x10000) != 0)
        {
            WriteQuestPrivateTail(w, v.PrivateTail, v.QuestProp.Status);
        }
    }

    private static QuestWatch ReadQuestWatch(PacketReader r)
    {
        var v = new QuestWatch();
        v.QuestTypeId = r.U32();
        v.QuestStatus = r.I8();
        return v;
    }

    private static void WriteQuestWatch(PacketWriter w, QuestWatch v)
    {
        if (v is null) throw new ProtocolException("Missing QuestWatch.");
        w.U32(v.QuestTypeId);
        w.I8(v.QuestStatus);
    }

    private static QuestStorage ReadQuestStorage(PacketReader r)
    {
        var v = new QuestStorage();
        int count1 = r.Count(r.U16(), 31);
        v.Quests = new List<QuestRecord>(count1);
        for (int i = 0; i < count1; i++) v.Quests.Add(ReadQuestRecord(r));
        int count2 = r.Count(r.U16(), 5);
        v.WatchedStatuses = new List<QuestWatch>(count2);
        for (int i = 0; i < count2; i++) v.WatchedStatuses.Add(ReadQuestWatch(r));
        return v;
    }

    private static void WriteQuestStorage(PacketWriter w, QuestStorage v)
    {
        if (v is null) throw new ProtocolException("Missing QuestStorage.");
        if (v.Quests is null) throw new ProtocolException("Missing QuestStorage.Quests.");
        w.CheckCount(v.Quests.Count, 65535u);
        w.U16((ushort)v.Quests.Count);
        foreach (var item in v.Quests) WriteQuestRecord(w, item);
        if (v.WatchedStatuses is null) throw new ProtocolException("Missing QuestStorage.WatchedStatuses.");
        w.CheckCount(v.WatchedStatuses.Count, 65535u);
        w.U16((ushort)v.WatchedStatuses.Count);
        foreach (var item in v.WatchedStatuses) WriteQuestWatch(w, item);
    }

    private static CharacterPreview ReadCharacterPreview(PacketReader r)
    {
        var v = new CharacterPreview();
        v.PlayerId = r.U32();
        v.Nickname = r.String7();
        v.CharTypeId = r.U32();
        v.CreateConfigId = r.U32();
        v.Career = r.U8();
        v.Gender = r.U8();
        v.Experience = r.I64();
        v.Level = r.U32();
        v.VipLevel = r.U32();
        v.CreateTime = r.I64();
        v.LastOnlineTime = r.I64();
        v.EffectItems = r.String7();
        v.LastMapId = r.U32();
        return v;
    }

    private static void WriteCharacterPreview(PacketWriter w, CharacterPreview v)
    {
        if (v is null) throw new ProtocolException("Missing CharacterPreview.");
        w.U32(v.PlayerId);
        w.String7(v.Nickname);
        w.U32(v.CharTypeId);
        w.U32(v.CreateConfigId);
        w.U8(v.Career);
        w.U8(v.Gender);
        w.I64(v.Experience);
        w.U32(v.Level);
        w.U32(v.VipLevel);
        w.I64(v.CreateTime);
        w.I64(v.LastOnlineTime);
        w.String7(v.EffectItems);
        w.U32(v.LastMapId);
    }

}
