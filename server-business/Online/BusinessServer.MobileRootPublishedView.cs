using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private static string RootPublishedSemanticFingerprint(OnlineState state,uint id,StoredMobileMetricResources? provenBeforeResources=null)
    {
        // Source idle-heartbeat durability advances these two bookkeeping
        // counters even with identical gameplay. Normalize exactly those two
        // top-level revisions, never arbitrary nested revision/cast/item fields.
        static string WithoutBookkeepingRevision(object value)
        {
            var json=JsonSerializer.SerializeToElement(value,BusinessStore.Json);
            using var stream=new MemoryStream();using(var writer=new Utf8JsonWriter(stream))
            {writer.WriteStartObject();foreach(var property in json.EnumerateObject())if(!property.Name.Equals("revision",StringComparison.OrdinalIgnoreCase))property.WriteTo(writer);writer.WriteEndObject();}
            return Encoding.UTF8.GetString(stream.ToArray());
        }
        return MobileRootWeaponSupplyContract.Digest(WithoutBookkeepingRevision(state.AdventurePlayers[id])+"|"+
            WithoutBookkeepingRevision(provenBeforeResources is null?state.MobileMetricRecords[id]:state.MobileMetricRecords[id] with{Resources=provenBeforeResources})+"|"+JsonSerializer.Serialize(new{Actor=state.Gameplay.Actors[id],
                Weapon=state.MobileTumoWeapons![id],Casts=state.MobileTumoCasts![id],Combat=state.MobileBladeRootCombats![id]},BusinessStore.Json));
    }

    // Only called around the actual ContinueMetric SourceReturned/0x5aaec4
    // step in BusinessServer.MobileMetric. Not a counter-insensitive comparator.
    private string? CaptureRootPublishedIdleAdvance(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before)
    {
        if(!TumoOwner(peer,out var actual,true)||!ReferenceEquals(actual,scope)||RootMedicineBusy(peer,scope)||before.State.Moving||
            _store.State.MobileMetricRecords[scope.Character].Resources!=StoredMobileMetricResources.From(before.Resources))return null;
        var queue=scope.Registry.InspectMetricQueue(runtime);
        return queue.PendingCount==0&&queue.RouteToken is null?RootPublishedSemanticFingerprint(_store.State,scope.Character):null;
    }
    private string? AdvanceRootPublishedIdleFingerprint(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,NewMobileMetricSnapshot before,NewMobileMetricSnapshot after,string? proof)
    {
        if(proof is null||before.State.Moving||after.State.Moving||before.State.Position!=after.State.Position||before.State.Facing!=after.State.Facing||RootMedicineBusy(peer,scope))return null;
        var a=before.Resources;var b=after.Resources;var queue=scope.Registry.InspectMetricQueue(runtime);
        // Do not ignore HP/MP regeneration, status or third resources. Four
        // internal counters may differ only during this actual source step.
        // Restore all before resources, then compare the entire serialized
        // state, including future fields, to the captured exact fingerprint.
        if(a.Hp!=b.Hp||a.MaxHp!=b.MaxHp||a.Mp!=b.Mp||a.MaxMp!=b.MaxMp||a.Third!=b.Third||a.MaxThird!=b.MaxThird||a.Word18B4!=b.Word18B4||
            queue.PendingCount!=0||queue.RouteToken is not null||_store.State.MobileMetricRecords[scope.Character].Resources!=StoredMobileMetricResources.From(b)||
            RootPublishedSemanticFingerprint(_store.State,scope.Character,StoredMobileMetricResources.From(a))!=proof)return null;
        return RootPublishedSemanticFingerprint(_store.State,scope.Character);
    }
}
