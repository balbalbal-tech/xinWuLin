using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;

if(args.Length!=1)throw new ArgumentException("usage: AtomicWholeTransition.Tests FRESH_REPORT.json");
string report=Path.GetFullPath(args[0]);if(File.Exists(report))throw new InvalidOperationException("fresh report required");
string temp=Path.Combine(Path.GetTempPath(),"atomic-whole-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
int assertions=0,cases=0;var scenarios=new List<string>();
void Check(bool value,string label){assertions++;if(!value)throw new InvalidOperationException("FAIL "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception ex)when(ex is InvalidOperationException or InvalidDataException or ArgumentException){rejected=true;}Check(rejected,label);}
string Dir()=>Path.Combine(temp,(++cases).ToString());
string Canonical(OnlineState s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
try
{
    // Real original C# TickWhole executes in LegacyWholeTick. Both sides use
    // unchanged production LuohanSource/selection and full store validators.
    foreach(int level in Enumerable.Range(1,7))foreach(uint seed in new uint[]{0,1,10,49,99,65535})
    foreach(var profile in new LuohanQaProfile[]{new(),new(){SubAdd105=100},new(){SubAdd105=100,Admit178=false},new(){TargetMaxHp=1},new(){Dodge=10000}})
    {
        using var f=new ProposalFixture(Dir(),level,profile,seed);Check(f.Cast().Accepted,"differential admission");
        var oracle=ProposalFixture.Copy(f.State);var legacy=new LegacyWholeTick(oracle);
        var times=f.Owner.Whole!.Casts.Single().Slots.Select(s=>s.DueMs).ToList();
        times.AddRange(times.Select(x=>x+profile.Clock.FetterMs).ToArray());
        foreach(long at in times.Distinct().Order())
        {
            var before=f.Bytes();var disk=File.ReadAllBytes(f.File);var oldOwner=f.Owner;var oldWorld=f.State.ActiveSkillWorld;
            var p=f.Service.PrepareNextWholeTransition(f.Id,at);bool changed=legacy.Advance(f.Id,at);
            Check(before.SequenceEqual(f.Bytes())&&disk.SequenceEqual(File.ReadAllBytes(f.File)),"prepare never mutates live or disk");
            Check((p is not null)==changed,"same single-due transition availability");
            if(p is null)continue;
            Check(Canonical(p.CopySnapshot())==Canonical(oracle),"full-state exact legacy differential");
            var copy=p.CopySnapshot();copy.ActiveSkills[f.Id].Target.Hp=0;copy.ActiveSkills[f.Id].Whole!.ProbabilitySeed=42;
            Check(Canonical(p.CopySnapshot())==Canonical(oracle),"returned copy cannot alter sealed proposal");
            var result=f.Service.ApplyWholeTransition(f.Store,p);Check(result.Applied&&result.Saved,"durable apply");
            Check(Canonical(f.State)==Canonical(oracle)&&f.Bytes().SequenceEqual(File.ReadAllBytes(f.File)),"legacy-equivalent bytes durable before visibility");
            Check(!ReferenceEquals(oldOwner,f.Owner)&&!ReferenceEquals(oldWorld,f.State.ActiveSkillWorld),"active graphs replaced without aliases");
            Check(f.Service.ApplyWholeTransition(f.Store,p).Code=="whole_proposal_already_applied","double apply rejected");
            BusinessStore.Validate(f.State);
        }
    }
    scenarios.Add("210 source-engine fixtures, all7 levels, hit/miss/lethal,177/178/rejection, independent RNG traces, exact full-state differential at normal due times");

    using(var f=new ProposalFixture(Dir(),7,new(){SubAdd105=100}))
    {
        Check(f.Cast().Accepted,"overdue accepted");var oracle=ProposalFixture.Copy(f.State);long late=f.Owner.Whole!.Casts[0].Slots[^1].DueMs+500;
        new LegacyWholeTick(oracle).Advance(f.Id,late);int count=0;long ownerRevision=f.Owner.Revision,worldRevision=f.State.ActiveSkillWorld!.Revision;
        while(f.Service.PrepareNextWholeTransition(f.Id,late) is{} p)
        {
            Check(p.Events.Where(e=>e.StageSlot>0).Select(e=>e.StageSlot).Distinct().Count()==1,"overdue proposal contains one source slot");
            Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"separate overdue durable transition");count++;
            Check(f.Owner.Revision==ownerRevision+count&&f.State.ActiveSkillWorld!.Revision==worldRevision+count,"one revision per overdue transition");
            Check(f.Bytes().SequenceEqual(File.ReadAllBytes(f.File)),"every overdue intermediate snapshot durable");
        }
        Check(count==3,"level7 drains three transitions");
        // Per-transition revisions intentionally differ from the frozen batched
        // scheduler; all source/trace/HP/time/terminal fields remain identical.
        var normalized=ProposalFixture.Copy(f.State);normalized.ActiveSkills[f.Id].Revision=oracle.ActiveSkills[f.Id].Revision;
        normalized.ActiveSkills[f.Id].Target.Revision=oracle.ActiveSkills[f.Id].Target.Revision;normalized.ActiveSkillWorld!.Revision=oracle.ActiveSkillWorld!.Revision;
        var expectedEvents=oracle.ActiveSkills[f.Id].Events.ToDictionary(e=>e.EventId);
        normalized.ActiveSkills[f.Id].Events=normalized.ActiveSkills[f.Id].Events.Select(e=>e with{Revision=expectedEvents[e.EventId].Revision}).ToList();
        foreach(var cast in normalized.ActiveSkills[f.Id].Whole!.Casts)cast.Events=cast.Events.Select(e=>e with{Revision=expectedEvents[e.EventId].Revision}).ToList();
        Check(Canonical(normalized)==Canonical(oracle),"overdue source results exactly equal after explicit revision normalization");
    }
    scenarios.Add("overdue three-slot drains as three durable active/world revisions; legacy batch normalization limited to documented revision fields");

    using(var f=new ProposalFixture(Dir(),1,new(){SubAdd105=100}))
    {
        var intent=f.Intent();Check(f.Service.Cast(f.Id,intent).Accepted,"fault admission");long root=f.Owner.Whole!.Casts[0].Slots[0].DueMs;
        var p=f.Service.PrepareNextWholeTransition(f.Id,root)!;var before=f.Bytes();var disk=File.ReadAllBytes(f.File);var owner=f.Owner;var player=f.State.AdventurePlayers[f.Id];var actor=f.State.Gameplay.Actors[f.Id];
        f.Store.BeforeReplace=()=>throw new IOException("injected before replace");
        var failed=f.Service.ApplyWholeTransition(f.Store,p);
        Check(!failed.Applied&&!failed.Saved&&!f.Service.Snapshot(f.Id).Saved,"failed view is unsaved");
        Check(before.SequenceEqual(f.Bytes())&&disk.SequenceEqual(File.ReadAllBytes(f.File))&&ReferenceEquals(owner,f.Owner),"failed save leaves both RNG slots effects HP events and graph unchanged");
        Check(!f.Service.Checkpoint()&&f.Service.Tick().Count==0,"legacy checkpoint and tick cannot advance failed proposal");
        Check(f.Service.TakeWholeMutationNotices().Count==0,"no speculative notification");Reject(f.Store.Save,"all producer writes fenced");
        Reject(()=>f.Service.PrepareNextWholeTransition(f.Id,root+1000),"cannot prepare another roll while retry pending");
        Check(f.Service.Cast(f.Id,intent).WasReplay&&before.SequenceEqual(f.Bytes()),"same accepted intent replays without additional debit");
        f.Store.BeforeReplace=null;Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"exact proposal retry succeeds");
        Check(ReferenceEquals(player,f.State.AdventurePlayers[f.Id])&&ReferenceEquals(actor,f.State.Gameplay.Actors[f.Id]),"player actor references retained");
        Check(f.Service.TakeWholeMutationNotices().SetEquals(new[]{f.Id})&&f.Service.TakeWholeMutationNotices().Count==0,"only successful publication notifies once");
        Check(f.Service.Cast(f.Id,intent).WasReplay&&f.State.AdventurePlayers[f.Id].CombatResources!.Gas==9,"durable replay preserves root gas");
        long child=f.Owner.Whole!.Casts[0].Slots[^1].DueMs;var second=f.Service.PrepareNextWholeTransition(f.Id,child)!;
        Check(second.CopySnapshot().ActiveSkills[f.Id].Whole!.ByteSeed!=f.Owner.Whole.ByteSeed,"child stages independent byte stream");
        before=f.Bytes();f.Store.BeforeReplace=()=>throw new UnauthorizedAccessException("injected child replace");
        Check(!f.Service.ApplyWholeTransition(f.Store,second).Applied&&before.SequenceEqual(f.Bytes()),"child failure retains BOTH live seeds");
        f.Store.BeforeReplace=null;Check(f.Service.ApplyWholeTransition(f.Store,second).Applied,"child exact retry");
    }
    scenarios.Add("actual file writes with injected pre-replace IO/access exceptions, exact retry, old graph visibility, Saved=false, replay, notices, global write fence and reference retention");

    using(var f=new ProposalFixture(Dir()))
    {
        Check(f.Cast().Accepted,"stale admission");long at=f.Owner.Whole!.Casts[0].Slots[0].DueMs;var p=f.Service.PrepareNextWholeTransition(f.Id,at)!;
        f.State.AdventurePlayers[f.Id].Experience++;f.Store.Save();var before=f.Bytes();
        Check(f.Service.ApplyWholeTransition(f.Store,p).Code=="whole_proposal_stale"&&before.SequenceEqual(f.Bytes()),"unrelated canonical change invalidates full fingerprint");
        var fresh=f.Service.PrepareNextWholeTransition(f.Id,at)!;
        f.Store.BeforeReplace=()=>f.State.AdventurePlayers[f.Id].Experience++;
        Check(!f.Service.ApplyWholeTransition(f.Store,fresh).Applied,"recheck fingerprint after pre-replace hook");
    }
    using(var f=new ProposalFixture(Dir()))
    {
        Check(f.Cast().Accepted,"logout failure admission");var p=f.Service.PrepareNextWholeTransition(f.Id,f.Owner.Whole!.Casts[0].Slots[0].DueMs)!;
        f.Store.BeforeReplace=()=>throw new IOException("injected");Check(!f.Service.ApplyWholeTransition(f.Store,p).Applied,"hold private failed impact");
        f.Service.InterruptWhole(f.Id,"logout");f.Store.BeforeReplace=null;
        Check(f.Service.ApplyWholeTransition(f.Store,p).Code=="whole_proposal_stale"&&f.Owner.Target.Hp==f.Owner.Target.MaxHp,"logout invalidates private damage instead of resurrecting session");
        Check(f.State.AdventurePlayers[f.Id].CombatResources!.Gas==9&&!f.Service.Checkpoint(),"gas accepted, stale proposal remains fail closed pending cold recovery");
    }
    scenarios.Add("full-state stale/reentrant before-replace fingerprints; logout cancels live pending cast and stale damage retry fails closed (cancellation supersession intentionally unimplemented)");

    string cold=Dir();uint coldId;byte[] committed;
    using(var f=new ProposalFixture(cold))
    {
        coldId=f.Id;Check(f.Cast().Accepted,"post-replace admission");var p=f.Service.PrepareNextWholeTransition(f.Id,f.Owner.Whole!.Casts[0].Slots[0].DueMs)!;
        var before=f.Bytes();committed=PreparedWholeTransition.Serialize(p.CopySnapshot());
        f.Store.AfterWholeTransitionReplace=()=>throw new IOException("injected process loss after replace");
        var failed=f.Service.ApplyWholeTransition(f.Store,p);
        Check(failed.Code=="whole_proposal_commit_faulted"&&f.Service.WholeProposalFaulted&&f.Store.WholeTransitionUnpublished,"post-replace latch");
        Check(before.SequenceEqual(f.Bytes())&&committed.SequenceEqual(File.ReadAllBytes(f.File)),"durable impact complete while live graph remains old");
        Reject(f.Store.Save,"post-replace all writer guard");Check(!f.Service.Checkpoint()&&!f.Service.ApplyWholeTransition(f.Store,p).Applied,"cannot overwrite or double apply unpublished durable state");
    }
    using(var store=new BusinessStore(cold))
    {
        Check(committed.SequenceEqual(PreparedWholeTransition.Serialize(store.State)),"cold load complete committed result");
        var service=new ActiveSkillService(store.State,store.Save,new ProposalClock(),null);service.InterruptWhole(coldId,"logout");
        Check(store.State.AdventurePlayers[coldId].CombatResources!.Gas==9&&store.State.ActiveSkills[coldId].Whole!.Casts[0].Slots[^1].Status=="cancelled","cold cancel preserves accepted gas and saved root");
        BusinessStore.Validate(store.State);
    }
    scenarios.Add("actual replace-before-publication injected exception latch; same-process store reopen plus explicit QA cancellation preserve committed impact and gas");

    using(var f=new ProposalFixture(Dir()))
    {
        f.Store.BeforeReplace=()=>throw new IOException("root admission");Check(f.Cast().Accepted&&!f.Service.IsSaved,"unsaved accepted root");
        Reject(()=>f.Service.PrepareNextWholeTransition(f.Id,999999),"unsaved accepted root cannot prepare impact");
        Check(f.State.AdventurePlayers[f.Id].CombatResources!.Gas==9&&f.Owner.Whole!.ProbabilitySeed==1,"accepted gas remains single debit without draw");
        f.Store.BeforeReplace=null;Check(f.Service.Checkpoint(),"accepted root checkpoint recovery unchanged");
        Check(f.Service.PrepareNextWholeTransition(f.Id,9999) is null,"backward clock before due returns no proposal");
        f.Service.InterruptWhole(f.Id,"explicit_interrupt");BusinessStore.Validate(f.State);
        Check(f.Owner.Whole!.Casts[0].CompletedMs>=f.Owner.Whole.Casts[0].AcceptedMs,"clock cancellation remains monotonic");
    }
    scenarios.Add("accepted-unsaved root preserved, preparation blocked, checkpoint recovery and backward wall-clock no offline impact");
    foreach(int level in Enumerable.Range(1,7))
    {
        using var f=new ProposalFixture(Dir(),level,new(){SubAdd105=100});Check(f.Cast().Accepted,"default legacy accepted");
        var oracle=ProposalFixture.Copy(f.State);var old=new LegacyWholeTick(oracle);
        f.Clock.Ms=f.Owner.Whole!.Casts[0].Slots[^1].DueMs+100;
        Check(f.Service.Tick().SetEquals(new[]{f.Id})&&old.Advance(f.Id,f.Clock.Ms),"default batched tick advances");
        Check(Canonical(f.State)==Canonical(oracle),"unchanged default Tick is byte-exact frozen old path even overdue");
        f.Clock.Ms+=3000;bool expected=old.Advance(f.Id,f.Clock.Ms);
        Check((f.Service.Tick().Count!=0)==expected&&Canonical(f.State)==Canonical(oracle),"default expiry exact frozen old path");
    }
    scenarios.Add("existing production Tick batch and expiry remain byte-exact to frozen legacy across all7 levels");
    using(var f=new ProposalFixture(Dir()))
    {
        Check(f.Cast().Accepted,"movement invalidation admission");long at=f.Owner.Whole!.Casts[0].Slots[0].DueMs;
        var prepared=f.Service.PrepareNextWholeTransition(f.Id,at)!;
        var player=f.State.AdventurePlayers[f.Id];var actor=f.State.Gameplay.Actors[f.Id];
        player.Position=player.Position with{XQ16=player.Position.XQ16+AdventurePosition.Scale};actor.X=player.Position.ScriptX;actor.Y=player.Position.ScriptY;
        player.Revision++;actor.Revision++;f.Store.Save();
        Check(f.Service.ApplyWholeTransition(f.Store,prepared).Code=="whole_proposal_stale","movement rejects old prepared impact");
        var cancel=f.Service.PrepareNextWholeTransition(f.Id,at)!;
        Check(cancel.Events.Select(e=>e.Kind).SequenceEqual(new[]{"Interrupted","Completed"}),"new proposal stages movement cancellation");
        Check(f.Service.ApplyWholeTransition(f.Store,cancel).Applied&&f.Owner.Whole!.Casts[0].TerminalReason=="movement","cancellation can commit when no prior private write failure");
        Check(f.Owner.Target.Hp==f.Owner.Target.MaxHp&&f.State.AdventurePlayers[f.Id].CombatResources!.Gas==9&&f.Owner.Whole!.ProbabilitySeed==1,"movement cancellation has no refund damage or reroll");
    }
    using(var a=new ProposalFixture(Dir()))using(var b=new ProposalFixture(Dir()))
    {
        Check(a.Cast().Accepted&&b.Cast().Accepted,"foreign proposals admission");var p=a.Service.PrepareNextWholeTransition(a.Id,a.Owner.Whole!.Casts[0].Slots[0].DueMs)!;
        var before=b.Bytes();Check(b.Service.ApplyWholeTransition(b.Store,p).Code=="whole_proposal_wrong_owner"&&before.SequenceEqual(b.Bytes()),"byte-identical other service cannot apply foreign proposal");
        Check(a.Service.ApplyWholeTransition(b.Store,p).Code=="whole_proposal_wrong_owner","wrong store rejected");
        a.Store.BeforeReplace=()=>Check(a.Service.ApplyWholeTransition(a.Store,p).Code=="whole_proposal_reentry","reentry cannot consume twice");
        Check(a.Service.ApplyWholeTransition(a.Store,p).Applied,"outer reentry-fenced apply succeeds");
    }
    scenarios.Add("movement invalidation and staged cancellation, wrong service/store, synchronous reentry fence");
    foreach(bool childAvailable in new[]{true,false})
    {
        using var f=new ProposalFixture(Dir(),1,new(){SubAdd105=100,Child178Available=childAvailable});Check(f.Cast().Accepted,"current-level admission");
        var root=f.Service.PrepareNextWholeTransition(f.Id,f.Owner.Whole!.Casts[0].Slots[0].DueMs)!;Check(f.Service.ApplyWholeTransition(f.Store,root).Applied,"current-level root");
        f.Owner.Learned[35]=new(35,2,2);f.State.Gameplay.Actors[f.Id].Level=15;f.Store.Save();
        var before=f.Bytes();var oracle=ProposalFixture.Copy(f.State);long at=f.Owner.Whole!.Casts[0].Slots[^1].DueMs;
        new LegacyWholeTick(oracle).Advance(f.Id,at);var child=f.Service.PrepareNextWholeTransition(f.Id,at)!;
        Check(before.SequenceEqual(f.Bytes())&&Canonical(child.CopySnapshot())==Canonical(oracle),"child dispatch current level and missing178 fallback exact");
        Check(f.Service.ApplyWholeTransition(f.Store,child).Applied&&f.Owner.Whole!.Casts[0].Slots[^1].DispatchLevel==2,"current level published once");
    }
    scenarios.Add("current child dispatch level and absent178 source object fallback remain exact");
    using(var f=new ProposalFixture(Dir(),1,new(){SubAdd105=100,Attack=1,Clock=new(){FetterMs=60000}}))
    {
        for(int n=0;n<2;n++)
        {
            f.Clock.Ms=Math.Max(f.Clock.Ms,f.Owner.CooldownUntilMs);Check(f.Cast().Accepted,"stacked expiry admission");
            long late=f.Owner.Whole!.Casts[^1].Slots[^1].DueMs;
            while(f.Service.PrepareNextWholeTransition(f.Id,late) is{} p)Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"stacked expiry source slot");
        }
        int effects=f.Owner.Target.FetterCount;Check(effects>=2,"two or more real source fetters exist");
        long at=f.Owner.Target.FetterDeadlineMs;int expired=0;
        while(f.Service.PrepareNextWholeTransition(f.Id,at) is{} p)
        {
            Check(p.Events.Count==1&&p.Events[0].Kind=="FetterExpired","one expiry per prepared transition");
            Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"expiry durable one at time");expired++;
        }
        Check(expired==effects&&f.Owner.Target.FetterCount==0&&f.Owner.Target.StateFlags==0&&f.Owner.Target.FetterDeadlineMs==0,"all source effects expire separately and clear facets");
    }
    scenarios.Add("multiple real source fetters expire as separate validated durable transitions");
    using(var f=new ProposalFixture(Dir(),1,new(){SubAdd105=100,Clock=new(){FetterMs=4000}}))
    {
        Check(f.Cast().Accepted,"simultaneous expiry fixture root");long child=f.Owner.Whole!.Casts[0].Slots[^1].DueMs;
        while(f.Service.PrepareNextWholeTransition(f.Id,child) is{} p)Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"first cast overdue source transitions");
        long expiry=f.Owner.Target.FetterDeadlineMs;f.Clock.Ms=expiry-400;
        Check(f.Cast().Accepted,"second cast before prior expiry");int effects=f.Owner.Target.FetterCount,expired=0,impacted=0;
        var oracle=ProposalFixture.Copy(f.State);new LegacyWholeTick(oracle).Advance(f.Id,expiry);
        while(f.Service.PrepareNextWholeTransition(f.Id,expiry) is{} p)
        {
            if(p.Events[0].Kind=="FetterExpired")
            {Check(impacted==0&&p.Events.Count==1,"all overdue expiry transitions precede due source slot");expired++;}
            else{Check(p.Events.All(e=>e.Kind!="FetterExpired")&&p.Events.Select(e=>e.StageSlot).Distinct().SequenceEqual(new[]{1}),"impact independent of due expiries");impacted++;}
            Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"simultaneous expiry or slot durable");
        }
        Check(expired==effects&&impacted==1,"same-time drains exact expiries plus one root");
        Check(f.Owner.Target.Hp==oracle.ActiveSkills[f.Id].Target.Hp&&f.Owner.Whole!.ProbabilitySeed==oracle.ActiveSkills[f.Id].Whole!.ProbabilitySeed&&f.Owner.Whole.ByteSeed==oracle.ActiveSkills[f.Id].Whole!.ByteSeed,"simultaneous expiry source results match oldpath");
    }
    using(var f=new ProposalFixture(Dir()))
    {
        uint other=f.AddOwner();var unrelated=f.State.ActiveSkills[other];var otherPlayer=f.State.AdventurePlayers[other];var gameplay=f.State.Gameplay;var live=f.State;
        Check(f.Cast().Accepted,"other owner identity fixture");var p=f.Service.PrepareNextWholeTransition(f.Id,f.Owner.Whole!.Casts[0].Slots[0].DueMs)!;
        Check(f.Service.ApplyWholeTransition(f.Store,p).Applied,"owned impact applies alongside unrelated owner");
        Check(ReferenceEquals(unrelated,f.State.ActiveSkills[other])&&ReferenceEquals(otherPlayer,f.State.AdventurePlayers[other])&&ReferenceEquals(gameplay,f.State.Gameplay)&&ReferenceEquals(live,f.State),"unrelated active owner player gameplay OnlineState identities retained");
    }
    using(var f=new ProposalFixture(Dir()))
    {
        Check(f.Cast().Accepted,"prepare validation fixture");var disk=File.ReadAllBytes(f.File);f.Owner.Target.Hp--;var before=f.Bytes();
        Reject(()=>f.Service.PrepareNextWholeTransition(f.Id,f.Owner.Whole!.Casts[0].Slots[0].DueMs),"invalid canonical history rejected in preparation");
        Check(before.SequenceEqual(f.Bytes())&&disk.SequenceEqual(File.ReadAllBytes(f.File)),"validation failure cannot partially stage source RNG slot or events");
        f.Owner.Target.Hp++;BusinessStore.Validate(f.State);
        Reject(()=>f.Service.PrepareNextWholeTransition(f.Id,-1),"negative prepare clock rejected");
    }
    scenarios.Add("simultaneous overdue fetter expiry precedes separate due slot; unrelated owner and canonical graph identities; invalid preparation leaves all bytes unchanged");
    Directory.CreateDirectory(Path.GetDirectoryName(report)!);
    File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,assertions,cases,scenarios,hostWiring=false,rabbitTargets=false,rewards=false,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine(JsonSerializer.Serialize(new{passed=true,assertions,cases,report}));
}
finally{Directory.Delete(temp,true);}
