using System.Collections.Immutable;
using System.Text.Json.Serialization;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
using G=XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;

// Schema15 bootstrap only: no grant, migration or equip command is admitted yet.
// Instances/locations are reserved for a later source-bound ownership implementation.
public sealed record MultiPartEquipmentPartition([property:JsonRequired]int Version,[property:JsonRequired]long Revision,[property:JsonRequired]ImmutableArray<string> Instances,[property:JsonRequired]ImmutableArray<string> Locations)
{
    public static MultiPartEquipmentPartition Fresh=>new(1,0,ImmutableArray<string>.Empty,ImmutableArray<string>.Empty);
}
public sealed partial class FreshCombatQuestStore
{
    public const string MultiPartEquipmentProfile="NEW-all31-multipart-equipment-bootstrap-fresh-v1";
    public bool IsMultiPartEquipmentProfile=>marker.Profile==MultiPartEquipmentProfile;
    public static FreshCombatQuestStore CreateMultiPartEquipmentGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true);}
    public static FreshCombatQuestStore OpenMultiPartEquipmentGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true);}
    private static void ValidateMultiPartEquipmentShape(Aggregate aggregate)
    {
        if(aggregate.Profile!=MultiPartEquipmentProfile)
        {if(aggregate.MultiEquipment is not null)throw Conflict("multipart_equipment_foreign_profile");return;}
        if(aggregate.SchemaVersion!=15||aggregate.Equipment is not null||aggregate.MultiEquipment is not{Version:1,Revision:0} partition||
            partition.Instances.IsDefault||partition.Locations.IsDefault||partition.Instances.Length!=0||partition.Locations.Length!=0)
            throw Conflict("multipart_equipment_bootstrap_no_ownership_import");
    }
    private static void ValidateMultiPartEquipmentHistory(string directory,Marker marker)
    {
        if(marker.Profile!=MultiPartEquipmentProfile)return;
        foreach(var path in Directory.EnumerateFiles(directory).Where(p=>CommitPattern.IsMatch(Path.GetFileName(p))).Order(StringComparer.Ordinal))
        {
            var record=Parse<CommitRecord>(ReadFile(directory,Path.GetFileName(path),4096));var bytes=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);
            if(Codec.Hash(bytes)!=record.AggregateSha256)throw Conflict("multipart_equipment_history_hash");
            var aggregate=Parse<Aggregate>(bytes);
            if(aggregate.StoreRevision!=record.Sequence||aggregate.Profile!=marker.Profile||aggregate.CharacterId!=marker.CharacterId)
                throw Conflict("multipart_equipment_history_binding");
            ValidateMultiPartEquipmentShape(aggregate);
        }
    }
}
