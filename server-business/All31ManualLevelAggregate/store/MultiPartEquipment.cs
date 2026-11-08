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
// This slice admits one source-validated training weapon at bag:0, not arbitrary imports.
public sealed record MultiPartEquipmentPartition([property:JsonRequired]int Version,[property:JsonRequired]long Revision,[property:JsonRequired]ImmutableArray<string> Instances,[property:JsonRequired]ImmutableArray<string> Locations)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public TrainingEquipmentOperation? Claim {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OwnedTrainingWeapon? Instance {get;init;}
    public static MultiPartEquipmentPartition Fresh=>new(1,0,ImmutableArray<string>.Empty,ImmutableArray<string>.Empty);
}
public sealed partial class FreshCombatQuestStore
{
    public const string MultiPartEquipmentProfile="NEW-all31-multipart-equipment-bootstrap-fresh-v1";
    public static string MultiPartClaimPolicySha256=>Codec.Hash(Bytes(new{Version="NEW-multipart-training-claim-v1",SourceInstancePolicy=NewOwnedTrainingWeaponPolicy.Sha256,Quantity=1,Location="bag:0",Claim="once-per-character",Inventory="independent-instance-register-no-legacy-key",Effects="none"}));
    public bool IsMultiPartEquipmentProfile=>marker.Profile==MultiPartEquipmentProfile;
    public static FreshCombatQuestStore CreateMultiPartEquipmentGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true);}
    public static FreshCombatQuestStore OpenMultiPartEquipmentGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true);}
    private static void ValidateMultiPartEquipmentShape(Aggregate aggregate)
    {
        if(aggregate.Profile!=MultiPartEquipmentProfile)
        {if(aggregate.MultiEquipment is not null)throw Conflict("multipart_equipment_foreign_profile");return;}
        var p=aggregate.MultiEquipment;
        if(aggregate.SchemaVersion!=15||aggregate.Equipment is not null||p is null||p.Instances.IsDefault||p.Locations.IsDefault)
            throw Conflict("multipart_equipment_shape");
        if(p.Version==1&&p.Revision==0&&p.Instances.IsEmpty&&p.Locations.IsEmpty&&p.Claim is null&&p.Instance is null)return;
        var c=p.Claim;
        if(p.Version!=2||p.Revision!=1||c is null||c.Kind!="MultiClaim"||!Id(c.OperationId)||c.CharacterId!=aggregate.CharacterId||
            c.StoreRevision<1||c.StoreRevision>aggregate.StoreRevision||!Hash(c.BeforeAggregateSha256)||c.PolicySha256!=MultiPartClaimPolicySha256||c.ReceiptSha256!=EquipmentReceiptHash(c))
            throw Conflict("multipart_equipment_claim_shape");
        NewOwnedTrainingWeaponPolicy.Validate(p.Instance,aggregate.CharacterId,c.ReceiptSha256);
        if(p.Instances.Length!=1||p.Instances[0]!=p.Instance!.InstanceId||p.Locations.Length!=1||p.Locations[0]!="bag:0")throw Conflict("multipart_equipment_ownership");
    }
    // Server-only issuance. Host must authorize the reward/NPC capability before invoking;
    // there is intentionally no player wire command or UI route in this slice.
    public CombatQuestSnapshot ClaimMultiPartTrainingWeapon(AggregateLease owner,CombatQuestSnapshot expected,string operationId)
    {
        lock(gate)
        {
            RequireLease(owner);CheckExpected(expected);
            if(!IsMultiPartEquipmentProfile||current.PlayerLife?.Hp is not >0||current.MultiEquipment is not {Version:1,Revision:0}||!Id(operationId))throw Conflict("multipart_equipment_claim_scope");
            var op=new TrainingEquipmentOperation(operationId,"MultiClaim",current.CharacterId,checked(current.StoreRevision+1),current.AggregateSha256,MultiPartClaimPolicySha256,"");
            op=op with{ReceiptSha256=EquipmentReceiptHash(op)};
            var instance=NewOwnedTrainingWeaponPolicy.Create(current.CharacterId,op.ReceiptSha256,BinaryPrimitives.ReadUInt32LittleEndian(RandomNumberGenerator.GetBytes(4)),checked((uint)submitClock.GetUtcNow().ToUnixTimeSeconds()));
            var partition=new MultiPartEquipmentPartition(2,1,ImmutableArray.Create(instance.InstanceId),ImmutableArray.Create("bag:0")){Claim=op,Instance=instance};
            return Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,multiEquipment:partition);
        }
    }
    private static void ValidateMultiPartEquipmentTransition(Aggregate? before,Aggregate after)
    {
        ValidateMultiPartEquipmentShape(after);if(after.Profile!=MultiPartEquipmentProfile)return;
        if(before is null){if(after.StoreRevision!=0||!Bytes(after.MultiEquipment).AsSpan().SequenceEqual(Bytes(MultiPartEquipmentPartition.Fresh)))throw Conflict("multipart_equipment_genesis");return;}
        if(before.CharacterId!=after.CharacterId||before.Profile!=after.Profile||after.StoreRevision!=before.StoreRevision+1)throw Conflict("multipart_equipment_history_scope");
        if(Bytes(before.MultiEquipment).AsSpan().SequenceEqual(Bytes(after.MultiEquipment)))return;
        var c=after.MultiEquipment!.Claim;
        if(before.MultiEquipment is not{Version:1,Revision:0}||after.MultiEquipment.Version!=2||before.PlayerLife?.Hp is not >0||c is null||c.StoreRevision!=after.StoreRevision||c.BeforeAggregateSha256!=Codec.Hash(Bytes(before)))throw Conflict("multipart_equipment_claim_transition");
        static string Preserved(Aggregate a){var n=JsonNode.Parse(Bytes(a))!.AsObject();n.Remove("storeRevision");n.Remove("multiEquipment");return n.ToJsonString();}
        if(Preserved(before)!=Preserved(after))throw Conflict("multipart_equipment_atomic_preservation");
    }
    private static void ValidateMultiPartEquipmentHistory(string directory,Marker marker)
    {
        if(marker.Profile!=MultiPartEquipmentProfile)return;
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
