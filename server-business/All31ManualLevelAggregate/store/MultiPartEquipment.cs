using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Buffers.Binary;
using System.Text.Json.Nodes;
using XinWuLin.All31Combat;
using System.Text.Json.Serialization;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
using G=XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;

// Version1 remains the empty bootstrap. Explicit server-only claim advances to version2.
// Version3 adds audited movement of that same weapon between bag:0 and source slot2.
public sealed record MultiPartEquipmentPartition([property:JsonRequired]int Version,[property:JsonRequired]long Revision,[property:JsonRequired]ImmutableArray<string> Instances,[property:JsonRequired]ImmutableArray<string> Locations)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TrainingEquipmentOperation? Claim {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OwnedTrainingWeapon? Instance {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ImmutableArray<TrainingEquipmentOperation>? Moves {get;init;}
    public static MultiPartEquipmentPartition Fresh=>new(1,0,ImmutableArray<string>.Empty,ImmutableArray<string>.Empty);
}
public sealed partial class FreshCombatQuestStore
{
    public const string MultiPartEquipmentProfile="NEW-all31-multipart-equipment-bootstrap-fresh-v1";
    public static string MultiPartClaimPolicySha256=>Codec.Hash(Bytes(new{Version="NEW-multipart-training-claim-v1",SourceInstancePolicy=NewOwnedTrainingWeaponPolicy.Sha256,Quantity=1,Location="bag:0",Claim="once-per-character",Inventory="independent-instance-register-no-legacy-key",Effects="none"}));
    public static string MultiPartMovePolicySha256=>Codec.Hash(Bytes(new{Version="NEW-multipart-training-move-v1",SourceInstancePolicy=NewOwnedTrainingWeaponPolicy.Sha256,SourceSlotRule="weapon-detail5-to-equip-position2",Bag="bag:0",Worn="worn:2",Qualification="NEW-training-only-live-owner",Effects="none"}));
    public bool IsMultiPartEquipmentProfile=>marker.Profile==MultiPartEquipmentProfile;
    public static FreshCombatQuestStore CreateMultiPartEquipmentGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true);}
    public static FreshCombatQuestStore OpenMultiPartEquipmentGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true);}
    private static void ValidateMultiPartEquipmentShape(Aggregate aggregate)
    {
        if(aggregate.Profile==GsFreshBootstrapProfile){if(!Bytes(aggregate.MultiEquipment).AsSpan().SequenceEqual(Bytes(MultiPartEquipmentPartition.Fresh)))throw Conflict("gs_fresh_equipment_must_be_empty");return;}
        if(aggregate.Profile is not(MultiPartEquipmentProfile or CombinedGuideEquipmentProfile or CombinedGuideRebindProfile))
        {if(aggregate.MultiEquipment is not null)throw Conflict("multipart_equipment_foreign_profile");return;}
        if(aggregate.Profile is CombinedGuideEquipmentProfile or CombinedGuideRebindProfile)ValidateCombinedBootstrap(aggregate);
        var p=aggregate.MultiEquipment;
        if(aggregate.SchemaVersion!=SchemaFor(aggregate.Profile,true)||aggregate.Equipment is not null||p is null||p.Instances.IsDefault||p.Locations.IsDefault)
            throw Conflict("multipart_equipment_shape");
        if(p.Version==1&&p.Revision==0&&p.Instances.IsEmpty&&p.Locations.IsEmpty&&p.Claim is null&&p.Instance is null&&p.Moves is null)return;
        var c=p.Claim;
        if((p.Version!=2&&p.Version!=3)||c is null||c.Kind!="MultiClaim"||!Id(c.OperationId)||c.CharacterId!=aggregate.CharacterId||
            c.StoreRevision<1||c.StoreRevision>aggregate.StoreRevision||!Hash(c.BeforeAggregateSha256)||c.PolicySha256!=MultiPartClaimPolicySha256||c.ReceiptSha256!=EquipmentReceiptHash(c))
            throw Conflict("multipart_equipment_claim_shape");
        NewOwnedTrainingWeaponPolicy.Validate(p.Instance,aggregate.CharacterId,c.ReceiptSha256);
        bool worn=false;
        if(p.Version==2){if(p.Revision!=1||p.Moves is not null)throw Conflict("multipart_equipment_v2_shape");}
        else
        {
            if(p.Moves is not{} moves||moves.IsDefaultOrEmpty||moves.Length>MaximumTrainingEquipmentOperations||p.Revision!=1L+moves.Length)throw Conflict("multipart_equipment_moves_shape");
            var ids=new HashSet<string>(StringComparer.Ordinal){c.OperationId};long last=c.StoreRevision;
            foreach(var op in moves)
            {
                if(op is null||!Id(op.OperationId)||!ids.Add(op.OperationId)||op.Kind!=(worn?"MultiUnequip":"MultiEquip")||op.CharacterId!=aggregate.CharacterId||op.StoreRevision<=last||op.StoreRevision>aggregate.StoreRevision||!Hash(op.BeforeAggregateSha256)||op.PolicySha256!=MultiPartMovePolicySha256||op.ReceiptSha256!=EquipmentReceiptHash(op))throw Conflict("multipart_equipment_move_receipt");
                worn=!worn;last=op.StoreRevision;
            }
        }
        if(p.Instances.Length!=1||p.Instances[0]!=p.Instance!.InstanceId||p.Locations.Length!=1||p.Locations[0]!=(worn?"worn:2":"bag:0"))throw Conflict("multipart_equipment_ownership");
    }
    // Server-only issuance. Host must authorize the reward/NPC capability before invoking;
    // there is intentionally no player wire command or UI route in this slice.
    public static string CombinedEquipmentOperationsPolicySha256=>G.Policy.Hash(new{Version="NEW-combined-equipment-live-map-cas-v1",Manifest=CombinedGuideEquipmentManifestSha256,Claim=MultiPartClaimPolicySha256,Move=MultiPartMovePolicySha256,Scope="schema16-live-authenticated-map-owner",Preservation="all-other-root-fields",Effects="none"});
    public CombatQuestSnapshot ClaimCombinedTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId)=>ClaimMultiPartWeapon(owner,expected,operationId,true);
    public CombatQuestSnapshot EquipCombinedTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId,string instanceId,int generation)=>MoveMultiPartTrainingWeapon(owner,expected,operationId,instanceId,generation,true,true);
    public CombatQuestSnapshot UnequipCombinedTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId,string instanceId,int generation)=>MoveMultiPartTrainingWeapon(owner,expected,operationId,instanceId,generation,false,true);
    public CombatQuestSnapshot ClaimMultiPartTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId)=>ClaimMultiPartWeapon(owner,expected,operationId,false);
    private CombatQuestSnapshot ClaimMultiPartWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId,bool combined)
    {
        lock(gate)
        {
            RequireLease(owner);CheckExpected(expected);
            if(!(combined?IsCombinedGuideEquipmentProfile:IsMultiPartEquipmentProfile)||current.PlayerLife?.Hp is not >0||current.MultiEquipment is not {Version:1,Revision:0}||!Id(operationId))throw Conflict("multipart_equipment_claim_scope");
            if(combined)_=RequireGenericMapOwner(owner);
            var op=new TrainingEquipmentOperation(operationId,"MultiClaim",current.CharacterId,checked(current.StoreRevision+1),current.AggregateSha256,MultiPartClaimPolicySha256,"");
            op=op with{ReceiptSha256=EquipmentReceiptHash(op)};
            var instance=NewOwnedTrainingWeaponPolicy.Create(current.CharacterId,op.ReceiptSha256,BinaryPrimitives.ReadUInt32LittleEndian(RandomNumberGenerator.GetBytes(4)),checked((uint)submitClock.GetUtcNow().ToUnixTimeSeconds()));
            var partition=new MultiPartEquipmentPartition(2,1,ImmutableArray.Create(instance.InstanceId),ImmutableArray.Create("bag:0")){Claim=op,Instance=instance};
            return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,multiEquipment:partition);
        }
    }
    public CombatQuestSnapshot EquipMultiPartTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId,string instanceId,int generation)=>MoveMultiPartTrainingWeapon(owner,expected,operationId,instanceId,generation,true);
    public CombatQuestSnapshot UnequipMultiPartTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId,string instanceId,int generation)=>MoveMultiPartTrainingWeapon(owner,expected,operationId,instanceId,generation,false);
    private CombatQuestSnapshot MoveMultiPartTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId,string instanceId,int generation,bool equip,bool combined=false)
    {
        lock(gate)
        {
            RequireLease(owner);CheckExpected(expected);
            var p=current.MultiEquipment;
            if(!(combined?IsCombinedGuideEquipmentProfile:IsMultiPartEquipmentProfile)||current.PlayerLife?.Hp is not >0||p?.Instance is not{} instance||p.Claim is null||instance.InstanceId!=instanceId||instance.Generation!=generation||!Id(operationId)||operationId==p.Claim.OperationId||p.Locations[0]!=(equip?"bag:0":"worn:2"))throw Conflict("multipart_equipment_move_scope");
            if(combined)_=RequireGenericMapOwner(owner);
            NewOwnedTrainingWeaponPolicy.Validate(instance,current.CharacterId,p.Claim.ReceiptSha256);
            var moves=p.Moves??ImmutableArray<TrainingEquipmentOperation>.Empty;
            if(moves.Length>=MaximumTrainingEquipmentOperations||moves.Any(o=>o.OperationId==operationId))throw Conflict("multipart_equipment_move_replay_or_budget");
            var op=new TrainingEquipmentOperation(operationId,equip?"MultiEquip":"MultiUnequip",current.CharacterId,checked(current.StoreRevision+1),current.AggregateSha256,MultiPartMovePolicySha256,"");op=op with{ReceiptSha256=EquipmentReceiptHash(op)};
            return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,multiEquipment:p with{Version=3,Revision=checked(p.Revision+1),Locations=ImmutableArray.Create(equip?"worn:2":"bag:0"),Moves=moves.Add(op)});
        }
    }
    private static void ValidateMultiPartEquipmentTransition(Aggregate? before,Aggregate after)
    {
        ValidateMultiPartEquipmentShape(after);if(after.Profile is not(MultiPartEquipmentProfile or CombinedGuideEquipmentProfile or CombinedGuideRebindProfile))return;
        if(before is null){if(after.StoreRevision!=0||!Bytes(after.MultiEquipment).AsSpan().SequenceEqual(Bytes(MultiPartEquipmentPartition.Fresh)))throw Conflict("multipart_equipment_genesis");return;}
        if(before.CharacterId!=after.CharacterId||before.Profile!=after.Profile||after.StoreRevision!=before.StoreRevision+1)throw Conflict("multipart_equipment_history_scope");
        if(Bytes(before.MultiEquipment).AsSpan().SequenceEqual(Bytes(after.MultiEquipment)))return;
        var c=after.MultiEquipment!.Claim;
        if(before.PlayerLife?.Hp is not >0)throw Conflict("multipart_equipment_dead_transition");
        if(before.MultiEquipment is{Version:1,Revision:0})
        {if(after.MultiEquipment.Version!=2||c is null||c.StoreRevision!=after.StoreRevision||c.BeforeAggregateSha256!=Codec.Hash(Bytes(before)))throw Conflict("multipart_equipment_claim_transition");}
        else
        {
            var b=before.MultiEquipment??throw Conflict("multipart_equipment_predecessor");var p=after.MultiEquipment;var old=b.Moves??ImmutableArray<TrainingEquipmentOperation>.Empty;var moves=p.Moves??ImmutableArray<TrainingEquipmentOperation>.Empty;
            if(p.Version!=3||p.Revision!=b.Revision+1||p.Claim!=b.Claim||p.Instance!=b.Instance||!p.Instances.SequenceEqual(b.Instances)||moves.Length!=old.Length+1||!moves.Take(old.Length).SequenceEqual(old))throw Conflict("multipart_equipment_move_conservation");
            var op=moves[^1];if(op.StoreRevision!=after.StoreRevision||op.BeforeAggregateSha256!=Codec.Hash(Bytes(before)))throw Conflict("multipart_equipment_move_root_cas");
        }
        static string Preserved(Aggregate a){var n=JsonNode.Parse(Bytes(a))!.AsObject();n.Remove("storeRevision");n.Remove("multiEquipment");return n.ToJsonString();}
        if(Preserved(before)!=Preserved(after))throw Conflict("multipart_equipment_atomic_preservation");
    }
    private static void ValidateMultiPartEquipmentHistory(string directory,Marker marker)
    {
        if(marker.Profile is not(MultiPartEquipmentProfile or CombinedGuideEquipmentProfile or CombinedGuideRebindProfile))return;
        Aggregate? previous=null;
        foreach(var path in Directory.EnumerateFiles(directory).Where(p=>CommitPattern.IsMatch(Path.GetFileName(p))).Order(StringComparer.Ordinal))
        {
            var record=Parse<CommitRecord>(ReadFile(directory,Path.GetFileName(path),4096));var bytes=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);
            if(Codec.Hash(bytes)!=record.AggregateSha256)throw Conflict("multipart_equipment_history_hash");
            var aggregate=Parse<Aggregate>(bytes);
            if(aggregate.StoreRevision!=record.Sequence||aggregate.Profile!=marker.Profile||aggregate.CharacterId!=marker.CharacterId)
                throw Conflict("multipart_equipment_history_binding");
            ValidateMultiPartEquipmentTransition(previous,aggregate);previous=aggregate;
        }
    }
}
