using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

internal sealed class Owner
{
    internal required AuthRequest Auth;
    internal required uint Id;
    internal required Wire Wire;
    internal string Token="";
}
internal sealed record OwnerEvidence(uint CharacterId,int Map,long ActorRevision,long PlayerRevision,long TestRevision,
    int ReceiptCount,int ResolutionCount,int RespawnCount,int Hp,int Mana,int Stamina,string Epoch,long LastEventId,
    int TargetGeneration,long TargetRevision,int TargetHp,int TargetMaxHp,long? TargetDueUnixMs,
    string ActorSha256,string PlayerSha256,string ReceiptSha256,string ResolutionSha256,string OtherMonstersSha256);
internal sealed record TickEvidence(long Sequence,long UnixMs,OwnerEvidence[] Before,OwnerEvidence[] After,uint[] RespawnedOwners,string DiskSha256);
internal sealed record CastCapture(CombatTestActionRequest Intent,CombatTestState Before,CombatTestReply Reply,byte[] RawReply,
    int PacketIndex,long AcceptedUnixMs,long? DueUnixMs);

internal sealed class TcpFixture : IAsyncDisposable
{
    internal const long TargetId=105006;
    internal const long InitialUnixMs=1791806400000; // 2026-10-12T12:00:00Z, explicit fixture only.
    internal readonly BusinessServer Host;
    internal readonly TcpClock Clock;
    internal readonly string Save;
    internal readonly List<Owner> Owners=[];
    private readonly CancellationToken deadline;
    private long tickSequence;
    internal byte[] Disk=>File.ReadAllBytes(Path.Combine(Save,"business-world.json"));
    internal TcpFixture(string root,string maps,string save,string rules,CancellationToken deadline,long now=InitialUnixMs)
    {
        Save=save;this.deadline=deadline;Clock=new(now);
        string R(string component)=>Path.Combine(root,"server-business/Online",component,"Resources");
        Host=new(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Save,maps,0,
            AdventureNavigationPath:Path.Combine(R("Adventure"),"quanzhou-navigation.json.gz"),CombatTestEnabled:true,
            CombatTestMapRoot:R("CombatTestMap"),CombatTestItemRoot:R("CombatTestItems"),CombatTestRulesPath:rules),Clock);
    }
    internal async Task<Owner> Create()
    {
        var w=await Wire.Connect(Host.Port,Clock,deadline);
        var auth=new AuthRequest{Username="hr"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};
        var registered=(await w.Call(Op.AuthRegister,auth)).Json<AuthResult>();
        Require(registered.Success,"actual_register:"+registered.Error);
        var catalog=(await w.Call(AdventureOp.CreationCatalogRequest,new EmptyRequest())).Json<AdventureCreationCatalog>();
        var choice=catalog.Choices.First();
        var created=(await w.Call(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),
            Name="复生"+Guid.NewGuid().ToString("N")[..4],AppearanceId=choice.AppearanceId,Gender=choice.Gender,
            PolicyId=choice.PolicyId.Length==0?catalog.PolicyId:choice.PolicyId,
            PolicyVersion=choice.PolicyId.Length==0?catalog.PolicyVersion:choice.PolicyVersion})).Json<AdventureCreateResult>();
        Require(created.Accepted,"actual_create:"+created.Code);
        var owner=new Owner{Auth=auth,Id=created.CharacterId,Wire=w,Token=registered.Token};Owners.Add(owner);
        await Select(owner);return owner;
    }
    internal async Task<Owner> Reconnect(Owner previous,bool resume)
    {
        var w=await Wire.Connect(Host.Port,Clock,deadline);
        var response=resume?(await w.Call(Op.AuthResume,new ResumeRequest{Token=previous.Token})).Json<AuthResult>():
            (await w.Call(Op.AuthLogin,previous.Auth)).Json<AuthResult>();
        Require(response.Success,"actual_reconnect:"+response.Error);
        var next=new Owner{Auth=previous.Auth,Id=previous.Id,Wire=w,Token=response.Token};
        int existing=Owners.FindIndex(o=>o.Id==next.Id);
        if(existing>=0)Owners[existing]=next;else Owners.Add(next);
        await Select(next);return next;
    }
    internal async Task Select(Owner o)
    {
        var r=(await o.Wire.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=o.Id})).Json<ActionResult>();
        Require(r.Success,"actual_select:"+r.Error);
    }
    internal async Task Logout(Owner o)
    {
        var r=(await o.Wire.Call(Op.Logout,new EmptyRequest())).Json<ActionResult>();
        Require(r.Success,"actual_logout:"+r.Error);await o.Wire.DisposeAsync();
    }
    internal async Task Ready(Owner o)
    {
        var s=await Travel(o);
        var r=(await o.Wire.Call(FactionTravelOp.Ready,new FactionTravelReadyRequest{Generation=s.Generation,
            MapLoadToken=s.MapLoadToken,MapEpoch=s.MapEpoch,MovementSession=s.MovementSession,GsMap=s.GsMap,
            ClientMap=s.ClientMap,ProfileId=s.ProfileId,ProfileRevision=s.ProfileRevision,
            ProfileSemanticSha256=s.ProfileSemanticSha256,NavigationSha256=s.NavigationSha256})).Json<FactionTravelReply>();
        Require(r.Accepted&&r.State?.Phase=="ready","actual_ready:"+r.Code);
    }
    internal async Task<FactionTravelState> Travel(Owner o)
    {
        var r=(await o.Wire.Call(FactionTravelOp.StateRequest,new FactionTravelStateRequest())).Json<FactionTravelReply>();
        return r.Accepted&&r.State is{} s?s:throw new InvalidOperationException("actual_travel_state:"+r.Code);
    }
    internal async Task<CombatTestState> State(Owner o,Action<Packet,CombatTestReply>? capture=null)
    {
        var request=new CombatTestStateRequest{RequestId=Guid.NewGuid().ToString("N")};
        var packet=await o.Wire.Call(CombatTestOp.StateRequest,request);var r=packet.Json<CombatTestReply>();
        // Only an explicitly supplied observer retains raw evidence. It runs
        // before admission so a refused/unsaved reply is also available on failure.
        capture?.Invoke(packet,r);
        return packet.Opcode==CombatTestOp.Reply&&r.RequestOpcode==CombatTestOp.StateRequest&&r.RequestId==request.RequestId&&
            r.Accepted&&r.Saved&&!r.WasReplay&&r.State is{} s?s:
            throw new InvalidOperationException($"actual_state_contract:{r.Code}:accepted={r.Accepted}:saved={r.Saved}:replay={r.WasReplay}");
    }
    internal async Task<AdventureMovementState> Movement(Owner o)
    {
        var r=(await o.Wire.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>();
        return r.State??throw new InvalidOperationException("actual_movement_state:"+r.Code);
    }
    internal async Task Open(Owner o)
    {
        var r=(await o.Wire.Call(CombatTestOp.Open,new CombatTestOpenRequest{MovementSession=(await Movement(o)).Session})).Json<CombatTestReply>();
        Require(r.Accepted,"actual_open:"+r.Code);
    }
    internal async Task<CombatTestActionRequest> Intent(Owner o,CombatTestActionRequest q)
    {
        var s=await State(o);
        return q with {RequestId=Guid.NewGuid().ToString("N"),OperationId=Guid.NewGuid().ToString("N"),
            Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,
            ExpectedTestRevision=s.Revision,MenuToken=s.MenuToken,MovementSession=(await Movement(o)).Session};
    }
    internal async Task<CombatTestReply> Act(Owner o,CombatTestActionRequest q)
    {
        if(CombatTestService.RequiresNpc(q.Action))await Open(o);
        var result=(await o.Wire.Call(CombatTestOp.Command,await Intent(o,q))).Json<CombatTestReply>();
        Require(result.Accepted&&result.Saved&&!result.WasReplay,"actual_action:"+q.Action+":"+result.Code);return result;
    }
    internal async Task Prepare(Owner o)
    {
        await Ready(o);await Act(o,new(){Action="level-60"});await Act(o,new(){Action="learn-all-skills"});
        var equipment=await Act(o,new(){Action="grant-equipment"});
        var glove=equipment.State!.Items.Single(i=>i.WeaponType==0);
        await Act(o,new(){Action="equip",ItemInstanceId=glove.InstanceId,ItemGeneration=glove.Generation,EquipmentSlot=2});
        await Act(o,new(){Action="travel-out",TargetMap=105});await Select(o);await Ready(o);
    }
    internal async Task Gate(Owner owner,Action action)
    {
        string rpc=Guid.NewGuid().ToString("N");ExceptionDispatchInfo? error=null;
        Host.BeforeHandle=packet=>
        {
            if(packet.Opcode!=Op.Ping||packet.Json<EmptyRequest>().RequestId!=rpc)return;
            Host.BeforeHandle=null;
            try{action();}catch(Exception e){error=ExceptionDispatchInfo.Capture(e);}
        };
        await owner.Wire.Call(Op.Ping,new EmptyRequest{RequestId=rpc});error?.Throw();
    }
    // These are the production lifecycle callbacks, invoked only by its original
    // PeriodicTimer under _gate. The fixture never calls a service Tick, modifies
    // _selected/_peers, fakes an owner set, or adds a production test seam.
    private Task<TickEvidence[]> ArmTicks(int count,int advanceEachMs=0,long? firstUnixMs=null,long[]? tickTimes=null)
    {
        if(count<1||tickTimes is not null&&tickTimes.Length!=count)throw new ArgumentOutOfRangeException(nameof(count));
        var done=new TaskCompletionSource<TickEvidence[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        var captures=new List<TickEvidence>();OwnerEvidence[] before=[];
        Host.BeforeLifecycleTick=()=>
        {
            if(tickTimes is not null)Clock.SetForward(tickTimes[captures.Count]);
            else if(captures.Count==0&&firstUnixMs is long at)Clock.SetForward(at);
            if(advanceEachMs!=0)Clock.Advance(advanceEachMs);
            before=Evidence();
        };
        Host.AfterLifecycleTickBoundaryForTest=()=>
        {
            try
            {
                var after=Evidence();
                uint[] changed=after.Where(a=>a.RespawnCount>before.Single(b=>b.CharacterId==a.CharacterId).RespawnCount)
                    .Select(a=>a.CharacterId).ToArray();
                captures.Add(new(++tickSequence,Clock.UnixMs,before,after,changed,Sha(Disk)));
                if(captures.Count==count)
                {
                    Host.BeforeLifecycleTick=null;Host.AfterLifecycleTickBoundaryForTest=null;done.TrySetResult(captures.ToArray());
                }
            }
            catch(Exception e)
            {
                Host.BeforeLifecycleTick=null;Host.AfterLifecycleTickBoundaryForTest=null;done.TrySetException(e);
            }
        };
        return done.Task;
    }
    internal async Task<TickEvidence[]> Ticks(Owner owner,int count,int advanceEachMs=0,long? firstUnixMs=null,long[]? tickTimes=null)
    {
        Task<TickEvidence[]>? captured=null;
        await Gate(owner,()=>captured=ArmTicks(count,advanceEachMs,firstUnixMs,tickTimes));
        return await captured!.WaitAsync(TimeSpan.FromSeconds(8),deadline);
    }
    // Arm the existing observer immediately before the genuine Ready handler,
    // under that handler's own gate. The first ready tick cannot be missed.
    internal async Task<TickEvidence[]> ReadyWithTicks(Owner owner,int count)
    {
        var s=await Travel(owner);string rpc=Guid.NewGuid().ToString("N");
        Task<TickEvidence[]>? captured=null;
        Host.BeforeHandle=packet=>
        {
            if(packet.Opcode!=FactionTravelOp.Ready||packet.Json<FactionTravelReadyRequest>().RequestId!=rpc)return;
            Host.BeforeHandle=null;captured=ArmTicks(count);
        };
        var result=(await owner.Wire.Call(FactionTravelOp.Ready,new FactionTravelReadyRequest{RequestId=rpc,Generation=s.Generation,
            MapLoadToken=s.MapLoadToken,MapEpoch=s.MapEpoch,MovementSession=s.MovementSession,GsMap=s.GsMap,
            ClientMap=s.ClientMap,ProfileId=s.ProfileId,ProfileRevision=s.ProfileRevision,
            ProfileSemanticSha256=s.ProfileSemanticSha256,NavigationSha256=s.NavigationSha256})).Json<FactionTravelReply>();
        Require(result.Accepted&&result.State?.Phase=="ready","actual_ready:"+result.Code);
        return await captured!.WaitAsync(TimeSpan.FromSeconds(8),deadline);
    }
    internal async Task Walk(Owner owner,Vec3 target)
    {
        var s=await Movement(owner);
        var reply=(await owner.Wire.Call(AdventureMovementOp.Move,new AdventureMoveRequest{CharacterId=owner.Id,
            CharacterGeneration=s.CharacterGeneration,Session=s.Session,Sequence=s.LastSequence+1,PolicyId=s.PolicyId,
            PolicyVersion=s.PolicyVersion,TargetX=target.X,TargetZ=target.Z})).Json<AdventureMovementReply>();
        Require(reply.Accepted,"actual_move:"+reply.Code);
        for(int n=0;n<2000&&reply.State!.Moving;n++)
        {
            await Ticks(owner,1,100);
            reply=(await owner.Wire.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>();
        }
        Require(reply.State is{Moving:false}&&AdventureNavigation.Distance(reply.State.Position,target)<=.401,"actual_move_not_reached");
    }
    internal async Task<CastCapture> Cast(Owner owner,long targetId)
    {
        var before=await State(owner);var m=before.Combat!.Monsters.Single(m=>m.EntityId==targetId);
        var intent=await Intent(owner,new(){Action="cast-skill",SkillId=35,SkillLevel=1,CombatEpoch=before.Combat.Epoch,
            TargetId=m.EntityId,TargetGeneration=m.Generation,ExpectedTargetRevision=m.Revision});
        var packet=await owner.Wire.Call(CombatTestOp.Command,intent);var reply=packet.Json<CombatTestReply>();
        Require(reply.Accepted&&reply.Saved&&!reply.WasReplay,"actual_cast:"+reply.Code);
        long accepted=0;long? due=null;
        await Gate(owner,()=>
        {
            var t=Host.Store.State.CombatTestWorld!.Players[owner.Id];
            accepted=t.Receipts.Single(r=>r.OperationId==intent.OperationId).AcceptedUnixMs;
            due=t.Combat!.Monsters[targetId].RespawnDueUnixMs;
        });
        return new(intent,before,reply,packet.Payload.ToArray(),owner.Wire.Observed.IndexOf(packet),accepted,due);
    }
    internal OwnerEvidence[] Evidence()=>Host.Store.State.CombatTestWorld!.Players.OrderBy(pair=>pair.Key).Select(pair=>
    {
        var t=pair.Value;var c=t.Combat!;var p=Host.Store.State.AdventurePlayers[pair.Key];var a=Host.Store.State.Gameplay.Actors[pair.Key];
        var m=c.Monsters[TargetId];
        return new OwnerEvidence(pair.Key,p.Position.Map,a.Revision,p.Revision,t.Revision,t.Receipts.Count,c.Resolutions.Count,
            c.Respawns!.Count,p.Hp,t.Resources.Mana,t.Resources.Stamina,c.Epoch,c.LastEventId,m.Generation,m.Revision,m.Hp,m.MaxHp,m.RespawnDueUnixMs,
            Hash(a),Hash(p),Hash(t.Receipts),Hash(c.Resolutions),Hash(c.Monsters.Where(x=>x.Key!=TargetId).OrderBy(x=>x.Key).ToArray()));
    }).ToArray();
    internal async Task<OwnerEvidence[]> Snapshot(Owner o)
    {
        OwnerEvidence[] result=[];await Gate(o,()=>result=Evidence());return result;
    }
    internal static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static string Hash<T>(T value)=>Sha(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json));
    internal static void Require(bool condition,string code){if(!condition)throw new InvalidOperationException(code);}
    public async ValueTask DisposeAsync()
    {
        Host.BeforeHandle=null;Host.BeforeLifecycleTick=null;Host.AfterLifecycleTickBoundaryForTest=null;
        foreach(var owner in Owners)await owner.Wire.DisposeAsync();
        await Host.DisposeAsync();
    }
}
