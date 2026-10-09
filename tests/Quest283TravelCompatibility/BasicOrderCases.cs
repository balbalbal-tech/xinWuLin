using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    // Each route executes before either result is asserted: a red static result
    // must never short-circuit the independent real cold-store observation.
    private bool ObserveBasicCold(OnlineState state,string label,bool reject)
    {
        byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);string? staticCode=null,coldCode=null;
        try{BusinessStore.Validate(state);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException){staticCode=e.Message;}
        string dir=Path.Combine(temporary,"basic-order-cold-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
        string file=Path.Combine(dir,"business-world.json");File.WriteAllBytes(file,bytes);
        try{using var cold=new BusinessStore(dir,Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(204).ToHashSet(),Catalog());}
        catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException){coldCode=e.Message;}
        bool unchanged=File.ReadAllBytes(file).SequenceEqual(bytes)&&JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json).SequenceEqual(bytes);
        Console.WriteLine("BASIC_ORDER "+label+" static="+(staticCode??"ACCEPTED")+" cold="+(coldCode??"ACCEPTED")+" unchanged="+unchanged+" expect="+(reject?"REJECT":"ACCEPT"));
        bool valid=reject?staticCode is not null&&coldCode==staticCode:staticCode is null&&coldCode is null;
        return valid&&unchanged;
    }
    private async Task BasicOrderCases()
    {
        if(liveFixture is null||basicFixture is null)throw new InvalidOperationException("basic_order_requires_genuine_two_fixtures");
        List<(string Label,bool Ok)> results=[];
        foreach(bool promoted in new[]{true,false})
        {
            LoadCombatFixture(promoted?liveFixture:basicFixture);
            await using var f=New("basic-order-"+promoted);await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);
            var p=f.Host.Store.State.AdventurePlayers[id];Check((p.NoviceHunting!.Combat is not null)==promoted,"actual fixture promotion state");
            string prefixes=Hash(new{Skills=f.Host.Store.State.ActiveSkills,Growth=p.OrdinaryGrowth,Prefix=p.NoviceHunting.Combat?.PrefixPlayer,Owner=p.NoviceHunting.Combat?.PrefixOwner});
            await f.WalkNpc(w,"yesou");var accepted=await Quest(f,w,Quest283Action.Accept);Check(accepted.Result.Accepted,"real basic-order accept "+accepted.Result.Code);
            string prefixAfterAccept=Hash(new{Skills=f.Host.Store.State.ActiveSkills,Growth=p.OrdinaryGrowth,Prefix=p.NoviceHunting.Combat?.PrefixPlayer,Owner=p.NoviceHunting.Combat?.PrefixOwner});
            Check(prefixes==prefixAfterAccept,"accept preserves captured skill/growth prefixes");
            var hunt=(await w.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;
            var target=hunt.Targets.First(t=>t.Hp==50);await f.Walk(w,target.Position);
            if(promoted)
            {
                var staged=Copy(f.Host.Store.State);string before=Hash(staged);long backwards=p.Quest283!.Acceptance.Data.UnixMs-1;
                Check(backwards>=p.NoviceHunting.Combat!.Receipts.Last().UnixMs&&backwards>=p.NoviceHunting.NextAttackUnixMs,"clock probe isolates only latest quest fence");
                string? code=null;try{LiveRabbitPolicy.StageBasicDamage(staged,id,target.TargetId,backwards);}catch(InvalidDataException e){code=e.Message;}
                bool ok=code=="live_rabbit_stage_time"&&Hash(staged)==before;
                Console.WriteLine("BASIC_STAGE backward-quest-clock="+(code??"ACCEPTED")+" unchanged="+(Hash(staged)==before));
                results.Add(("staging-rejects-clock-before-quest-without-mutation",ok));
            }
            f.Clock.Advance(700);
            hunt=(await w.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;target=hunt.Targets.Single(t=>t.TargetId==target.TargetId);
            var hit=(await w.Call(NoviceHuntingOp.Attack,new NoviceHuntingAttackRequest{Session=hunt.Session,ExpectedRevision=hunt.Revision,TargetId=target.TargetId,TargetGeneration=target.Generation})).Json<NoviceHuntingReply>();
            Check(hit.Accepted&&hit.Saved,"real nonlethal pure basic "+hit.Code);
            Check(p.NoviceHunting.Rabbits.Single(t=>t.Id==target.TargetId).Hp>0,"nonlethal step isolates ordering from EXP event");
            var immediate=Copy(f.Host.Store.State);long basicMs=promoted?p.NoviceHunting.Combat!.Receipts.Last().UnixMs:p.NoviceHunting.Hits.Last().UnixMs;
            results.Add(("genuine-accept-then-basic-"+promoted,ObserveBasicCold(Copy(immediate),"genuine-accept-then-basic-"+promoted,false)));
            var time=Copy(immediate);var tq=time.AdventurePlayers[id].Quest283!;tq.Acceptance=Quest283Policy.Receipt(tq.Acceptance.Data with{UnixMs=basicMs+1});
            results.Add(("later-basic-time-inversion-"+promoted,ObserveBasicCold(time,"later-basic-time-inversion-"+promoted,true)));
            var equal=Copy(immediate);var eq=equal.AdventurePlayers[id].Quest283!;eq.Acceptance=Quest283Policy.Receipt(eq.Acceptance.Data with{UnixMs=basicMs});
            results.Add(("same-ms-distinct-steps-"+promoted,ObserveBasicCold(equal,"same-ms-distinct-steps-"+promoted,false)));
            if(promoted)
            {
                var basic=p.NoviceHunting.Combat!.Receipts.Last();Check(basic.Source is null&&basic.Death is null,"pure basic receipt without source or death");
                await f.WalkNpc(w,"sect-guide");var spaced=Copy(f.Host.Store.State);var current=spaced.AdventurePlayers[id];
                Check(current.Revision>basic.Revisions.PlayerAfter+1&&spaced.Gameplay.Actors[id].Revision>basic.Revisions.ActorAfter+1,"real movement creates unoccupied revision headroom");
                foreach(bool actorAxis in new[]{true,false})
                {
                    var mixed=Copy(spaced);var q=mixed.AdventurePlayers[id].Quest283!;var d=q.Acceptance.Data;
                    if(actorAxis)d=d with{Request=d.Request with{ExpectedActorRevision=basic.Revisions.ActorAfter},ActorRevision=basic.Revisions.ActorAfter+1};
                    else d=d with{Request=d.Request with{ExpectedPlayerRevision=basic.Revisions.PlayerAfter},PlayerRevision=basic.Revisions.PlayerAfter+1};
                    q.Acceptance=Quest283Policy.Receipt(d);
                    string label="basic-dual-revision-inversion-"+(actorAxis?"actor":"player");results.Add((label,ObserveBasicCold(mixed,label,true)));
                }
                Check(Hash(new{Prefix=p.NoviceHunting.Combat.PrefixPlayer,Actor=p.NoviceHunting.Combat.PrefixActor,Owner=p.NoviceHunting.Combat.PrefixOwner})==
                    Hash(new{Prefix=immediate.AdventurePlayers[id].NoviceHunting!.Combat!.PrefixPlayer,Actor=immediate.AdventurePlayers[id].NoviceHunting!.Combat!.PrefixActor,Owner=immediate.AdventurePlayers[id].NoviceHunting!.Combat!.PrefixOwner}),"later movement and cold probes preserve all promotion prefixes");
            }
        }
        foreach(var result in results)Console.WriteLine("BASIC_EXPECTATION "+result.Label+"="+result.Ok);
        // Aggregate only after every static/cold route and both real fixture paths.
        Check(results.All(x=>x.Ok),"basic chronology independent static and cold routes: "+string.Join(',',results.Where(x=>!x.Ok).Select(x=>x.Label)));
    }
}
