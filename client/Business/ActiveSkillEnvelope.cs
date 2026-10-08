using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual;
namespace Jianxia2.Client.Business;

// NEW strict finite wire boundary. Never supplies gameplay values or guesses missing fields.
internal static class ActiveSkillEnvelope
{
    private static bool Text(string? value,int max=256)=>value is not null && value.Length<=max;
    private static bool Vector(JsonElement x)=>AdventureEnvelope.Object(x,"x","y","z") && x.EnumerateObject().All(p=>p.Value.TryGetSingle(out float f)&&float.IsFinite(f));
    private static bool EventShape(JsonElement e)=>AdventureEnvelope.Object(e,"eventId","castId","kind","rootSkillId","stageSkillId","skillLevel","sourcePresentationId","casterId","casterGeneration","targetId","targetGeneration","revision","lifecycle","serverTimeMs","damage","hpBefore","hpAfter","gasBefore","gasAfter","fetterCount","stateFlags","fetterDeadlineMs","compatibilityPolicy","impactId","stageSlot","terminalReason");
    private static bool EventsShape(JsonElement x)=>x.ValueKind==JsonValueKind.Array&&x.GetArrayLength()<=128&&x.EnumerateArray().All(EventShape);
    internal static bool StateShape(JsonElement s)
    {
        if(!AdventureEnvelope.Object(s,"version","requestId","movementSession","positionRevision","characterId","generation","revision","playerRevision","enabled","isolatedQaProfile","saved","code","compatibilityPolicy","provenance","hp","maxHp","gas","maxGas","skillId","skillLevel","casterPosition","nextCastSequence","cooldownUntilMs","serverTimeMs","pendingCastId","pendingImpactAtMs","lastEventId","target","events")||!Vector(s.GetProperty("casterPosition"))||!EventsShape(s.GetProperty("events")))return false;
        var t=s.GetProperty("target");return t.ValueKind==JsonValueKind.Null || AdventureEnvelope.Object(t,"entityId","generation","revision","modelResource","hp","maxHp","lifecycle","position","fetterCount","stateFlags","fetterDeadlineMs")&&Vector(t.GetProperty("position"));
    }
    internal static bool Ordinary(ActiveSkillState s)=>s.Enabled&&!s.IsolatedQaProfile&&s.SkillId==35&&s.SkillLevel==1&&s.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract&&s.MovementSession.Length==OrdinaryCombatContract.MovementSessionHexLength&&s.MovementSession.All(Uri.IsHexDigit)&&s.PositionRevision>=0;
    internal static bool Whole(string policy)=>policy is ActiveSkillVisualAdapter.WholeContract or ActiveSkillVisualAdapter.OrdinaryContract;
    private static bool Metadata(ActiveSkillEvent e)
    {
        if(!Text(e.ImpactId,160)||!Text(e.TerminalReason,128))return false;
        if(!Whole(e.CompatibilityPolicy))return e.CompatibilityPolicy==ActiveSkillVisualAdapter.Contract&&e.StageSkillId==35&&e.SkillLevel==1&&e.SourcePresentationId==11069&&e.ImpactId==""&&e.StageSlot==0&&e.TerminalReason=="";
        if(e.SkillLevel is <1 or >7||e.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract&&e.SkillLevel!=1)return false;
        if(e.Kind is "Cast" or "Completed" or "Interrupted")
            return e.StageSkillId==35&&e.SourcePresentationId==11069&&e.StageSlot==0&&e.ImpactId==""&&(e.Kind=="Cast"?e.TerminalReason=="":e.TerminalReason is "resolved" or "target_dead" or "child_target_rejected" or "movement" or "logout" or "owner_dead" or "owner_changed" or "map_changed" or "target_despawned" or "target_changed" or "external_target_death" or "explicit_interrupt");
        if(e.StageSkillId==35 ? e.SourcePresentationId!=11069||e.StageSlot is <0 or >2 : e.StageSkillId is not(177 or 178)||e.SourcePresentationId!=0||e.StageSlot!=3)return false;
        if(e.Kind is "StageDispatched" or "StageRejected")
            return (e.StageSkillId is 177 or 178)&&(e.Kind=="StageRejected"?e.TerminalReason=="child_target_rejected":e.TerminalReason=="")&&e.ImpactId==$"{e.CastId}:3";
        if(e.TerminalReason!="")return false;
        return e.StageSlot>0&&e.ImpactId==$"{e.CastId}:{e.StageSlot}";
    }
    internal static bool Valid(ActiveSkillEvent e)=>e is not null&&e.EventId>0&&Text(e.CastId,128)&&e.CastId.Length>0&&e.RootSkillId==35&&Metadata(e)&&
        e.CasterId>0&&e.CasterGeneration>0&&e.TargetId is >0 and <=uint.MaxValue&&e.TargetGeneration>0&&e.Revision>0&&e.ServerTimeMs>=0&&
        e.Damage>=0&&e.HpBefore>=0&&e.HpBefore<=(Whole(e.CompatibilityPolicy)?10000:120)&&e.HpAfter>=0&&e.HpAfter<=e.HpBefore&&e.GasBefore is >=0 and <=10&&e.GasAfter>=0&&e.GasAfter<=e.GasBefore&&
        e.FetterCount>=0&&e.FetterCount<=(Whole(e.CompatibilityPolicy)?96:32)&&e.StateFlags is 0 or 2&&e.FetterDeadlineMs>=0&&
        (e.Kind switch {
            "Cast"=>e.Lifecycle=="casting"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "Damage" or "Hurt"=>e.Damage>0&&e.Damage<=e.HpBefore&&e.HpBefore>0&&e.HpAfter==e.HpBefore-e.Damage&&e.Lifecycle==(e.HpAfter==0?"hp-zero":"alive"),
            "Death"=>e.Lifecycle=="dead"&&e.Damage==0&&e.HpBefore==0&&e.HpAfter==0,
            "Miss"=>e.Lifecycle=="alive"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "Interrupted"=>e.Lifecycle=="interrupted"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "Completed"=>Whole(e.CompatibilityPolicy)&&e.Lifecycle=="completed"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "StageDispatched" or "StageRejected"=>Whole(e.CompatibilityPolicy)&&e.Lifecycle=="alive"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "FetterApplied" or "FetterExpired"=>(e.Lifecycle is "alive" or "dead"||Whole(e.CompatibilityPolicy)&&e.Lifecycle=="despawned")&&e.Damage==0&&e.HpBefore==e.HpAfter,
            _=>false});
    internal static bool Valid(ActiveSkillState s)
    {
        if(s.Version!=1||!Text(s.MovementSession,64)||s.PositionRevision<0||!Text(s.RequestId,128)||s.CharacterId==0||s.Generation<=0||s.Revision<0||s.PlayerRevision<0||!Text(s.Code)||!Text(s.Provenance,2048)||!Text(s.CompatibilityPolicy)||
            s.Hp<0||s.MaxHp<s.Hp||s.Gas is <0||s.MaxGas is <0||s.Gas>s.MaxGas||!s.CasterPosition.IsFinite||s.NextCastSequence<0||s.CooldownUntilMs<0||s.ServerTimeMs<0||
            !Text(s.PendingCastId,128)||s.PendingImpactAtMs<0||s.LastEventId<0||s.Events is null||s.Events.Count>128)return false;
        if(!s.Enabled)return !s.IsolatedQaProfile&&s.Target is null&&s.CompatibilityPolicy==""&&s.Events.Count==0&&s.LastEventId==0&&s.PendingCastId==""&&s.PendingImpactAtMs==0;
        if(s.IsolatedQaProfile&&s.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract)return false;
        if(s.NextCastSequence<=0||(!s.IsolatedQaProfile&&!Ordinary(s))||s.Revision<=0||s.PlayerRevision<=0||s.MaxHp<=0||s.Gas is null or >10||s.MaxGas!=10||s.SkillId!=35||(Whole(s.CompatibilityPolicy)?s.SkillLevel is <1 or >7:s.SkillLevel!=1||s.CompatibilityPolicy!=ActiveSkillVisualAdapter.Contract)||s.Target is not{} t)return false;
        if(t.EntityId is <=0 or >uint.MaxValue||t.Generation<=0||t.Revision<=0||t.ModelResource!=10001||t.Hp<0||(Whole(s.CompatibilityPolicy)?t.MaxHp is <1 or >10000:t.MaxHp!=120)||t.Hp>t.MaxHp||(t.Lifecycle!=(t.Hp==0?"dead":"alive")&&!(Whole(s.CompatibilityPolicy)&&t.Lifecycle=="despawned"))||!t.Position.IsFinite||(t.FetterCount<0||t.FetterCount>(Whole(s.CompatibilityPolicy)?96:32))||t.StateFlags is not(0 or 2)||t.FetterDeadlineMs<0)return false;
        long previous=0;
        foreach(var e in s.Events)
        {
            if(!Valid(e)||e.CompatibilityPolicy!=s.CompatibilityPolicy||(!Whole(s.CompatibilityPolicy)&&e.SkillLevel!=s.SkillLevel)||e.HpBefore>t.MaxHp||e.EventId<=previous||e.EventId>s.LastEventId||e.Revision>s.Revision||e.CasterId!=s.CharacterId||e.CasterGeneration!=s.Generation||e.TargetId!=t.EntityId||e.TargetGeneration!=t.Generation)return false;
            previous=e.EventId;
        }
        if((s.PendingCastId.Length==0)!=(s.PendingImpactAtMs==0))return false;
        if(s.PendingCastId.Length>0)
        {
            var pending=s.Events.Where(e=>e.CastId==s.PendingCastId).ToArray();
            var starts=pending.Where(e=>e.Kind=="Cast").ToArray();
            if(t.Lifecycle!="alive"||s.NextCastSequence<=1||s.PendingCastId!=$"35-{s.CharacterId}-{s.Generation}-{s.NextCastSequence-1}"||starts.Length!=1||
                starts[0].GasAfter!=s.Gas||s.PendingImpactAtMs<=starts[0].ServerTimeMs)return false;
            if(Whole(s.CompatibilityPolicy))
            {
                if(pending.Any(e=>e.Kind is "Completed" or "Interrupted" or "StageRejected" or "Death"))return false;
                var receipts=new ActiveSkillEventReceipts();
                if(!receipts.SeedPending(s))return false;
            }
            else if(pending.Length!=1||starts[0].HpBefore!=t.Hp||starts[0].HpAfter!=t.Hp||s.PendingImpactAtMs<400||starts[0].ServerTimeMs!=s.PendingImpactAtMs-400)return false;
        }
        if(Whole(s.CompatibilityPolicy)&&s.Events.GroupBy(e=>e.CastId).Any(g=>g.Count(e=>e.Kind=="Cast")>1||g.Count(e=>e.Kind=="Completed")>1))return false;
        return true;
    }
    internal static bool Follows(ActiveSkillState current,ActiveSkillState? previous,uint character,int generation)
    {
        if(!Valid(current)||current.CharacterId!=character||current.Generation!=generation)return false;
        if(previous is null)return true;
        if(current.IsolatedQaProfile!=previous.IsolatedQaProfile||current.MovementSession!=previous.MovementSession||current.PositionRevision<previous.PositionRevision)return false;
        if(current.Revision<previous.Revision||current.PlayerRevision<previous.PlayerRevision||current.LastEventId<previous.LastEventId||current.ServerTimeMs<previous.ServerTimeMs||current.CooldownUntilMs<previous.CooldownUntilMs)return false;
        if(current.Target is{} t&&previous.Target is{} old&&(t.EntityId!=old.EntityId||t.Generation!=old.Generation||t.Revision<old.Revision||t.Hp>old.Hp))return false;
        if(current.Revision==previous.Revision&&(current.LastEventId!=previous.LastEventId||current.PendingCastId!=previous.PendingCastId||current.NextCastSequence!=previous.NextCastSequence||current.Target!=previous.Target||current.Gas!=previous.Gas||current.PendingImpactAtMs!=previous.PendingImpactAtMs||current.CooldownUntilMs!=previous.CooldownUntilMs||current.SkillLevel!=previous.SkillLevel||current.CompatibilityPolicy!=previous.CompatibilityPolicy))return false;
        return true;
    }
    internal static bool TryRead(Packet packet,out ActiveSkillState? state,out ActiveSkillReply? reply)
    {
        state=null;reply=null;
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload);var root=doc.RootElement;
            if(packet.Opcode==ActiveSkillOp.Reply)
            {
                if(!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","accepted","saved","wasReplay","code","state","events")||!EventsShape(root.GetProperty("events")))return false;
                var js=root.GetProperty("state");if(js.ValueKind!=JsonValueKind.Null&&!StateShape(js))return false;
                var r=packet.Json<ActiveSkillReply>();
                if(r.Version!=1||!Text(r.RequestId,128)||r.RequestId.Length==0||r.RequestOpcode!=ActiveSkillOp.Cast||!Text(r.Code)||r.Events is null||r.Events.Any(e=>!Valid(e))||r.Events.Select(e=>e.EventId).Distinct().Count()!=r.Events.Count||r.Accepted&&r.State is null||r.State is{} s&&(!Valid(s)||s.RequestId!=""))return false;
                state=r.State;reply=r;return true;
            }
            if(packet.Opcode is not(ActiveSkillOp.State or ActiveSkillOp.Changed)||!StateShape(root))return false;
            var parsed=packet.Json<ActiveSkillState>();if(!Valid(parsed))return false;state=parsed;return true;
        }
        catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
}
