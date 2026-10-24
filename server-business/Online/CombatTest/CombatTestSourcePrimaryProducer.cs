using Jianxia2.BusinessHost.Adventure;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using System.Buffers.Binary;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.PlayerZeroAttackSource;
using GsFoundation.EquipmentAttackSource;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

internal static class CombatTestSourcePrimaryProducer
{
    private static readonly Lazy<OriginalFactionBounce> Table=new(()=>
    {
        using var source=typeof(CombatTestSourcePrimaryProducer).Assembly.GetManifestResourceStream("MobileEquipmentCombat.OriginalFactionBounce")
            ??throw new InvalidDataException("combat_test_source_faction_missing");
        using var bytes=new MemoryStream();source.CopyTo(bytes);return OriginalFactionBounce.LoadPinned(bytes.ToArray());
    });
    internal static CombatTestSourcePrimarySnapshot Capture(OnlineState state,uint id,Dictionary<int,long> equipment,StoredCombatTestMonster target,AdventurePosition? historicalPosition=null)
    {
        var t=state.CombatTestWorld!.Players[id];var profile=t.SourcePrimary??throw new InvalidDataException("combat_test_source_profile_missing");
        CombatTestSourcePrimaryPolicy.Validate(t);
        var a=state.Gameplay.Actors[id];var player=state.AdventurePlayers[id];
        if(a.Level!=60||player.Route!=0||a.Potential!=0||!equipment.TryGetValue(2,out long instance)||
            !player.Inventory.Items.TryGetValue(instance,out var item)||t.Items?.Issued.TryGetValue(instance,out var issue)!=true||issue is null)
            throw new InvalidDataException("combat_test_source_owner_or_weapon_missing");
        var definition=CombatTestItemPolicy.Definition(issue.ItemKey)??throw new InvalidDataException("combat_test_source_weapon_unknown");
        if(!definition.IsWeapon||definition.Detail is not(0 or 8)||definition.Key!=$"{item.Genre}/{item.Detail}/{item.Particular}"||item.Generation<1)
            throw new InvalidDataException("combat_test_source_weapon_domain");
        // KnownSourceInt is only the arithmetic known-scalar carrier. The source provenance
        // of these base/modifier scalars is the explicitly NEW persisted profile above.
        KnownSourceInt K(int v)=>KnownSourceInt.FromOriginal(v);
        OriginalBaseStat Stat(int i)=>new(K(profile.NewBaseStats[i]),K(0),K(0),K(0));
        var attributes=PlayerBaseAttributePrefix.Project(new(K(5),K(a.Level),K(player.Route),K(0),K(0),Stat(0),Stat(1),Stat(2),Stat(3),Stat(4)),Table.Value);
        return new(profile.DefinitionSha256,profile.OperationId,state.CombatTestWorld!.WorldId,id,t.Generation,historicalPosition??player.Position,a.Level,player.Route,profile.LearnedSha256,attributes,
            attributes.Dexterity19,instance,item.Generation,definition.Key,definition.SourceSha256,definition.Detail,
            definition.PhysicalMin,definition.PhysicalMax,definition.MagicMin,definition.MagicMax,
            target.SourceKey,target.TemplateKey,target.Level,target.MaxHp,target.Hp,target.InnerDefense);
    }
    internal static ProjectedPlayerAttack Project(CombatTestSourcePrimarySnapshot s,CombatTestSourcePrimaryProfile profile)
    {
        // NEW adapter: bound template ranges, always-active/no-wear test equipment. These
        // synthetic eligibility scalars are NOT native item's seed/quality/durability proof.
        int physical=EquipmentAttackSource.PackPair(new(s.PhysicalMin,s.PhysicalMax));
        int magic=EquipmentAttackSource.PackPair(new(s.MagicMin,s.MagicMax));
        return PlayerZeroAttackSource.Project(new(5,s.Route,s.Attributes,new(true,1,true,s.WeaponDetail,1,1,physical,magic),0),CombatTestSourcePrimaryPolicy.Domain(profile));
    }
    internal static (string Identity,uint Probability,uint External) Seeds(CombatTestSourcePrimarySnapshot snapshot,CombatTestActionRequest q,long acceptedUnixMs)
    {
        string identity=JsonSerializer.Serialize(new{Domain=CombatTestSourcePrimaryPolicy.Id,AcceptedUnixMs=acceptedUnixMs,Snapshot=snapshot,
            Intent=q with{RequestId="",MenuToken="",MovementSession=""}},BusinessStore.Json);
        byte[] digest=SHA256.HashData(Encoding.UTF8.GetBytes(identity));
        string hash=Convert.ToHexString(digest).ToLowerInvariant();
        uint Seed(string label)=>BinaryPrimitives.ReadUInt32LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes(label+":"+hash)));
        return(hash,Seed("probability-v1"),Seed("external-v1"));
    }
}
