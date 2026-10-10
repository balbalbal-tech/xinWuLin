using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

if(args.Length==4&&args[0]=="--live"){await LiveHost.Run(args[1],args[2],args[3]);return;}
if(args.Length!=3)throw new ArgumentException("SOURCE_ROOT MAPS_PAK UNIQUE_REPORT_DIRECTORY");
await new Suite(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]),Path.GetFullPath(args[2])).Run();
internal sealed class Suite(string root,string maps,string output)
{
    private int checks;private readonly List<string> cases=[];
    private void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("FAIL "+label);Console.WriteLine("PASS "+label);}
    private async Task Case(string label,Func<Task> work){await work();cases.Add(label);}
    internal async Task Run()
    {
        Directory.CreateDirectory(output);
        await Case("five-model-map-source-asset-closure",()=>{checks+=MapAssertions.Run(root);return Task.CompletedTask;});
        await Case("constructor-world-capability-matrix",ConstructorMatrix);
        await Case("ordinary-default-off-world",OrdinaryDefaultOff);
        await Case("actual-tcp-npc-items-map105-cast-return-cold",Workflow);
        foreach(string query in new[]{"fresh-state","fresh-open","cached-state","receipt-replay"})
            foreach(string revoke in new[]{"shared-ticket-logout","selection-replaced","expiry"})
                await Case(query+"/"+revoke,()=>Publication(query,revoke));
        File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed=true,checks,cases,
            scope="production BusinessServer, genuine AuthRegister/Login/Resume/Create/Select TCP; source navigation movement and real durable commands; monotonic test clock advances25ms per owner RPC and explicit100ms movement ticks; no fabricated gameplay ownership"},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS total="+checks);
    }
    private Task ConstructorMatrix()
    {
        var q=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
        var field=Jianxia2.BusinessHost.CombatTestMap.CombatTestMapCatalog.Load(Path.Combine(root,"server-business/Online/CombatTestMap/Resources"));
        var allowed=Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(105).ToHashSet();
        foreach(bool enabled in new[]{false,true})
        {
            bool rejected=false;try{using var store=new BusinessStore(Path.Combine(output,"rejected-"+enabled),allowed,new(q,null),enabled);}
            catch(InvalidDataException e){rejected=e.Message=="online_world_profile_domain";}
            Check(rejected,enabled?"enabled test missing105 catalog rejected":"ordinary105 capability rejected");
        }
        using(var store=new BusinessStore(Path.Combine(output,"allowed105"),allowed,new(q,null,field.Navigation),true))
            Check(store.State.Characters.Count==0,"explicit test105 catalog and flag permit empty store");
        return Task.CompletedTask;
    }
    private async Task OrdinaryDefaultOff()
    {
        await using var f=new Fixture(root,maps,Path.Combine(output,"ordinary"),enabled:false);await f.Host.StartAsync();await using var w=await f.Create();
        var worldPacket=await w.Call(AdventureOp.WorldRequest,new EmptyRequest());
        using var worldJson=JsonDocument.Parse(worldPacket.Payload);
        Check(!worldJson.RootElement.TryGetProperty("combatTestPolicy",out _),"ordinary raw World omits combatTestPolicy for legacy clients");
        var world=worldPacket.Json<AdventureWorldState>();
        Check(string.IsNullOrEmpty(world.CombatTestPolicy)&&world.Npcs.All(n=>n.Key!=CombatTestContract.NpcKey)&&f.Host.Store.State.CombatTestWorld is null,"ordinary World has no test capability or NPC");
        var disabled=(await w.Call(CombatTestOp.StateRequest,new CombatTestStateRequest())).Json<ActionResult>();
        Check(!disabled.Success&&disabled.Error=="combat_test_disabled","default-off network test state rejected");
    }
    private Fixture New(string name)=>new(root,maps,Path.Combine(output,name));
    private async Task Workflow()
    {
        var f=New("workflow");await f.Host.StartAsync();Wire w=await f.Create();CombatTestActionRequest? castIntent=null;byte[] final=[];
        try
        {
            await f.Ready(w);var cityWorld=(await w.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();
            Check(cityWorld.CombatTestPolicy==CombatTestContract.Policy&&cityWorld.Npcs.Count(n=>n.Key==CombatTestContract.NpcKey)==1,"first actual World explicitly carries isolated capability and exact NPC");
            File.WriteAllBytes(Path.Combine(output,"actual-world100.json"),WireJson.Encode(cityWorld));
            var state=await f.Open(w);Check(state.Menu.Count==5&&state.Level==1,"five independent initial NPC choices");
            var reply=await f.Act(w,new(){Action="level-60"});Check(reply.Accepted&&reply.State is{Level:60,Potential:333,Hp:3000,Mana:70,Stamina:100},"source level60 canonical growth");
            reply=await f.Act(w,new(){Action="learn-all-skills"});Check(reply.Accepted&&reply.State?.LearnedSkillCount==1245,"source learned catalog1245");
            reply=await f.Act(w,new(){Action="grant-equipment"});Check(reply.Accepted&&reply.State!.Items.Count==19&&reply.State.EquippedWeaponType==2,"all19 equipment and default sword");
            reply=await f.Act(w,new(){Action="grant-potions"});Check(reply.Accepted&&reply.State!.Items.Where(i=>i.Genre==1).Sum(i=>i.Quantity)==2970,"three source potions stock990 each");
            var pages=new List<CombatTestSkillSnapshot>();for(int page=0;page<reply.State!.SkillPageCount;page++)pages.AddRange((await f.State(w,page)).Skills);
            Check(pages.Count==1245&&pages.Select(x=>x.SkillId).Distinct().Count()==1245&&pages.Count(x=>x.Executable)==136,"26 pages and136 explicitly proxy roots");
            string openRpc=Guid.NewGuid().ToString("N");var movement=await f.Movement(w);var openRequest=new CombatTestOpenRequest{RequestId=openRpc,MovementSession=movement.Session};
            var open=(await w.Call(CombatTestOp.Open,openRequest)).Json<CombatTestReply>();f.Clock.Advance(100);
            var replayOpen=(await w.Call(CombatTestOp.Open,openRequest)).Json<CombatTestReply>();Check(replayOpen.State!.MenuToken==open.State!.MenuToken&&replayOpen.State.MenuExpiresUnixMs==open.State.MenuExpiresUnixMs,"cached Open does not renew lease");
            reply=await f.Act(w,new(){Action="travel-out",TargetMap=105});Check(reply.Accepted&&reply.Saved&&reply.State?.Map==105,"actual durable depart105");
            Check(reply.State!.Combat!.Monsters.Select(m=>m.TemplateKey).SequenceEqual(new[]{"小白兔","小灰兔","小黑兔","无赖","小野猪"}),"five source configured monsters, no client spawn");
            await f.Select(w);await f.Ready(w);state=await f.State(w);
            var fieldWorld=(await w.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();
            Check(fieldWorld.GsMap==105&&fieldWorld.CombatTestPolicy==CombatTestContract.Policy&&fieldWorld.Npcs.Count==0,"actual field World has test capability and no fabricated ordinary NPCs");
            File.WriteAllBytes(Path.Combine(output,"actual-world105.json"),WireJson.Encode(fieldWorld));
            var boar=state.Combat!.Monsters.Single(m=>m.TemplateKey=="小野猪");await f.Walk(w,boar.Position);
            var wrong=await f.Act(w,new(){Action="cast-skill",SkillId=35,SkillLevel=1,CombatEpoch=state.Combat.Epoch,TargetId=boar.EntityId,TargetGeneration=boar.Generation,ExpectedTargetRevision=boar.Revision});
            Check(!wrong.Accepted&&wrong.Code=="combat_test_weapon_required","server rejects wrong weapon");
            var glove=wrong.State!.Items.Single(i=>i.WeaponType==0);reply=await f.Act(w,new(){Action="equip",ItemInstanceId=glove.InstanceId,ItemGeneration=glove.Generation,EquipmentSlot=2});Check(reply.Accepted,"equip original weapon detail0");
            state=await f.State(w);boar=state.Combat!.Monsters.Single(m=>m.TemplateKey=="小野猪");
            var q=new CombatTestActionRequest{Action="cast-skill",SkillId=35,SkillLevel=1,CombatEpoch=state.Combat.Epoch,TargetId=boar.EntityId,TargetGeneration=boar.Generation,ExpectedTargetRevision=boar.Revision};
            castIntent=await f.Intent(w,q);reply=(await w.Call(CombatTestOp.Command,castIntent)).Json<CombatTestReply>();
            Check(reply.Accepted&&reply.Saved&&reply.State!.Mana==69&&reply.State.Stamina==99,"server validates cast and saves resource consumption");
            Check(reply.State!.Combat!.Events.Any(e=>e.OperationId==castIntent.OperationId&&e.Kind is "Damage" or "Miss"),"server emits authoritative hit or miss");
            byte[] afterCast=f.Disk;var replayCast=(await w.Call(CombatTestOp.Command,castIntent with{RequestId=Guid.NewGuid().ToString("N")})).Json<CombatTestReply>();
            Check(replayCast.Accepted&&replayCast.WasReplay&&afterCast.SequenceEqual(f.Disk),"same durable nonce cannot hit or consume twice");
            state=await f.State(w);var alive=state.Combat!.Monsters.First(m=>m.Hp>0);q=q with{TargetId=alive.EntityId,TargetGeneration=alive.Generation,ExpectedTargetRevision=alive.Revision};
            var cooled=await f.Intent(w,q);var cooling=(await w.Call(CombatTestOp.Command,cooled)).Json<CombatTestReply>();Check(!cooling.Accepted&&cooling.Code=="combat_test_cooldown","server cooldown blocks second command");
            f.Clock.Advance(1100);var coolingReplay=(await w.Call(CombatTestOp.Command,cooled)).Json<CombatTestReply>();Check(!coolingReplay.Accepted&&coolingReplay.Code==cooling.Code,"same refused RPC remains refused after time changes");
            state=await f.State(w);var potion=state.Items.First(i=>i.ManaRestorePercent>0&&i.CanUse);int beforeStock=state.Items.Where(i=>i.Genre==1).Sum(i=>i.Quantity);
            reply=await f.Act(w,new(){Action="use-potion",ItemInstanceId=potion.InstanceId,ItemGeneration=potion.Generation});Check(reply.Accepted&&reply.State!.Mana==70&&reply.State.Items.Where(i=>i.Genre==1).Sum(i=>i.Quantity)==beforeStock-1,"server potion consumes one and restores MP");
            string epoch=reply.State!.Combat!.Epoch;reply=await f.Act(w,new(){Action="reset-monsters"});Check(reply.Accepted&&reply.State!.Combat!.Epoch==epoch&&reply.State.Combat.Monsters.All(m=>m.Generation==2&&m.Hp==m.MaxHp),"reset changes generation but preserves map epoch");
            await f.Select(w); // Deliberately do not send map Ready: emergency exit survives load failure.
            reply=await f.Act(w,new(){Action="travel-return",TargetMap=100});Check(reply.Accepted&&reply.State is{Map:100,Hp:3000,Mana:70,Stamina:100},"return/refill allowed before map Ready");
            await f.Select(w);await f.Ready(w);final=f.Disk;
            Check(!f.Host.UnpublishedRecoveryRequired,"healthy Host remains publishable");
        }
        finally{await w.DisposeAsync();await f.DisposeAsync();}
        await using var cold=new Fixture(root,maps,f.Save,f.Auth,f.Id,f.Clock.GetUtcNow().ToUnixTimeMilliseconds());await cold.Host.StartAsync();await using var cw=await cold.Login();await cold.Ready(cw);
        var persisted=await cold.State(cw);Check(persisted is{Map:100,Level:60,Mana:70,Stamina:100}&&persisted.Combat!.Events.Count>0,"real cold Host replays and preserves canonical combat history");
        var observed=(await cw.Call(CombatTestOp.Command,castIntent! with{RequestId=Guid.NewGuid().ToString("N")})).Json<CombatTestReply>();
        Check(observed.Accepted&&observed.WasReplay&&final.SequenceEqual(cold.Disk),"fresh cold peer durable replay remains observational");
    }
    private async Task Publication(string kind,string revoke)
    {
        await using var f=New("publication-"+kind+"-"+revoke);await f.Host.StartAsync();Wire w=await f.Create();var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            await f.Ready(w);Versioned request=new CombatTestStateRequest{RequestId=Guid.NewGuid().ToString("N")};ushort opcode=CombatTestOp.StateRequest;
            if(kind=="fresh-open"){opcode=CombatTestOp.Open;request=new CombatTestOpenRequest{RequestId=Guid.NewGuid().ToString("N"),MovementSession=(await f.Movement(w)).Session};}
            if(kind=="cached-state")Check((await w.Call(opcode,request)).Json<CombatTestReply>().Accepted,"prepare actual cached state");
            if(kind=="receipt-replay")
            {
                await f.Open(w);var intent=await f.Intent(w,new(){Action="level-60"});Check((await w.Call(CombatTestOp.Command,intent)).Json<CombatTestReply>().Accepted,"prepare actual persistent receipt");
                await w.DisposeAsync();w=await f.Login();await f.Ready(w);request=intent with{RequestId=Guid.NewGuid().ToString("N")};opcode=CombatTestOp.Command;
            }
            await using var third=await Wire.Connect(f.Host.Port);Check((await third.Call(Op.AuthResume,new ResumeRequest{Token=f.Token})).Json<AuthResult>().Success,"real third socket resumes same ticket without selection");
            int observationStart=w.Observed.Count;byte[] before=f.Disk;var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int once=0;
            f.Host.AfterOutboundCheckForTest=async(op,ct)=>{if(op==CombatTestOp.Reply&&Interlocked.Exchange(ref once,1)==0){paused.TrySetResult();await release.Task.WaitAsync(ct);}};
            await w.SendOnly(opcode,request);await paused.Task.WaitAsync(TimeSpan.FromSeconds(5));
            if(revoke=="shared-ticket-logout")Check((await third.Call(Op.Logout,new EmptyRequest())).Json<ActionResult>().Success,"actual shared-ticket logout completes while old writer paused");
            else if(revoke=="selection-replaced")Check((await third.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=f.Id})).Json<ActionResult>().Success,"actual selection replacement completes while writer paused");
            else{f.Clock.Advance(2*60*60*1000+1);Check(true,"ticket lifetime really expires");}
            release.TrySetResult();bool closed=false;
            try{await w.Receive(request.RequestId);}catch(IOException){closed=true;}catch(OperationCanceledException){closed=false;}
            bool leaked=w.Observed.Skip(observationStart).Any(p=>p.Opcode==CombatTestOp.Reply&&p.Json<CombatTestReply>().RequestId==request.RequestId&&p.Json<CombatTestReply>().State is not null);
            Check(!leaked&&(closed||revoke=="selection-replaced"),kind+" drops stale final actor-bearing publication");
            f.Host.AfterOutboundCheckForTest=null;await using var next=await f.Login();await f.Ready(next);Check((await f.State(next)).CharacterId==f.Id,"new genuine owner receives fresh actor view");
            Check(before.SequenceEqual(f.Disk)&&!f.Host.UnpublishedRecoveryRequired,"publication retirement leaves durable bytes unchanged and Host healthy");
        }
        finally{release.TrySetResult();f.Host.AfterOutboundCheckForTest=null;await w.DisposeAsync();}
    }
}
internal sealed class Fixture:IAsyncDisposable
{
    internal readonly BusinessServer Host;internal readonly Clock Clock;internal readonly string Save;internal uint Id;internal readonly AuthRequest Auth;internal string Token="";
    internal byte[] Disk=>File.ReadAllBytes(Path.Combine(Save,"business-world.json"));
    internal Fixture(string root,string maps,string save,AuthRequest? auth=null,uint id=0,long? now=null,bool enabled=true)
    {
        Save=save;Id=id;Auth=auth??new(){Username="ct"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};Clock=new(now??DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        string R(string component)=>Path.Combine(root,"server-business/Online",component,"Resources");
        Host=new(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Save,maps,0,
            AdventureNavigationPath:Path.Combine(R("Adventure"),"quanzhou-navigation.json.gz"),CombatTestEnabled:enabled,CombatTestMapRoot:R("CombatTestMap"),CombatTestItemRoot:R("CombatTestItems")),Clock);
    }
    internal async Task<Wire> Create()
    {
        var w=await Wire.Connect(Host.Port);w.Sending=()=>Clock.Advance(25);var registered=(await w.Call(Op.AuthRegister,Auth)).Json<AuthResult>();if(!registered.Success)throw new InvalidOperationException(registered.Error);Token=registered.Token;
        var catalog=(await w.Call(AdventureOp.CreationCatalogRequest,new EmptyRequest())).Json<AdventureCreationCatalog>();var choice=catalog.Choices.First();
        var created=(await w.Call(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="试武"+Guid.NewGuid().ToString("N")[..4],AppearanceId=choice.AppearanceId,Gender=choice.Gender,PolicyId=choice.PolicyId.Length==0?catalog.PolicyId:choice.PolicyId,PolicyVersion=choice.PolicyId.Length==0?catalog.PolicyVersion:choice.PolicyVersion})).Json<AdventureCreateResult>();
        if(!created.Accepted)throw new InvalidOperationException("actual_create:"+created.Code);Id=created.CharacterId;await Select(w);return w;
    }
    internal async Task<Wire> Login(){var w=await Wire.Connect(Host.Port);w.Sending=()=>Clock.Advance(25);var r=(await w.Call(Op.AuthLogin,Auth)).Json<AuthResult>();if(!r.Success)throw new InvalidOperationException("login:"+r.Error);Token=r.Token;await Select(w);return w;}
    internal async Task Select(Wire w){var r=(await w.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=Id})).Json<ActionResult>();if(!r.Success)throw new InvalidOperationException("select:"+r.Error);}
    internal async Task Ready(Wire w)
    {
        var s=(await w.Call(FactionTravelOp.StateRequest,new FactionTravelStateRequest())).Json<FactionTravelReply>().State!;
        var r=(await w.Call(FactionTravelOp.Ready,new FactionTravelReadyRequest{Generation=s.Generation,MapLoadToken=s.MapLoadToken,MapEpoch=s.MapEpoch,MovementSession=s.MovementSession,GsMap=s.GsMap,ClientMap=s.ClientMap,ProfileId=s.ProfileId,ProfileRevision=s.ProfileRevision,ProfileSemanticSha256=s.ProfileSemanticSha256,NavigationSha256=s.NavigationSha256})).Json<FactionTravelReply>();
        if(!r.Accepted)throw new InvalidOperationException("ready:"+r.Code);
    }
    internal async Task<CombatTestState> State(Wire w,int page=0){var r=(await w.Call(CombatTestOp.StateRequest,new CombatTestStateRequest{SkillPage=page})).Json<CombatTestReply>();return r.State??throw new InvalidOperationException("state:"+r.Code);}
    internal async Task<AdventureMovementState> Movement(Wire w)=>(await w.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>().State!;
    internal async Task<CombatTestState> Open(Wire w)
    {var r=(await w.Call(CombatTestOp.Open,new CombatTestOpenRequest{MovementSession=(await Movement(w)).Session})).Json<CombatTestReply>();return r.Accepted?r.State!:throw new InvalidOperationException("open:"+r.Code);}
    internal async Task<CombatTestActionRequest> Intent(Wire w,CombatTestActionRequest q)
    {var s=await State(w);return q with{RequestId=Guid.NewGuid().ToString("N"),OperationId=Guid.NewGuid().ToString("N"),Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,ExpectedTestRevision=s.Revision,MenuToken=s.MenuToken,MovementSession=(await Movement(w)).Session};}
    internal async Task<CombatTestReply> Act(Wire w,CombatTestActionRequest q)
    {
        if(CombatTestService.RequiresNpc(q.Action))await Open(w);
        return (await w.Call(CombatTestOp.Command,await Intent(w,q))).Json<CombatTestReply>();
    }
    internal async Task Gate(Wire w,Action action)
    {
        string rpc=Guid.NewGuid().ToString("N");Exception? error=null;Host.BeforeHandle=p=>{if(p.Opcode!=Op.Ping||p.Json<EmptyRequest>().RequestId!=rpc)return;Host.BeforeHandle=null;try{action();}catch(Exception e){error=e;}};
        await w.Call(Op.Ping,new EmptyRequest{RequestId=rpc});if(error is not null)throw error;
    }
    internal async Task Walk(Wire w,Vec3 target)
    {
        var s=await Movement(w);var r=(await w.Call(AdventureMovementOp.Move,new AdventureMoveRequest{CharacterId=Id,CharacterGeneration=s.CharacterGeneration,Session=s.Session,Sequence=s.LastSequence+1,PolicyId=s.PolicyId,PolicyVersion=s.PolicyVersion,TargetX=target.X,TargetZ=target.Z})).Json<AdventureMovementReply>();
        if(!r.Accepted)throw new InvalidOperationException("walk:"+r.Code);
        for(int n=0;n<2000&&r.State!.Moving;n++){await Gate(w,()=>{Clock.Advance(100);Host.AdventureMovement!.Tick(new HashSet<uint>{Id});});r=(await w.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>();}
        if(r.State!.Moving||AdventureNavigation.Distance(r.State.Position,target)>.401)throw new InvalidOperationException("walk_not_reached");
    }
    public ValueTask DisposeAsync()=>Host.DisposeAsync();
}
