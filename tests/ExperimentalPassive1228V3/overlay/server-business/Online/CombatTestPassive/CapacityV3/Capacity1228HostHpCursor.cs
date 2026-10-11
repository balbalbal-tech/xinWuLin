using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.FactionTravel;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// Composes the unchanged source HP cursor for the sealed OPEN prefix, then joins
// the unique original return at its actual receipt ordinal. No combat arithmetic
// or RNG executor is copied here. A close has zero HP/business revision effect.
internal sealed record Capacity1228OpenProjection(PassiveState State,StoredPassive1228AuthorityWindow Window,IReadOnlyList<PassiveProposal> Proposals);
internal sealed class Capacity1228HostHpCursor:ICombatTestHpReplayCursor
{
    private readonly OnlineState snapshot;private readonly string snapshotSha;private readonly uint id;
    private readonly StoredCapacity1228HostOwner owner;private readonly StoredPassive1228HostSourceLedger source;
    private readonly Passive1228HostHpCursor prefix;private readonly AdventureMapCatalog maps;
    private readonly long prefixReceiptCount;private bool prefixFinished,returnPending,returned,ledgerComplete,combatValidationComplete;
    private Capacity1228HostIndependentFacts? independent;private readonly bool materializeOpen;private Capacity1228OpenProjection? openProjection;
    internal Capacity1228HostHpCursor(OnlineState snapshot,uint id,AdventureMapCatalog maps,bool materializeOpen=false)
    {
        this.snapshot=snapshot;this.id=id;this.maps=maps;this.materializeOpen=materializeOpen;snapshotSha=PreparedWholeTransition.Fingerprint(snapshot);
        owner=snapshot.Capacity1228World?.Owners.GetValueOrDefault(id)??throw new InvalidDataException("capacity_v3_cursor_owner");
        source=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Ledger;
        Need(!materializeOpen||owner.Source.Close is null&&owner.Source.ReturnTail is null&&owner.Source.LatestSession is null,"materialize_open_only");
        prefixReceiptCount=StoredCapacity1228HostModel.Last(source).Context.CombatReceiptCount;
        prefix=new(source,snapshot.CombatTestWorld!.Players[id],snapshot.AdventurePlayers[id],maps);
    }
    internal bool Matches(OnlineState current,uint character)=>ReferenceEquals(current,snapshot)&&id==character&&
        ReferenceEquals(snapshot.Capacity1228World?.Owners.GetValueOrDefault(id),owner)&&snapshotSha==PreparedWholeTransition.Fingerprint(snapshot);
    public int BeforeReceipt(long ordinal,int hp,int maxHp,int map)
    {
        Check();Need(!ledgerComplete&&!returnPending,"before_order");
        if(ordinal<=prefixReceiptCount)return prefix.BeforeReceipt(ordinal,hp,maxHp,map);
        hp=FinishPrefix(hp,maxHp,map);var tail=owner.Source.ReturnTail;
        Need(tail is not null&&!returned&&ordinal==prefixReceiptCount+1&&tail.ReceiptIndex==ordinal&&owner.Source.Close is not null,"unique_tail_receipt");
        var test=snapshot.CombatTestWorld!.Players[id];var receipt=test.Receipts[checked((int)ordinal-1)];
        var resolution=test.Combat?.Resolutions.SingleOrDefault(x=>x.Intent.OperationId==receipt.OperationId);
        Need(receipt.Action=="travel-return"&&receipt.OperationId==tail.OperationId&&receipt.IntentSha256==tail.IntentSha256&&
            receipt.ActorRevision==tail.After.Context.ActorRevision&&receipt.PlayerRevision==tail.After.Context.PlayerRevision&&
            receipt.TestRevision==tail.ReceiptIndex&&resolution is not null,"original_tail_receipt_join");
        ExactPayload(tail.ReceiptPayloadBase64,receipt);ExactPayload(tail.IntentPayloadBase64,resolution.Intent);ExactPayload(tail.ResolutionPayloadBase64,resolution);
        var q=resolution.Intent;
        Need(q.ExpectedActorRevision==tail.Before.Context.ActorRevision&&q.ExpectedPlayerRevision==tail.Before.Context.PlayerRevision&&
            q.ExpectedTestRevision==prefixReceiptCount&&q.Generation==owner.Generation&&q.TargetMap==100&&
            hp==tail.Before.Context.Hp&&maxHp==tail.Before.Context.MaxHp&&map==105&&tail.Before.Context.Map==map,"original_tail_cas_hp");
        returnPending=true;return hp;
    }
    public void AfterReceipt(long ordinal,int hp,int maxHp,int map)
    {
        Check();if(ordinal<=prefixReceiptCount){prefix.AfterReceipt(ordinal,hp,maxHp,map);return;}
        var tail=owner.Source.ReturnTail!;
        Need(returnPending&&!returned&&ordinal==tail.ReceiptIndex&&hp==tail.After.Context.Hp&&maxHp==tail.After.Context.MaxHp&&map==tail.After.Context.Map,"original_tail_result");
        returnPending=false;returned=true;
    }
    private int FinishPrefix(int hp,int maxHp,int map)
    {
        if(prefixFinished)return hp;
        int result=prefix.FinishHp(hp,maxHp,map);prefixFinished=true;
        var actual=StoredCapacity1228HostModel.Last(source);
        Need(result==actual.Context.Hp&&maxHp==actual.Context.MaxHp&&map==actual.Context.Map,"prefix_complete_hp");
        if(owner.Source.Close is{} close)Need(close.Before==actual&&close.After.Context==actual.Context,"close_no_hidden_business_effect");
        return result;
    }
    public int FinishHp(int hp,int maxHp,int map)
    {
        Check();Need(!returnPending&&!ledgerComplete,"finish_order");hp=FinishPrefix(hp,maxHp,map);
        Need(returned==(owner.Source.ReturnTail is not null),"tail_completely_consumed");return hp;
    }
    public void OriginalLedgerCompleted()
    {
        Check();Need(prefixFinished&&!returnPending&&!ledgerComplete,"original_completion_order");
        prefix.OriginalLedgerCompleted();var projection=prefix.ReadVerifiedProjection();
        if(materializeOpen)openProjection=new(projection.State,projection.Window,projection.Proposals);
        else
        {
            independent=new(snapshot,id,owner,source,projection.State,projection.Window,projection.Proposals,maps);
            independent.ValidateProjections();
        }
        ledgerComplete=true;
        // ReadFinal remains closed until the caller has also completed the outer
        // original combat header/template checks, after this callback returns.
    }
    internal void CombatValidationCompleted()
    {Check();Need(ledgerComplete&&!combatValidationComplete,"outer_combat_completion");combatValidationComplete=true;}
    internal Capacity1228HostVerifiedOwner ReadFinal()
    {Check();Need(combatValidationComplete&&independent is not null,"full_original_combat_not_completed");return independent.Result;}
    internal Capacity1228OpenProjection ReadOpenProjection()
    {Check();Need(combatValidationComplete&&materializeOpen&&openProjection is not null,"full_original_open_not_completed");return openProjection;}
    private void Check()=>Need(Matches(snapshot,id),"snapshot_changed_during_original_replay");
    private static void ExactPayload<T>(string base64,T value)
    {
        byte[] bytes=Convert.FromBase64String(base64);Need(Convert.ToBase64String(bytes)==base64&&
            bytes.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json)),"actual_original_payload_bytes");
    }
    private static void Need([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)]bool okay,string code)=>Capacity1228Continuation.Need(okay,"host_hp_"+code);
}
