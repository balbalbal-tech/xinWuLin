using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private partial async Task ExtraCases()
    {
        await Case("real-basic-quest-chronology",BasicOrderCases);
        Load("earned282-level1");
        using(var a=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Directory.GetParent(checkpoints)!.FullName,"male/auth.json"))))auth=new(){Username=a.RootElement.GetProperty("username").GetString()!,Password=a.RootElement.GetProperty("password").GetString()!};
        await Case("cold-lesson-quest-history-negatives",HistoryNegatives);
        await Case("quest-finish-reserves-return-capacity",ReturnCapacity);
        await Case("ordinary-skill-publication-identity-fences",SkillIdentityFences);
        await Case("actual-owner-expiry-and-runtime-Ready-fences",LiveOwnerFences);
        if(liveFixture is null)return;
        LoadCombatFixture(liveFixture);
        await Case("real-live-rabbit-exp-before-and-after283-cold",LiveRabbit);
        if(basicFixture is not null){LoadCombatFixture(basicFixture);await Case("actual-first-skill-promotion-after-complete283",PromotionAfterQuest);}
    }
    private void LoadCombatFixture(string path)
    {
        using(var a=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(path,"earned282-level1/auth.json"))))auth=new(){Username=a.RootElement.GetProperty("username").GetString()!,Password=a.RootElement.GetProperty("password").GetString()!};
        input=File.ReadAllBytes(Path.Combine(path,"quest283-checkpoints/earned282-level1.json"));
        using(var m=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(path,"quest283-checkpoints/earned282-level1-manifest.json"))))
        {id=m.RootElement.GetProperty("characterId").GetUInt32();now=m.RootElement.GetProperty("unixMs").GetInt64();Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(input)).ToLowerInvariant()==m.RootElement.GetProperty("sha256").GetString(),"live fixture byte digest");}
    }
    private async Task KillBasic(HostFixture f,Wire w,int rabbit)
    {
        var hunt=(await w.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;
        await f.Walk(w,hunt.Targets.Single(t=>t.TargetId==rabbit).Position);
        for(;;)
        {
            hunt=(await w.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;var t=hunt.Targets.Single(t=>t.TargetId==rabbit);if(t.Hp==0)break;
            f.Clock.Advance(700);
            var hit=(await w.Call(NoviceHuntingOp.Attack,new NoviceHuntingAttackRequest{Session=hunt.Session,ExpectedRevision=hunt.Revision,TargetId=rabbit,TargetGeneration=t.Generation})).Json<NoviceHuntingReply>();
            Check(hit.Accepted&&hit.Saved,"real basic rabbit hit "+hit.Code);
        }
        Check(f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Rabbits.Single(r=>r.Id==rabbit).DeathRevision>0,"actual canonical death");
    }
    private async Task StartActualCast(HostFixture f,Wire w,int rabbit)
    {
        var hunt=(await w.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;await f.Walk(w,hunt.Targets.Single(t=>t.TargetId==rabbit).Position);
        var s=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();var target=s.RabbitTargets.Single(t=>t.EntityId==rabbit);
        var cast=(await w.Call(ActiveSkillOp.Cast,new ActiveSkillCastRequest{CasterGeneration=s.Generation,CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,SkillId=35,SkillLevel=1,TargetId=target.EntityId,TargetGeneration=target.Generation,TargetRevision=target.Revision,RabbitTarget=target.RabbitTarget,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision})).Json<ActiveSkillReply>();
        Check(cast.Accepted&&cast.Saved&&cast.State?.PendingCastId.Length>0,"actual pending source cast "+cast.Code);
    }
    private async Task SettleActualCast(HostFixture f,Wire w)
    {
        f.Clock.Advance(1600);bool expirationAdvanced=false;
        for(int i=0;i<200;i++)
        {
            await Task.Delay(20);var s=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
            if(s.PendingCastId.Length==0&&!expirationAdvanced){f.Clock.Advance(3100);expirationAdvanced=true;}
            if(s.PendingCastId.Length==0&&f.Host.ActiveSkills!.TravelIdle(id))return;
        }
        throw new TimeoutException("actual_cast_settle_timeout");
    }
    private async Task LiveRabbit()
    {
        byte[] cold;long at;await using(var f=New("live-rabbit"))
        {
            await f.Host.StartAsync();Wire w=await f.Login();try
            {
                await Ready(w);var p=f.Host.Store.State.AdventurePlayers[id];
                Check(p.NoviceHunting!.Combat!.Receipts.Any(r=>r.Source is not null&&r.Death is not null),"actual earned skill death retained");
                int[] rabbits=p.NoviceHunting.Rabbits.Where(r=>r.Hp>0).Take(3).Select(r=>r.Id).ToArray();
                await StartActualCast(f,w,rabbits[2]);
                var denied=await Quest(f,w,Quest283Action.Accept);Check(!denied.Result.Accepted&&denied.Result.Code=="qa_skill_pending"&&p.Quest283 is null,"pending real cast blocks new quest mutation");
                await SettleActualCast(f,w);
                await f.WalkNpc(w,"yesou");var accepted=await Quest(f,w,Quest283Action.Accept);Check(accepted.Result.Accepted,"live accept "+accepted.Result.Code);
                await KillBasic(f,w,rabbits[0]);long before=p.Experience;
                w=await Travel(f,w,true);await f.WalkNpc(w,"xuan-ci");
                System.EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> diagnostic=(_,e)=>{if(e.Exception is InvalidDataException&&e.Exception.Message.StartsWith("live_rabbit_",StringComparison.Ordinal))Console.WriteLine("VALIDATION "+e.Exception.Message);};
                AppDomain.CurrentDomain.FirstChanceException+=diagnostic;
                (Quest283Result Result,Quest283Request Request) finish;
                try{finish=await Quest(f,w,Quest283Action.Finish);}finally{AppDomain.CurrentDomain.FirstChanceException-=diagnostic;}
                Check(finish.Result.Accepted&&finish.Result.Saved,"real LiveRabbit500EXP cold replay permits finish: "+finish.Result.Code);
                Check(p.Experience==before+500,"283 adds exactly500 after real prior rabbit death");
                w=await Travel(f,w,false);await StartActualCast(f,w,rabbits[1]);
                BusinessStore.Validate(f.Host.Store.State);string pendingDir=Path.Combine(temporary,"legal-pending-cold");Directory.CreateDirectory(pendingDir);File.WriteAllBytes(Path.Combine(pendingDir,"business-world.json"),f.Disk);
                using(var pendingCold=new BusinessStore(pendingDir,Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(204).ToHashSet(),Catalog()))Check(pendingCold.State.ActiveSkills[id].PendingCastId.Length>0,"legitimate cast after finished quest remains cold-valid");
                await SettleActualCast(f,w);await KillBasic(f,w,rabbits[1]);long after=p.Experience;
                var replay=await Quest(f,w,Quest283Action.Finish,finish.Request);Check(replay.Result.Accepted&&replay.Result.WasReplay&&p.Experience==after,"finished replay after later death adds no EXP");
                BusinessStore.Validate(f.Host.Store.State);cold=f.Disk;at=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
            }finally{await w.DisposeAsync();}
        }
        await using var restarted=New("live-cold",cold,at);await restarted.Host.StartAsync();await using var login=await restarted.Login();await Ready(login);
        Check(restarted.Host.Store.State.AdventurePlayers[id].Quest283?.Completion is not null,"real LiveRabbit plus283 cold Host");
    }
}
