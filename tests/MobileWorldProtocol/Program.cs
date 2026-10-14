using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.MobileWorldProtocol;

int assertions = 0;
void Check(bool condition, string reason) { assertions++; if (!condition) throw new Exception(reason); }
void Reject(Action action, string reason)
{
    assertions++;
    try { action(); }
    catch (ProtocolException) { return; }
    throw new Exception("Expected ProtocolException: " + reason);
}
var fixtureDirectory = Path.Combine(AppContext.BaseDirectory, "fixtures");
using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(fixtureDirectory, "manifest.json")));
var root = document.RootElement;
var heroGuid = new ObjGuid(Convert.ToUInt64(root.GetProperty("ids").GetProperty("hero").GetString(), 16));
var creatureGuid = new ObjGuid(Convert.ToUInt64(root.GetProperty("ids").GetProperty("creature").GetString(), 16));
var playerGuid = new ObjGuid(Convert.ToUInt64(root.GetProperty("ids").GetProperty("player").GetString(), 16));
var instanceGuid = new InstGuid(Convert.ToUInt64(root.GetProperty("ids").GetProperty("instance").GetString(), 16));
Packet Load(string name, ushort opcode = 82) => new(opcode, File.ReadAllBytes(Path.Combine(fixtureDirectory, name + ".bin")));
Packet Reencode(Packet packet) => packet.Opcode switch
{
    1 => MobileWorldCodec.EncodeHello(MobileWorldCodec.DecodeHello(packet)),
    2 => MobileWorldCodec.EncodeHelloResponse(MobileWorldCodec.DecodeHelloResponse(packet)),
    22 => MobileWorldCodec.EncodeMmorpgLogin(MobileWorldCodec.DecodeMmorpgLogin(packet)),
    23 => MobileWorldCodec.EncodeMmorpgLoginResponse(MobileWorldCodec.DecodeMmorpgLoginResponse(packet)),
    27 => MobileWorldCodec.EncodeCharacterCreate(MobileWorldCodec.DecodeCharacterCreate(packet)),
    28 => MobileWorldCodec.EncodeCharacterCreateSuccess(MobileWorldCodec.DecodeCharacterCreateSuccess(packet)),
    31 => EmptyList(packet),
    32 => MobileWorldCodec.EncodeCharacterList(MobileWorldCodec.DecodeCharacterList(packet)),
    33 => MobileWorldCodec.EncodeCharacterLogin(MobileWorldCodec.DecodeCharacterLogin(packet)),
    34 => LoginSuccess(packet),
    35 => Logout(packet),
    37 => MobileWorldCodec.EncodeCharacterQueue(MobileWorldCodec.DecodeCharacterQueue(packet)),
    42 => MobileWorldCodec.EncodeEnterMap(MobileWorldCodec.DecodeEnterMap(packet)),
    43 => MobileWorldCodec.EncodeLeaveMap(MobileWorldCodec.DecodeLeaveMap(packet)),
    44 => MobileWorldCodec.EncodeLoadMap(MobileWorldCodec.DecodeLoadMap(packet)),
    45 => EmptyLoad(packet),
    82 => MobileWorldCodec.EncodeCreateObject(MobileWorldCodec.DecodeCreateObject(packet, heroGuid), heroGuid),
    83 => MobileWorldCodec.EncodeRemoveObject(MobileWorldCodec.DecodeRemoveObject(packet)),
    _ => throw new Exception("Unexpected fixture opcode")
};
Packet EmptyList(Packet p) { MobileWorldCodec.DecodeCharacterListRequest(p); return MobileWorldCodec.EncodeCharacterListRequest(); }
Packet LoginSuccess(Packet p) { MobileWorldCodec.DecodeCharacterLoginSuccess(p); return MobileWorldCodec.EncodeCharacterLoginSuccess(); }
Packet Logout(Packet p) { MobileWorldCodec.DecodeCharacterLogout(p); return MobileWorldCodec.EncodeCharacterLogout(); }
Packet EmptyLoad(Packet p) { MobileWorldCodec.DecodeLoadMapFinish(p); return MobileWorldCodec.EncodeLoadMapFinish(); }
int fixtures = 0;
var semanticExports = new Dictionary<string, object>();
foreach (var fixture in root.GetProperty("fixtures").EnumerateArray())
{
    string name = fixture.GetProperty("name").GetString()!;
    var packet = Load(name, fixture.GetProperty("opcode").GetUInt16());
    Check(packet.Payload.Length == fixture.GetProperty("bytes").GetInt32(), name + " frozen size");
    Check(Convert.ToHexString(SHA256.HashData(packet.Payload)).Equals(fixture.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), name + " frozen hash");
    Packet encoded = Reencode(packet);
    Check(encoded.Opcode == packet.Opcode && encoded.Payload.SequenceEqual(packet.Payload), name + " independent expected bytes");
    if (packet.Opcode == 82)
    {
        var value = MobileWorldCodec.DecodeCreateObject(packet, heroGuid);
        semanticExports[name] = new { guidHex = value.Guid.Raw.ToString("x16"), body = JsonSerializer.SerializeToElement(value.Body, value.Body.GetType()) };
        Check(value.Body.Values32[0] == -1 && value.Body.Values32[4] == 17 && value.Body.Values32[9] == 0x3fc00000, name + " i32 slots and raw float bits");
        Check(value.Body.Values64[0] == long.MinValue && value.Body.Values64[3] == 1234567890123L && value.Body.Values64[4] == 2345678901234L, name + " i64 slots");
        string kind = fixture.GetProperty("kind").GetString()!;
        Check(value.Body.GetType() == (kind == "Hero" ? typeof(HeroCreateBody) : kind == "Player" ? typeof(PlayerCreateBody) : typeof(CreatureCreateBody)), name + " class dispatch");
        Check(value.Guid == (kind == "Hero" ? heroGuid : kind == "Player" ? playerGuid : creatureGuid), name + " GUID64");
        Check(value.Body.Locatable.InstanceGuidConsumedDiscarded == instanceGuid, name + " instance64");
        // Every proper prefix is invalid for these complete create-object records.
        for (int length = 0; length < packet.Payload.Length; length++)
            Reject(() => MobileWorldCodec.DecodeCreateObject(new Packet(82, packet.Payload[..length]), heroGuid), name + " truncated at " + length);
    }
    else if (packet.Opcode != 28 && packet.Opcode != 32)
    {
        for (int length = 0; length < packet.Payload.Length; length++)
            Reject(() => Reencode(new Packet(packet.Opcode, packet.Payload[..length])), name + " truncated at " + length);
    }
    Reject(() => Reencode(new Packet(packet.Opcode, [.. packet.Payload, 0x7f])), name + " trailing byte");
    fixtures++;
}
var creature = (CreatureCreateBody)MobileWorldCodec.DecodeCreateObject(Load("creature_rich"), heroGuid).Body;
Check(creature.Locatable.MasterGuid == playerGuid && creature.Locatable.MasterName == "master" && creature.Locatable.AttachGuid == creatureGuid && creature.Locatable.AttachNode == "attach", "master and attach branches");
Check(creature.Unit.Move.IsMoving && creature.Unit.Move.IsTurning && creature.Unit.Move.Points.Count == 2 && creature.Unit.Move.FacePosition.X == 30 && creature.Unit.Move.TargetPosition.X == 40 && creature.Unit.Move.TargetDirection.X == 70, "unit path branch");
Check(creature.Unit.Buffs.Single().CasterGuid == playerGuid && creature.Unit.Buffs.Single().ExtraArgs == "buff参数", "nonempty buff");
Check(creature.Unit.CooldownGroups.Groups.Length == 3 && creature.Unit.CooldownGroups.Groups[2].Cooldowns.Single().CooldownKey == 602 && creature.Unit.CooldownGroups.Groups[0].Cooldowns.Single().ElapsedStartTime == -703, "three separate cooldown groups");
var player = (PlayerCreateBody)MobileWorldCodec.DecodeCreateObject(Load("player_rich"), heroGuid).Body;
Check(player.Player.Name == "角色" && player.Player.GuildTitle == -3 && player.Player.HasPlayerNavPath && player.Player.PlayerNavPath.TargetPosition.X == 80 && player.Player.PlayerNavPath.Points[1].X == 100, "player path has no face vector");
Check(player.Player.Interactive.IsInteracting && player.Player.Interactive.IsFollower && player.Player.Interactive.OtherGuid == creatureGuid && player.Player.Interactive.TextAppearance == "appearance opaque" && player.Player.TitleNickname == "称号", "interaction/title branches");
var item = player.Player.VisibleEquipment.Single().Item;
Check(item.ExpireTime == -100 && item.ConsumableUseCount == 101 && item.TransactionCount == 102 && item.StringArgs.Single().Key == "键", "item bits0..3");
Check(item.ForgeLevel == 104 && item.DurableStatus.Single() == 108 && item.Attributes.Single().Value == 110.5 && item.RandomAttributes.Single().Value == -112.5 && item.UnlockHole && item.StarGems.Single().Value == 113, "item bit4");
Check(item.RareBookLevel == 114 && item.RareBookExp == 115 && item.RareBookAddition.Single().First == 116 && item.RareBookQuality.Single().Second == 119 && item.RareBookEssentials.Single() == 120, "item bit8");
Check(item.ZhengWuAttribute.Single() == 121 && item.ZhengWuCount.Single() == 122 && item.ZhengWuExp.Single() == 123 && item.DurabilityAgain11 == 124 && item.DurabilityMaxAgain11 == 125, "item bits10/11");
Check(item.DurabilityAgain13 == 126 && item.GuMuHunger == 128 && item.GuMuAbility.Single() == 129 && item.GuMuRate.Single() == 130 && item.TianYiAttrs.Single().Key == 133 && item.SwordLevel == 135, "item bits13/14/15");
Check(item.MartenLevel == 136 && item.MartenSpellId == 143 && item.GlyphsLevel == 144 && item.GlyphsAttrIds.Single() == 146, "item source order17 before16");
Check(item.MountEquipAttrs.Single().First == 147 && item.MountEquipAttrs.Single().Third == 149 && item.FengShiFuId == 150 && item.LingShi.Single().Id == 151 && item.LingShi.Single().PropertyText == "灵石" && item.LingShi.Single().Attributes.Single() == 154.5, "item source order20/21 before18");
Check(item.LingQi == 155 && item.LingShiRatios.Single() == 158.5 && item.ElementFAttrIdAndLevels.Single().Second == 164 && item.SeaPearlRefineTime == 165 && item.SeaPearlIdAndLevels.Single().Second == 168, "item bits19/22/23");
var hero = (HeroCreateBody)MobileWorldCodec.DecodeCreateObject(Load("hero_rich"), heroGuid).Body;
Check(hero.Hero.Inventory.BagCapacity == 12 && hero.Hero.Inventory.Equipment.Single().Slot == 0 && hero.Hero.Inventory.WardrobeBag.Single().Slot == 6, "five capacities/seven item lists");
Check(hero.Hero.UnlockedFunctions.Single() == 1101 && hero.Hero.HeroBuffs.Single().BuffKey == 501 && hero.Hero.HeroCooldownGroups.Groups[1].Cooldowns.Single().CooldownKey == 601, "second mandatory buff/cooldown blocks");
Check(hero.Hero.Modifiers.Single().CastCostHP == -1202 && hero.Hero.Modifiers.Single().CastCostMP == -1203 && hero.Hero.Modifiers.Single().EffectRange1 == 8.5f && hero.Hero.Modifiers.Single().EffectLevel == -1204, "modifier signed fields");
Check(hero.Hero.Replacements.Single().Discarded2 == 1303 && hero.Hero.IsStealthLogin, "replacement and terminal bool");
var quest = hero.Hero.Quests.Quests.Single();
Check(quest.QuestProp.DiscardedFirst == 901 && quest.QuestProp.AcceptTime == -903 && quest.QuestProp.ConditionProgress.Single().UserData == -906 && quest.QuestProp.Arguments.Single().Value == -907, "quest base entries");
Check(quest.PrivateTail.Conditions.Single().ConditionIds.Single() == 1002 && quest.PrivateTail.Conditions.Single().ConditionNum == 1003 && quest.PrivateTail.Conditions.Single().NavInfo.ObjectId == 1006, "private condition var7 lists");
Check(quest.PrivateTail.ChequeRewards.Single().ChequeValue == 1007 && quest.PrivateTail.ItemRewards.Single().ReqGender == 1011 && quest.PrivateTail.BeforeDialogues[0] == 1012 && quest.PrivateTail.AfterDialogues[4] == 1021 && quest.PrivateTail.SubClass == 1022 && quest.PrivateTail.Verifier.ObjectId == 1024, "all private quest branches");
Check(MobileWorldCodec.DecodeCharacterList(Load("character_list", 32)).Count == 2 && MobileWorldCodec.DecodeCharacterList(Load("character_list",32))[0].Nickname!.Length == 130, "no outer preview count/string7 crossing127");
Check(heroGuid.Uid == 0xfedcba98 && heroGuid.TypeId == 11 && heroGuid.ServerId == ushort.MaxValue && instanceGuid.Uid == 0xabcdef01 && instanceGuid.MapId == 321 && instanceGuid.TypeId == 0xcdef, "checked-safe GUID component access");
Reject(() => MobileWorldCodec.DecodeCreateObject(Load("hero_minimal"), playerGuid), "Hero body requires matching session identity");
Reject(() => MobileWorldCodec.DecodeCreateObject(Load("player_minimal"), playerGuid), "matching session identity requires Hero extension");
Reject(() => MobileWorldCodec.EncodeCreateObject(new CreateObjectMessage(heroGuid, new PlayerCreateBody()), heroGuid), "writer cannot replace Hero with Player");
Reject(() => MobileWorldCodec.EncodeCreateObject(new CreateObjectMessage(ObjGuid.Create(1,13), new HeroCreateBody()), heroGuid), "internal Hero TID13 not wire branch");
var badBody = new CreatureCreateBody { Values64 = new long[23] };
Reject(() => MobileWorldCodec.EncodeCreateObject(new CreateObjectMessage(creatureGuid,badBody),heroGuid), "property length guard");
var invalidSlot = new HeroCreateBody(); invalidSlot.Hero.Inventory.Bag.Add(new ItemInSlot{Slot=128});
Reject(() => MobileWorldCodec.EncodeCreateObject(new CreateObjectMessage(heroGuid,invalidSlot),heroGuid), "slot bounds guard");
byte[] hugeCount = Load("creature_rich").Payload.ToArray();
BinaryPrimitives.WriteUInt32LittleEndian(hugeCount.AsSpan(415,4),uint.MaxValue);
Reject(() => MobileWorldCodec.DecodeCreateObject(new Packet(82,hugeCount),heroGuid), "u32 path count bounded before allocation");
Reject(() => MobileWorldCodec.DecodeCreateObject(Load("player_rich"),heroGuid,new ProtocolLimits(MaxCollectionCount:0)), "custom collection bound");
Reject(() => new PacketReader(new byte[65532]), "oversize payload guard");
Reject(() => new PacketWriter().Raw(new byte[65532]), "oversize writer guard");
Reject(() => new PacketWriter().String16(new string('中',22000)), "UTF8 byte limit rather than character count");
Reject(() => new PacketReader(new byte[]{0xff,0xff,0xff,0xff,0x10}).VarU32(), "varint overflow");
Reject(() => new PacketReader(new byte[]{0x80,0x80,0x80,0x80,0x80}).VarU32(), "varint unterminated");
Check(new PacketReader(new byte[]{0xff}).Bool(), "source noncanonical true consumed");
var primitiveWriter = new PacketWriter(); primitiveWriter.VarU32(uint.MaxValue);
Check(primitiveWriter.ToArray().SequenceEqual(new byte[]{255,255,255,255,15}), "varuint32 independent expected bytes");
Check(new PacketReader(primitiveWriter.ToArray()).VarU32() == uint.MaxValue, "varuint32 max");
var nanWriter = new PacketWriter(); nanWriter.F32(BitConverter.UInt32BitsToSingle(0x7fc01234));
Check(nanWriter.ToArray().SequenceEqual(new byte[]{0x34,0x12,0xc0,0x7f}), "NaN payload bits preserved");
Check(BitConverter.SingleToUInt32Bits(new PacketReader(nanWriter.ToArray()).F32()) == 0x7fc01234, "NaN read bits preserved");
Directory.CreateDirectory("artifacts");
File.WriteAllText("artifacts/decoded-semantics.json", JsonSerializer.Serialize(semanticExports, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine(JsonSerializer.Serialize(new {passed=true,fixtures,assertions,scope="source-derived world schema only; no Unity, nativeLZ4, server scheduling or historical bridge execution"}));
