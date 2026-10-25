using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using GsFoundation.EquipmentAttackSource;
using SourceAttack=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

namespace Jianxia2.BusinessHost;

// NEW optional Root-only ledger, on the SAME authoritative weapon owner. The
// other declaration needs the partial modifier. Absence never issues items.
internal sealed partial record StoredTumoWeaponOwner
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileRootWeaponExtension? RootWeaponExtension{get;init;}
}
internal sealed record StoredMobileRootWeaponGrantItem(
    [property:JsonRequired] StoredTumoWeaponInstance Instance,
    [property:JsonRequired] int InitialBagSlot);
internal sealed record StoredMobileRootWeaponGrant
{
    [JsonRequired] public string OperationId{get;init;}="";
    [JsonRequired] public string RequestHash{get;init;}="";
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long AcceptedMs{get;init;}
    [JsonRequired] public long CommittedTimeHighWatermark{get;init;}
    [JsonRequired] public long OwnerRevisionBefore{get;init;}
    [JsonRequired] public long OwnerRevisionAfter{get;init;}
    [JsonRequired] public long PlayerRevisionBefore{get;init;}
    [JsonRequired] public long PlayerRevisionAfter{get;init;}
    [JsonRequired] public long ActorRevision{get;init;}
    [JsonRequired] public IReadOnlyList<StoredMobileRootWeaponGrantItem> Items{get;init;}=[];
}
internal sealed record StoredMobileRootWeaponExtension
{
    [JsonRequired] public string PolicyId{get;init;}="";
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string SourceSha256{get;init;}="";
    [JsonRequired] public string ProfileSha256{get;init;}="";
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public StoredTumoWeaponInstance Stick{get;init;}=null!;
    [JsonRequired] public StoredTumoWeaponInstance Spear{get;init;}=null!;
    [JsonRequired] public StoredMobileRootWeaponGrant Grant{get;init;}=null!;
}
internal sealed record MobileRootWeaponGrantRequest(uint Character,int Generation,string OperationId,string RequestHash,
    long AcceptedMs,long CreatedMs,long PlayerRevision,long ActorRevision,long ExpectedOwnerRevision,long ExpectedPlayerRevision,
    long CommittedTimeHighWatermark);
internal sealed record MobileRootWeaponGrantProposal(StoredTumoWeaponOwner Owner,StoredAdventureInventory Inventory,
    long PlayerRevision,StoredMobileRootWeaponGrant Receipt,bool Replayed);
internal readonly record struct MobileRootWeaponDefinition(uint Type,int SourceInstanceId,int Detail,int Particular,int Weight,
    string Name,uint WirePrefix,int PhysicalMinimum,int PhysicalMaximum)
{
    internal WeaponTemplate Template
    {
        get
        {
            var resolved=MobileWeaponInstancePolicy.Resolve(Type);
            var exact=new WeaponTemplate(0,Detail,0,70,SourceAttack.PackPair(new(PhysicalMinimum,PhysicalMaximum)),0);
            if(resolved.Genre!=0||resolved.Detail!=Detail||resolved.Particular!=Particular||resolved.Fields!=exact)
                throw new InvalidDataException("root_weapon_extension_source_template");
            return resolved.Fields;
        }
    }
    internal uint WireGuid(uint character)
    {
        if(character is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive)
            throw new InvalidDataException("root_weapon_extension_character_domain");
        return WirePrefix|character;
    }
}

// Pure finite proposal helpers. They do NOT authorize an NPC action, write a
// save, send a 102, infer inventory from appearance, or create a parallel owner.
// The public owner must validate its full current Root state, derive the time
// watermark and complete identifiers, then apply the returned proposal inside
// its existing single prepared whole transition. See the exact hook document.
internal static partial class MobileRootWeaponExtensionPolicy
{
    internal const string PolicyId="NEW-root-stick-spear-source-inventory-v1";
    internal const string InitialGrant="NEW-root-stick-spear-explicit-grant-v1";
    internal const int Version=1;
    internal const string CanonicalRules=MobileRootWeaponSupplyContract.InventoryRules;
    internal static readonly string ProfileSha256=MobileRootWeaponSupplyContract.InventoryProfileSha256;
    internal static IReadOnlyList<MobileRootWeaponDefinition> Entries{get;}=Array.AsReadOnly(new[]{
        new MobileRootWeaponDefinition(1009,8,5,29,50,"水火棍",0x6b000000u,18,36),
        new MobileRootWeaponDefinition(1006,9,6,97,20,"铁枪",0x6c000000u,10,30)});
    internal static MobileRootWeaponDefinition Definition(long instance)=>Entries.SingleOrDefault(d=>d.SourceInstanceId==instance) is var d&&d.Type!=0
        ?d:throw new InvalidDataException("root_weapon_extension_unknown_instance");
    internal static StoredMobileRootWeaponExtension? Find(StoredTumoWeaponOwner owner)=>owner.RootWeaponExtension;
    internal static bool HasExtension(StoredTumoWeaponOwner owner)=>Find(owner) is not null;
    internal static IEnumerable<StoredTumoWeaponInstance> Instances(StoredTumoWeaponOwner owner)
    {
        if(Find(owner) is not{} extension)yield break;
        RequireShape(owner,extension);
        yield return extension.Stick;yield return extension.Spear;
    }
    internal static long NextInstanceId(StoredTumoWeaponOwner owner,bool medicineGranted,ConfiguredMedicineGrantV3? configuredMedicine=null)=>RootDynamicInventoryPolicy.Current(owner,medicineGranted,configuredMedicine);
    private static bool Token(string? value)=>value is{Length:64}&&value.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    private static void RequireRootOwner(StoredTumoWeaponOwner owner)
    {
        if(owner is null||!ConfiguredWeaponPolicy.SupportedOwner(owner)||owner.Policy!=MobileFuhuWeaponCatalog.Policy||
           owner.Character is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive||owner.Generation<1||owner.Revision is<1 or>1_000_000_000||
           owner.Item is null||owner.Glove is null||owner.Staff is null||
           owner.Item.SourceInstanceId!=1||owner.Item.Type!=1001||owner.Item.Guid!=MobileTumoWeaponCatalog.WireGuid(owner.Character)||owner.Item.Serial!=owner.Item.Guid||
           owner.Glove.SourceInstanceId!=2||owner.Glove.Type!=1005||owner.Glove.Guid!=MobileLuohanWeaponCatalog.WireGuid(owner.Character)||owner.Glove.Serial!=owner.Glove.Guid||
           owner.Staff.SourceInstanceId!=3||owner.Staff.Type!=1010||owner.Staff.Guid!=MobileFuhuWeaponCatalog.WireGuid(owner.Character)||owner.Staff.Serial!=owner.Staff.Guid)
            throw new InvalidDataException("root_weapon_extension_existing_owner_required");
    }
    private static void RequireShape(StoredTumoWeaponOwner owner,StoredMobileRootWeaponExtension extension)
    {
        RequireRootOwner(owner);
        if(extension.PolicyId!=PolicyId||extension.Version!=Version||extension.SourceSha256!=MobileTumoWeaponCatalog.SourceSha256||
           extension.ProfileSha256!=ProfileSha256||extension.Character!=owner.Character||extension.Generation!=owner.Generation||
           extension.Stick is null||extension.Spear is null||extension.Grant is not{} g||g.Character!=owner.Character||g.Generation!=owner.Generation||
           !Token(g.OperationId)||!Token(g.RequestHash)||g.AcceptedMs<0||g.CommittedTimeHighWatermark<0||g.AcceptedMs<g.CommittedTimeHighWatermark||
           g.OwnerRevisionBefore is<1 or>=1_000_000_000||g.OwnerRevisionAfter!=g.OwnerRevisionBefore+1||g.OwnerRevisionAfter>owner.Revision||
           g.PlayerRevisionBefore is<1 or>=AdventureInitialPolicy.MaximumRevision||g.PlayerRevisionAfter!=g.PlayerRevisionBefore+1||g.ActorRevision<1||
           g.Items is not{Count:2}||g.Items.Any(i=>i is null||i.Instance is null||i.InitialBagSlot is<0 or>=64)||
           g.Items[0].InitialBagSlot==g.Items[1].InitialBagSlot||g.Items[0].Instance!=extension.Stick||g.Items[1].Instance!=extension.Spear)
            throw new InvalidDataException("root_weapon_extension_shape_or_grant");
        _=MobileWeaponInstancePolicy.TimeSeconds(g.AcceptedMs);
        RequireIdentity(extension.Stick,Entries[0],g);
        RequireIdentity(extension.Spear,Entries[1],g);
    }
    private static void RequireIdentity(StoredTumoWeaponInstance item,MobileRootWeaponDefinition d,StoredMobileRootWeaponGrant g)
    {
        if(item.Type!=d.Type||item.SourceInstanceId!=d.SourceInstanceId||item.SourceGeneration!=1||item.Guid!=d.WireGuid(g.Character)||item.Serial!=item.Guid||
           item.SourceSha256!=MobileTumoWeaponCatalog.SourceSha256||item.RebuildSha256!=MobileWeaponInstancePolicy.RebuildSha256||
           item.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(g.AcceptedMs)||item.Grant is not{} grant||grant.Kind!=InitialGrant||
           grant.AcceptedMs!=g.AcceptedMs||grant.PlayerRevision!=g.PlayerRevisionBefore||grant.ActorRevision!=g.ActorRevision)
            throw new InvalidDataException("root_weapon_extension_identity_or_receipt");
        var rebuilt=SourceAttack.RebuildOrdinaryWeapon(d.Template,item.ItemSeed,item.CreationTime);
        if(item.MaximumDurability!=70||item.CurrentDurability!=70||item.MaximumDurability!=rebuilt.MaximumDurability||
           item.PhysicalPacked!=rebuilt.PhysicalPacked||item.MagicPacked!=rebuilt.MagicPacked||item.Series!=rebuilt.Series)
            throw new InvalidDataException("root_weapon_extension_rebuild");
    }
    internal static void ValidateExtension(StoredTumoWeaponOwner owner,StoredAdventureInventory inventory,int generation,
        long createdMs,long playerRevision,long actorRevision)
    {
        if(Find(owner) is not{} extension)return;
        RequireShape(owner,extension);var g=extension.Grant;
        if(generation!=owner.Generation||createdMs<0||g.AcceptedMs<createdMs||g.CommittedTimeHighWatermark<createdMs||
           g.PlayerRevisionAfter>playerRevision||g.ActorRevision>actorRevision)
            throw new InvalidDataException("root_weapon_extension_owner_revision_or_clock");
        foreach(var item in new[]{extension.Stick,extension.Spear})
        {
            var d=Definition(item.SourceInstanceId);
            if(!inventory.Items.TryGetValue(d.SourceInstanceId,out var source)||source is null||source.InstanceId!=d.SourceInstanceId||source.Generation!=1||
               source.Genre!=0||source.Detail!=d.Detail||source.Particular!=d.Particular||source.Name!=d.Name||source.Quantity!=1||
               source.Weight!=d.Weight||source.RequiredLevel!=1||source.EquipmentSlot!=2||source.SourceCatalogSha256!=MobileTumoWeaponCatalog.SourceSha256)
                throw new InvalidDataException("root_weapon_extension_actual_source");
        }
    }
    // medicineGranted comes from the validated optional medicine owner, NOT from
    // Items/NextInstanceId. heldMedicineInstances excludes exhausted stacks.
    internal static void ValidateInventoryMembership(StoredTumoWeaponOwner owner,StoredAdventureInventory inventory,
        bool medicineGranted,IEnumerable<long> heldMedicineInstances,ConfiguredMedicineGrantV3? configuredMedicine=null)
    {
        RequireRootOwner(owner);
        var medicine=heldMedicineInstances.ToArray();
        if(medicine.Any(i=>i is<4 or>7&&i!=configuredMedicine?.Item.SourceInstanceId)||medicine.Distinct().Count()!=medicine.Length||!medicineGranted&&medicine.Length!=0)
            throw new InvalidDataException("root_weapon_extension_medicine_membership");
        long[] weapons=ConfiguredWeaponPolicy.UnionInstances(owner,HasExtension(owner)?new long[]{1,2,3,8,9}:new long[]{1,2,3});
        var expected=weapons.Concat(medicine).ToHashSet();
        if(inventory is null||inventory.Version!=1||inventory.NextInstanceId!=NextInstanceId(owner,medicineGranted,configuredMedicine)||inventory.Items is null||
           inventory.Items.Count!=expected.Count||!expected.SetEquals(inventory.Items.Keys)||inventory.StorageSlots is not null||
           inventory.Equipment is null||inventory.Equipment.Count>1||inventory.Equipment.Keys.Any(k=>k!=2)||inventory.Equipment.Values.Any(i=>!weapons.Contains(i)))
            throw new InvalidDataException("root_weapon_extension_inventory_membership");
    }
    // existingIdentifiers MUST include every existing owner once, including Root
    // extension items through MobileTumoEquipmentPolicy.Instances. Medicine adds
    // every original grant row, INCLUDING exhausted stacks, exactly once.
    internal static MobileWeaponWireIdentity[] CompleteIdentifiers(IEnumerable<MobileWeaponWireIdentity> existingIdentifiers,
        IEnumerable<MobileWeaponWireIdentity> allRootMedicineGrantIdentities)
    {
        var result=existingIdentifiers.Concat(allRootMedicineGrantIdentities).ToArray();
        MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(result);return result;
    }
    internal static MobileRootWeaponGrantProposal StageGrant(StoredTumoWeaponOwner owner,StoredAdventureInventory inventory,
        MobileRootWeaponGrantRequest request,IEnumerable<MobileWeaponWireIdentity> completeIdentifiers,
        bool medicineGranted,IEnumerable<long> heldMedicineInstances,ConfiguredMedicineGrantV3? configuredMedicine=null)
    {
        RequireRootOwner(owner);
        if(request.Character!=owner.Character||request.Generation!=owner.Generation||!Token(request.OperationId)||!Token(request.RequestHash))
            throw new InvalidOperationException("root_weapon_extension_request_owner");
        var medicine=heldMedicineInstances.ToArray();
        ValidateInventoryMembership(owner,inventory,medicineGranted,medicine,configuredMedicine);
        ValidateExtension(owner,inventory,request.Generation,request.CreatedMs,request.PlayerRevision,request.ActorRevision);
        AdventureCreationService.ValidateInventory(inventory,1,allowRootMedicine:medicineGranted);
        var identities=completeIdentifiers.ToArray();MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(identities);
        foreach(var item in new[]{owner.Item,owner.Glove!,owner.Staff!}.Concat(Instances(owner)))
            if(identities.Count(i=>i.Guid==item.Guid&&i.Serial==item.Serial)!=1)
                throw new InvalidDataException("root_weapon_extension_incomplete_identity_set");
        // Even exhausted stacks retain their four original wire identities.
        // The complete global universe remains caller-owned, but its current
        // character's known medicine domain can be checked here, not assumed.
        for(long instance=4;instance<=7;instance++)
        {
            uint wire=MobileRootMedicineContract.WireGuid(owner.Character,instance);
            if(identities.Count(i=>i.Guid==wire&&i.Serial==wire)!=(medicineGranted?1:0))
                throw new InvalidDataException("root_weapon_extension_medicine_identity_set");
        }
        // Check durable replay before changed revision, space, capacity, clock,
        // availability, or seed generation gates. Caller suppresses publication.
        if(Find(owner) is{} existing)
        {
            if(existing.Grant.OperationId!=request.OperationId)throw new InvalidOperationException("root_weapon_extension_already_granted");
            if(existing.Grant.RequestHash!=request.RequestHash)throw new InvalidOperationException("root_weapon_extension_replay_conflict");
            return new(owner,inventory,request.PlayerRevision,existing.Grant,true);
        }
        if(request.PlayerRevision!=request.ExpectedPlayerRevision||owner.Revision!=request.ExpectedOwnerRevision)
            throw new InvalidOperationException("root_weapon_extension_stale");
        if(request.CreatedMs<0||request.AcceptedMs<request.CreatedMs||request.CommittedTimeHighWatermark<request.CreatedMs||request.AcceptedMs<request.CommittedTimeHighWatermark)
            throw new InvalidOperationException("root_weapon_extension_clock_rollback");
        _=MobileWeaponInstancePolicy.TimeSeconds(request.AcceptedMs);
        if(request.PlayerRevision is<1 or>=AdventureInitialPolicy.MaximumRevision||request.ActorRevision<1||owner.Revision>=1_000_000_000)
            throw new InvalidOperationException("root_weapon_extension_revision_capacity");
        var slots=Enumerable.Range(0,inventory.BagSlots.Count).Where(i=>inventory.BagSlots[i]==0).Take(2).ToArray();
        if(slots.Length!=2)throw new InvalidOperationException("root_weapon_extension_two_free_slots_required");
        if(checked(inventory.CurrentWeight+Entries.Sum(e=>e.Weight))>inventory.MaximumWeight)
            throw new InvalidOperationException("root_weapon_extension_weight_capacity");
        var newWires=Entries.Select(e=>new MobileWeaponWireIdentity(e.WireGuid(owner.Character),e.WireGuid(owner.Character))).ToArray();
        MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(identities.Concat(newWires));
        // Snapshot and verify both original descriptors before allocating either seed.
        // Frozen Entries remain the closed capability/capacity fence, not editable source data.
        var originalMetadata=Entries.Select(OriginalGrantMetadata).ToArray();
        // Both independent production construction inputs are allocated only
        // after all prior gates. Neither preview metadata nor combat RNG is used.
        var stick=Create(Entries[0],request,MobileWeaponInstancePolicy.NewInputs(request.AcceptedMs));
        var spear=Create(Entries[1],request,MobileWeaponInstancePolicy.NewInputs(request.AcceptedMs));
        var grant=new StoredMobileRootWeaponGrant{OperationId=request.OperationId,RequestHash=request.RequestHash,Character=owner.Character,Generation=owner.Generation,
            AcceptedMs=request.AcceptedMs,CommittedTimeHighWatermark=request.CommittedTimeHighWatermark,OwnerRevisionBefore=owner.Revision,OwnerRevisionAfter=owner.Revision+1,
            PlayerRevisionBefore=request.PlayerRevision,PlayerRevisionAfter=request.PlayerRevision+1,ActorRevision=request.ActorRevision,
            Items=Array.AsReadOnly(new[]{new StoredMobileRootWeaponGrantItem(stick,slots[0]),new StoredMobileRootWeaponGrantItem(spear,slots[1])})};
        var extension=new StoredMobileRootWeaponExtension{PolicyId=PolicyId,Version=Version,SourceSha256=MobileTumoWeaponCatalog.SourceSha256,ProfileSha256=ProfileSha256,
            Character=owner.Character,Generation=owner.Generation,Stick=stick,Spear=spear,Grant=grant};
        var updated=owner with{Revision=grant.OwnerRevisionAfter,RootWeaponExtension=extension};
        var candidate=new StoredAdventureInventory{Version=inventory.Version,Width=inventory.Width,Height=inventory.Height,MaximumWeight=inventory.MaximumWeight,
            NextInstanceId=NextInstanceId(updated,medicineGranted,configuredMedicine),BagSlots=[..inventory.BagSlots],Equipment=new(inventory.Equipment),Items=new(inventory.Items),StorageSlots=null};
        for(int index=0;index<Entries.Count;index++)
        {
            var d=Entries[index];var metadata=originalMetadata[index];candidate.Items.Add(d.SourceInstanceId,new StoredAdventureItem{InstanceId=d.SourceInstanceId,Generation=1,Genre=0,Detail=d.Detail,
                Particular=d.Particular,Name=metadata.Name,Quantity=1,Weight=metadata.Weight,RequiredLevel=metadata.RequiredLevel,EquipmentSlot=2,SourceCatalogSha256=MobileTumoWeaponCatalog.SourceSha256});
            candidate.BagSlots[slots[index]]=d.SourceInstanceId;
        }
        ValidateInventoryMembership(updated,candidate,medicineGranted,medicine,configuredMedicine);
        ValidateExtension(updated,candidate,request.Generation,request.CreatedMs,grant.PlayerRevisionAfter,request.ActorRevision);
        AdventureCreationService.ValidateInventory(candidate,1,allowRootMedicine:medicineGranted);
        return new(updated,candidate,grant.PlayerRevisionAfter,grant,false);
    }
    private static GsOrdinaryWeaponFields OriginalGrantMetadata(MobileRootWeaponDefinition d)
    {
        var source=MobileWeaponSourceTemplates.Require(d.Type,MobileTumoWeaponCatalog.SourceSha256).Ordinary;
        if(source.Genre!=0||source.Detail!=d.Detail||source.Particular!=d.Particular||source.Name!=d.Name||
            source.Weight!=d.Weight||source.RequiredLevel!=1)
            throw new InvalidDataException("root_weapon_extension_source_metadata");
        return source;
    }
    private static StoredTumoWeaponInstance Create(MobileRootWeaponDefinition d,MobileRootWeaponGrantRequest r,MobileWeaponInstanceInputs inputs)
    {
        if(inputs.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(r.AcceptedMs))throw new InvalidDataException("root_weapon_extension_creation_input");
        var built=SourceAttack.RebuildOrdinaryWeapon(d.Template,inputs.Seed,inputs.CreationTime);uint wire=d.WireGuid(r.Character);
        return new(){Type=d.Type,Guid=wire,Serial=wire,SourceInstanceId=d.SourceInstanceId,SourceGeneration=1,ItemSeed=inputs.Seed,CreationTime=inputs.CreationTime,
            MaximumDurability=built.MaximumDurability,CurrentDurability=built.MaximumDurability,PhysicalPacked=built.PhysicalPacked,MagicPacked=built.MagicPacked,Series=built.Series,
            SourceSha256=MobileTumoWeaponCatalog.SourceSha256,RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,
            Grant=new(){Kind=InitialGrant,AcceptedMs=r.AcceptedMs,PlayerRevision=r.PlayerRevision,ActorRevision=r.ActorRevision}};
    }
}
