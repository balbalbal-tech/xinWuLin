namespace Jianxia2.MobileWorldProtocol;

/// <summary>Pure mobile payload schemas. No readiness, AOI, scheduling, historical bridge or LZ4 policies.</summary>
public static partial class MobileWorldCodec
{
    private static PacketReader Reader(Packet packet, ushort opcode, ProtocolLimits? limits)
    {
        if (packet is null || packet.Payload is null || packet.Opcode != opcode)
            throw new ProtocolException($"Expected opcode {opcode} and a payload.");
        return new PacketReader(packet.Payload, limits);
    }
    private static Packet Encode(ushort opcode, Action<PacketWriter> write, ProtocolLimits? limits)
    {
        var w = new PacketWriter(limits); write(w); return new Packet(opcode, w.ToArray());
    }
    private static T Decode<T>(Packet packet, ushort opcode, Func<PacketReader, T> read, ProtocolLimits? limits)
    {
        var r = Reader(packet, opcode, limits); T value = read(r); r.EnsureEnd(); return value;
    }
    public static Packet EncodeHello(int version = 1, ProtocolLimits? limits = null) => Encode(1, w => w.I32(version), limits);
    public static int DecodeHello(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 1, r => r.I32(), limits);
    public static Packet EncodeHelloResponse(int error, ProtocolLimits? limits = null) => Encode(2, w => w.I32(error), limits);
    public static int DecodeHelloResponse(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 2, r => r.I32(), limits);
    public static Packet EncodeMmorpgLogin(MmorpgLogin value, ProtocolLimits? limits = null) => Encode(22, w =>
    {
        w.String16(value.DeviceModel); w.String16(value.OperatingSystem); w.String16(value.GraphicsDeviceName);
        w.String16(value.GraphicsDeviceVersion); w.String16(value.Platform); w.U32(value.ChannelType); w.I32(value.LanguageType);
        w.U32(value.GsId); w.U32(value.AccountId); w.Bytes16(value.Token); w.String16(value.AccountSession); w.Bool(value.IsReconnect);
    }, limits);
    public static MmorpgLogin DecodeMmorpgLogin(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 22, r =>
        new MmorpgLogin(r.String16(), r.String16(), r.String16(), r.String16(), r.String16(), r.U32(), r.I32(), r.U32(), r.U32(), r.Bytes16(), r.String16(), r.Bool()), limits);
    public static Packet EncodeMmorpgLoginResponse(MmorpgLoginResponse value, ProtocolLimits? limits = null) => Encode(23, w =>
    { w.U32(value.DiscardedAccountField); w.I32(value.Error); w.String16(value.ErrorText); w.Bytes16(value.ReconnectToken); }, limits);
    public static MmorpgLoginResponse DecodeMmorpgLoginResponse(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 23, r =>
        new MmorpgLoginResponse(r.U32(), r.I32(), r.String16(), r.Bytes16()), limits);
    public static Packet EncodeCharacterCreate(CharacterCreate value, ProtocolLimits? limits = null) => Encode(27, w => { w.String16(value.Name); w.U32(value.CreateConfigId); }, limits);
    public static CharacterCreate DecodeCharacterCreate(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 27, r => new CharacterCreate(r.String16(), r.U32()), limits);
    public static Packet EncodeCharacterCreateSuccess(CharacterCreateSuccess value, ProtocolLimits? limits = null) => Encode(28, w =>
    { w.I32(0); w.U32(value.PlayerId); if (value.AreaId.HasValue) w.U32(value.AreaId.Value); }, limits);
    public static CharacterCreateSuccess DecodeCharacterCreateSuccess(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 28, r =>
    {
        if (r.I32() != 0) throw new ProtocolException("Nonzero character-create FormatArgs tail is outside the accepted success contract.");
        uint player = r.U32(); uint? area = r.Remaining == 0 ? null : r.U32(); return new CharacterCreateSuccess(player, area);
    }, limits);
    public static Packet EncodeCharacterListRequest(ProtocolLimits? limits = null) => Encode(31, _ => { }, limits);
    public static void DecodeCharacterListRequest(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 31, _ => true, limits);
    public static Packet EncodeCharacterList(IReadOnlyList<CharacterPreview> previews, ProtocolLimits? limits = null) => Encode(32, w =>
    {
        if (previews is null) throw new ProtocolException("Missing character previews.");
        w.CheckCount(previews.Count);
        foreach (var preview in previews) WriteCharacterPreview(w, preview);
    }, limits);
    public static IReadOnlyList<CharacterPreview> DecodeCharacterList(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 32, r =>
    {
        var result = new List<CharacterPreview>();
        while (r.Remaining > 0) { r.Count((uint)result.Count + 1); result.Add(ReadCharacterPreview(r)); }
        return (IReadOnlyList<CharacterPreview>)result;
    }, limits);
    public static Packet EncodeCharacterLogin(uint playerId, ProtocolLimits? limits = null) => Encode(33, w => w.U32(playerId), limits);
    public static uint DecodeCharacterLogin(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 33, r => r.U32(), limits);
    public static Packet EncodeCharacterLoginSuccess(ProtocolLimits? limits = null) => Encode(34, w => w.I32(0), limits);
    public static void DecodeCharacterLoginSuccess(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 34, r =>
    {
        if (r.I32() != 0) throw new ProtocolException("Nonzero character-login FormatArgs tail is outside the accepted success contract.");
        return true;
    }, limits);
    public static Packet EncodeCharacterLogout(ProtocolLimits? limits = null) => Encode(35, _ => { }, limits);
    public static void DecodeCharacterLogout(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 35, _ => true, limits);
    // Opcode36 intentionally has no fabricated encoder: original handler leaves its payload unconsumed.
    public static Packet EncodeCharacterQueue(uint count, ProtocolLimits? limits = null) => Encode(37, w => w.U32(count), limits);
    public static uint DecodeCharacterQueue(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 37, r => r.U32(), limits);
    public static Packet EncodeEnterMap(PlayerEnterMap value, ProtocolLimits? limits = null) => Encode(42, w =>
    { w.Guid(value.HeroGuid); w.Instance(value.InstanceGuid); w.Vec3(value.Position); w.Vec3(value.Direction); }, limits);
    public static PlayerEnterMap DecodeEnterMap(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 42, r => new PlayerEnterMap(r.Guid(), r.Instance(), r.Vec3(), r.Vec3()), limits);
    public static Packet EncodeLeaveMap(PlayerLeaveMap value, ProtocolLimits? limits = null) => Encode(43, w => { w.Guid(value.HeroGuid); w.Instance(value.InstanceGuid); }, limits);
    public static PlayerLeaveMap DecodeLeaveMap(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 43, r => new PlayerLeaveMap(r.Guid(), r.Instance()), limits);
    public static Packet EncodeLoadMap(PlayerLoadMap value, ProtocolLimits? limits = null) => Encode(44, w => { w.Guid(value.HeroGuid); w.Instance(value.InstanceGuid); w.Vec4(value.LoadPosition); }, limits);
    public static PlayerLoadMap DecodeLoadMap(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 44, r => new PlayerLoadMap(r.Guid(), r.Instance(), r.Vec4()), limits);
    public static Packet EncodeLoadMapFinish(ProtocolLimits? limits = null) => Encode(45, _ => { }, limits);
    public static void DecodeLoadMapFinish(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 45, _ => true, limits);
    public static Packet EncodeRemoveObject(ObjGuid guid, ProtocolLimits? limits = null) => Encode(83, w => w.Guid(guid), limits);
    public static ObjGuid DecodeRemoveObject(Packet packet, ProtocolLimits? limits = null) => Decode(packet, 83, r => r.Guid(), limits);

    private static ObjectCreateBody NewBody(ObjGuid guid, ObjGuid sessionHeroGuid) => guid.TypeId switch
    {
        10 => new CreatureCreateBody(),
        11 when guid == sessionHeroGuid => new HeroCreateBody(),
        11 => new PlayerCreateBody(),
        _ => throw new ProtocolException($"Object TID {guid.TypeId} is outside the accepted Creature/Player/Hero creation profile.")
    };
    private static void CheckBody(ObjGuid guid, ObjGuid sessionHeroGuid, ObjectCreateBody body)
    {
        if (body is null || body.GetType() != NewBody(guid, sessionHeroGuid).GetType())
            throw new ProtocolException("Creation body does not match GUID TID/session Hero identity; there is no fullHero wire flag.");
        if (body.Values32 is null || body.Values32.Length != body.PropertyCount32 || body.Values64 is null || body.Values64.Length != body.PropertyCount64)
            throw new ProtocolException("Incorrect full-property array lengths.");
        if (body is PlayerCreateBody player)
            ValidateSlots(player.Player?.VisibleEquipment, 42, "visibleEquipment");
        if (body is HeroCreateBody hero)
        {
            Inventory? i = hero.Hero?.Inventory;
            if (i is null) throw new ProtocolException("Missing Hero inventory.");
            ValidateSlots(i.Equipment, 42, "equipment"); ValidateSlots(i.Bag, 128, "bag"); ValidateSlots(i.Bank, 350, "bank");
            ValidateSlots(i.LifeBag, 300, "lifeBag"); ValidateSlots(i.SeaPearlBag, 300, "seaPearlBag");
            ValidateSlots(i.ElementSealBag, 300, "elementSealBag"); ValidateSlots(i.WardrobeBag, 128, "wardrobeBag");
        }
    }
    private static void ValidateSlots(IEnumerable<ItemInSlot>? items, uint capacity, string name)
    {
        if (items is null) throw new ProtocolException($"Missing {name}.");
        foreach (var i in items)
            if (i is null || i.Slot >= capacity) throw new ProtocolException($"Invalid {name} item slot.");
    }
    public static Packet EncodeCreateObject(CreateObjectMessage value, ObjGuid sessionHeroGuid, ProtocolLimits? limits = null)
    {
        if (value is null) throw new ProtocolException("Missing object creation message.");
        CheckBody(value.Guid, sessionHeroGuid, value.Body);
        return Encode(82, w =>
        {
            w.Guid(value.Guid);
            foreach (int i in value.Body.Values32) w.I32(i);
            foreach (long i in value.Body.Values64) w.I64(i);
            WriteLocatableTail(w, value.Body.Locatable); WriteUnitTail(w, value.Body.Unit);
            if (value.Body is CreatureCreateBody creature) WriteCreatureTail(w, creature.Creature);
            if (value.Body is PlayerCreateBody player) WritePlayerTail(w, player.Player);
            if (value.Body is HeroCreateBody hero) WriteHeroTail(w, hero.Hero);
        }, limits);
    }
    public static CreateObjectMessage DecodeCreateObject(Packet packet, ObjGuid sessionHeroGuid, ProtocolLimits? limits = null) => Decode(packet, 82, r =>
    {
        ObjGuid guid = r.Guid(); ObjectCreateBody body = NewBody(guid, sessionHeroGuid);
        for (int i = 0; i < body.Values32.Length; i++) body.Values32[i] = r.I32();
        for (int i = 0; i < body.Values64.Length; i++) body.Values64[i] = r.I64();
        body.Locatable = ReadLocatableTail(r); body.Unit = ReadUnitTail(r);
        if (body is CreatureCreateBody creature) creature.Creature = ReadCreatureTail(r);
        if (body is PlayerCreateBody player) player.Player = ReadPlayerTail(r);
        if (body is HeroCreateBody hero) hero.Hero = ReadHeroTail(r);
        CheckBody(guid, sessionHeroGuid, body);
        return new CreateObjectMessage(guid, body);
    }, limits);
}
