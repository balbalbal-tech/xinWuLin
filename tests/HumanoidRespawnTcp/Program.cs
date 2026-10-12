using System.Diagnostics;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("COMPOSED_PRODUCTION_ROOT VERIFIED_MAPS_PAK UNIQUE_PRIVATE_REPORT_DIRECTORY");
var suite=new Suite(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]),Path.GetFullPath(args[2]));
await suite.Run();

internal sealed class Suite(string root,string maps,string output)
{
    internal static readonly string[] ExpectedLabels=
    [
        "tcp-real-five-owner-admission",
        "tcp-native-navigation-and-v4-forty-monsters",
        "tcp-immediate-cast-authoritative-reply",
        "tcp-same-generation-stale-target-rejected",
        "tcp-five-immediate-death-replies-and-accepted-plus10000",
        "tcp-not-due-at-first-deadline-minus1",
        "tcp-three-due-first-lifecycle-tick-two",
        "tcp-three-due-next-lifecycle-tick-one",
        "tcp-offline-and-not-ready-excluded",
        "tcp-respawn-only-test-revision-and-dedicated-ledger",
        "tcp-no-duplicate-same-clock",
        "tcp-respawn-wire-snapshots-match-lifecycle",
        "tcp-reconnect-without-ready-excluded",
        "tcp-reconnect-ready-finite-once",
        "tcp-late-ready-finite-once",
        "tcp-old-generation-target-rejected",
        "tcp-durable-cast-replay-no-extra-effects",
        "tcp-cold-reopen-private-save-valid",
        "tcp-cold-ready-no-duplicate-respawn"
    ];
    private readonly List<string> passed=[];
    private readonly List<TickEvidence> ticks=[];
    private readonly List<object> frameEvidence=[];
    private readonly Stopwatch elapsed=Stopwatch.StartNew();
    private string phase="preflight";
    private string? failedLabel;
    private readonly JsonSerializerOptions reportJson=new(JsonSerializerDefaults.Web){WriteIndented=true};
    private void Check(string label,bool condition)
    {
        failedLabel=label;
        if(passed.Count>=ExpectedLabels.Length||ExpectedLabels[passed.Count]!=label)throw new InvalidOperationException("fixture_label_order:"+label);
        if(!condition)throw new InvalidOperationException("FAIL "+label);
        passed.Add(label);failedLabel=null;Console.WriteLine("PASS "+label);
    }
    private void Save(string name,object data)=>File.WriteAllText(Path.Combine(output,name),JsonSerializer.Serialize(data,reportJson));
    private void Report(bool success,Exception? error=null)
    {
        Save("RESULT.json",new{schemaVersion=1,stage="actual-business-server-tcp-respawn",status=success?"passed":"failed",passed=success,
            totalLabels=ExpectedLabels.Length,passedCount=passed.Count,labels=passed,expectedLabels=ExpectedLabels,failedLabel,phase,
            elapsedMilliseconds=elapsed.ElapsedMilliseconds,stageDeadlineSeconds=300,error=error?.ToString(),
            sourceRoot=root,mapsPackageSha256=File.Exists(maps)?TcpFixture.Sha(File.ReadAllBytes(maps)):null,
            fixtureBounds=new{realTcp=true,genuineAuthRegisterCreateSelect=true,genuineReadyAndMovement=true,
                realLifecyclePeriodicTimer=true,testClock=true,perRpcRealDelayMs=25,perRpcClockAdvanceMs=25,
                fixtureRulesOverride="HitPercent=100 only",reflection=false,fabricatedSelectedMembership=false,
                directMovementTick=false,directRespawnServiceTick=false,productionMutation=false},
            privateSaveDirectory="save",privateFullSnapshots="private-snapshots",tickEvidence="lifecycle-ticks.json",wireEvidence="wire-evidence.json",
            notClaimed=new[]{"production90-percent-hit-probability","original-game-respawn-timing-parity","client-or-native-rendering","full-suite-pass"}});
        Save("lifecycle-ticks.json",ticks);Save("wire-evidence.json",frameEvidence);
    }
    private void RecordFrame(string name,uint id,CastCapture cast)
    {
        File.WriteAllBytes(Path.Combine(output,name+".json"),cast.RawReply);
        frameEvidence.Add(new{kind=name,characterId=id,requestId=cast.Intent.RequestId,operationId=cast.Intent.OperationId,
            packetIndex=cast.PacketIndex,opcode=CombatTestOp.Reply,requestOpcode=CombatTestOp.Command,
            rawFile=name+".json",sha256=TcpFixture.Sha(cast.RawReply),acceptedUnixMs=cast.AcceptedUnixMs,dueUnixMs=cast.DueUnixMs});
    }
    private void SnapshotFile(TcpFixture f,string name)=>File.WriteAllBytes(Path.Combine(output,"private-snapshots",name+".json"),f.Disk);
    private static bool Immediate(CastCapture cast,bool death)
    {
        var r=cast.Reply;var b=cast.Before;var c=r.State?.Combat;
        var before=b.Combat!.Monsters.Single(m=>m.EntityId==cast.Intent.TargetId);
        var target=c?.Monsters.Single(m=>m.EntityId==cast.Intent.TargetId);
        var events=c?.Events.Where(e=>e.OperationId==cast.Intent.OperationId).ToArray()??[];
        return r.Accepted&&r.Saved&&!r.WasReplay&&r.Code==""&&r.RequestId==cast.Intent.RequestId&&r.RequestOpcode==CombatTestOp.Command&&
            r.State!.ActorRevision==b.ActorRevision+1&&r.State.PlayerRevision==b.PlayerRevision+1&&r.State.Revision==b.Revision+1&&
            r.State.Mana==b.Mana-b.CombatManaCost&&r.State.Stamina==b.Stamina-b.CombatStaminaCost&&
            c is not null&&c.DeploymentId==CombatTestDeployment.HumanoidField&&c.Monsters.Count==40&&c.Events.Count<=8&&
            target is not null&&target.Generation==before.Generation&&target.Revision==before.Revision+1&&
            (death?target.Hp==0&&target.Lifecycle=="dead":target.Hp>0&&target.Hp<before.Hp)&&
            c.CooldownUntilMs==cast.AcceptedUnixMs+b.CombatCooldownMs&&
            events.Any(e=>e.Kind=="Cast")&&events.Any(e=>e.Kind=="Damage"&&e.Damage>0)&&events.Any(e=>e.Kind=="Completed")&&
            events.Count(e=>e.Kind=="Death")== (death?1:0)&&events.All(e=>e.ServerTimeMs==cast.AcceptedUnixMs)&&
            (!death||cast.DueUnixMs==cast.AcceptedUnixMs+10000);
    }
    private static bool RespawnOnly(OwnerEvidence a,OwnerEvidence b)=>
        b.TestRevision==a.TestRevision+1&&b.RespawnCount==a.RespawnCount+1&&b.TargetGeneration==a.TargetGeneration+1&&
        b.TargetRevision==a.TargetRevision+1&&b.TargetHp==b.TargetMaxHp&&b.TargetDueUnixMs is null&&b.LastEventId==a.LastEventId+1&&
        b.ActorRevision==a.ActorRevision&&b.PlayerRevision==a.PlayerRevision&&b.ReceiptCount==a.ReceiptCount&&
        b.ResolutionCount==a.ResolutionCount&&b.Hp==a.Hp&&b.Mana==a.Mana&&b.Stamina==a.Stamina&&b.Epoch==a.Epoch&&
        b.ActorSha256==a.ActorSha256&&b.PlayerSha256==a.PlayerSha256&&b.ReceiptSha256==a.ReceiptSha256&&
        b.ResolutionSha256==a.ResolutionSha256&&b.OtherMonstersSha256==a.OtherMonstersSha256;
    private static bool Same(IEnumerable<OwnerEvidence> a,IEnumerable<OwnerEvidence> b)=>a.SequenceEqual(b);
    private static bool Matches(CombatTestState state,OwnerEvidence row)
    {
        var m=state.Combat!.Monsters.Single(x=>x.EntityId==TcpFixture.TargetId);
        return state.CharacterId==row.CharacterId&&state.ActorRevision==row.ActorRevision&&state.PlayerRevision==row.PlayerRevision&&
            state.Revision==row.TestRevision&&state.Combat.Epoch==row.Epoch&&m.Generation==row.TargetGeneration&&
            m.Revision==row.TargetRevision&&m.Hp==row.TargetHp&&state.Combat.LastEventId==row.LastEventId;
    }
    internal async Task Run()
    {
        if(Directory.Exists(output))throw new IOException("unique_report_directory_already_exists");
        Directory.CreateDirectory(output);Directory.CreateDirectory(Path.Combine(output,"private-snapshots"));
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(output,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(300));
        TcpFixture? f=null;
        try
        {
            if(TcpFixture.Sha(File.ReadAllBytes(maps))!="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585")
                throw new InvalidDataException("verified_original_maps_sha256_mismatch");
            string rules=Path.Combine(output,"fixture-rules-hit100.json");
            File.WriteAllText(rules,JsonSerializer.Serialize(CombatTestCombatRules.Load(null) with{HitPercent=100},BusinessStore.Json));
            f=new(root,maps,Path.Combine(output,"save"),rules,deadline.Token);await f.Host.StartAsync();
            phase="five-owner-real-admission";
            for(int i=0;i<5;i++){var owner=await f.Create();await f.Prepare(owner);}
            Owner a=f.Owners[0],b=f.Owners[1],c=f.Owners[2],notReady=f.Owners[3],offline=f.Owners[4];
            var eligible=new[]{a.Id,b.Id,c.Id};
            Check(ExpectedLabels[0],f.Owners.Select(o=>o.Id).Distinct().Count()==5);
            phase="real-movement-setup";
            var readyStates=new List<CombatTestState>();
            foreach(var owner in f.Owners)
            {
                var state=await f.State(owner);readyStates.Add(state);
                await f.Walk(owner,state.Combat!.Monsters.Single(m=>m.EntityId==TcpFixture.TargetId).Position);
            }
            Check(ExpectedLabels[1],readyStates.All(s=>s.Map==105&&s.Level==60&&s.EquippedWeaponType==0&&
                s.Combat is {DeploymentId:CombatTestDeployment.HumanoidField,Monsters.Count:40}&&
                s.Combat.Monsters.Count(m=>m.ModelResource=="monster_10019"&&m.TemplateKey=="无赖")==36&&
                s.Combat.Monsters.Select(m=>m.EntityId).Distinct().Count()==40));
            // First hit is intentionally nonlethal. It proves a same-generation
            // target revision fence without starting any respawn deadline.
            await f.Walk(a,readyStates[0].Combat!.Monsters.Single(m=>m.EntityId==105003).Position);
            var nonlethal=await f.Cast(a,105003);RecordFrame("immediate-nonlethal-cast",a.Id,nonlethal);
            Check(ExpectedLabels[2],Immediate(nonlethal,false));
            var stale=await f.Intent(a,nonlethal.Intent with{ExpectedTargetRevision=nonlethal.Intent.ExpectedTargetRevision});
            byte[] staleBefore=f.Disk;
            var staleReply=(await a.Wire.Call(CombatTestOp.Command,stale)).Json<CombatTestReply>();
            Check(ExpectedLabels[3],!staleReply.Accepted&&staleReply.Code=="combat_test_target_stale"&&staleBefore.SequenceEqual(f.Disk)&&
                staleReply.State!.Combat!.Monsters.Single(m=>m.EntityId==105003).Generation==nonlethal.Intent.TargetGeneration);
            await f.Walk(a,readyStates[0].Combat!.Monsters.Single(m=>m.EntityId==TcpFixture.TargetId).Position);
            // Allow the one preflight cast's ordinary cooldown to elapse before
            // starting the five-owner kill cluster. No actor position is edited.
            await f.Ticks(a,1,firstUnixMs:Math.Max(f.Clock.UnixMs+100,nonlethal.AcceptedUnixMs+1100));
            phase="five-concentrated-real-kills";
            var deaths=new List<(Owner Owner,CastCapture Cast)>();
            foreach(var owner in f.Owners)
            {
                var cast=await f.Cast(owner,TcpFixture.TargetId);deaths.Add((owner,cast));RecordFrame("immediate-death-owner-"+owner.Id,owner.Id,cast);
            }
            await f.Select(notReady); // Real reselection generates a new loading token.
            await f.Logout(offline);  // Real ticket revocation and unselection.
            var loading=await f.Travel(notReady);
            long earliest=deaths.Min(x=>x.Cast.AcceptedUnixMs),minDue=deaths.Min(x=>x.Cast.DueUnixMs??0),maxDue=deaths.Max(x=>x.Cast.DueUnixMs??0);
            Check(ExpectedLabels[4],deaths.All(x=>Immediate(x.Cast,true))&&loading.Phase=="loading"&&
                f.Clock.UnixMs-earliest<10000&&minDue>f.Clock.UnixMs&&deaths.Max(x=>x.Cast.AcceptedUnixMs)-earliest<10000);
            SnapshotFile(f,"before-deadline");
            phase="actual-lifecycle-two-owner-budget";
            // One armed observation, no intervening wire call: the first real
            // tick is exactly earliest death+9999ms, then all three are due.
            var wave=await f.Ticks(a,4,tickTimes:[minDue-1,maxDue,maxDue,maxDue]);ticks.AddRange(wave);
            Check(ExpectedLabels[5],wave[0].UnixMs==minDue-1&&wave[0].RespawnedOwners.Length==0&&Same(wave[0].Before,wave[0].After));
            Check(ExpectedLabels[6],wave[1].RespawnedOwners.Length==2&&wave[1].RespawnedOwners.All(eligible.Contains));
            Check(ExpectedLabels[7],wave[2].RespawnedOwners.Length==1&&wave[2].RespawnedOwners.All(eligible.Contains)&&
                wave[1].RespawnedOwners.Concat(wave[2].RespawnedOwners).Distinct().Order().SequenceEqual(eligible.Order()));
            Check(ExpectedLabels[8],wave.SelectMany(x=>x.After).Where(x=>x.CharacterId==notReady.Id||x.CharacterId==offline.Id)
                .All(x=>x.TargetHp==0&&x.TargetGeneration==1&&x.RespawnCount==0));
            Check(ExpectedLabels[9],eligible.All(id=>RespawnOnly(wave[0].Before.Single(x=>x.CharacterId==id),wave[2].After.Single(x=>x.CharacterId==id)))&&
                wave[1].Before.Where(x=>!wave[1].RespawnedOwners.Contains(x.CharacterId)).All(x=>x==wave[1].After.Single(y=>y.CharacterId==x.CharacterId)));
            Check(ExpectedLabels[10],wave[3].RespawnedOwners.Length==0&&Same(wave[2].After,wave[3].After)&&wave[2].DiskSha256==wave[3].DiskSha256);
            bool wireMatches=true;var postRespawnRequestIds=new HashSet<string>();
            foreach(var owner in new[]{a,b,c})
            {
                Packet? received=null;CombatTestReply? outer=null;
                string rawFile="post-respawn-owner-"+owner.Id+".reply.json";
                string stateFile="post-respawn-owner-"+owner.Id+".json";
                var state=await f.State(owner,(packet,reply)=>
                {
                    received=packet;outer=reply;
                    // Exactly these three State RPCs retain original 2703 payloads.
                    File.WriteAllBytes(Path.Combine(output,rawFile),packet.Payload);
                    frameEvidence.Add(new{kind="post-respawn-state",characterId=owner.Id,lifecycleSequence=wave[2].Sequence,
                        packetIndex=owner.Wire.Observed.IndexOf(packet),opcode=packet.Opcode,requestOpcode=reply.RequestOpcode,
                        requestId=reply.RequestId,accepted=reply.Accepted,saved=reply.Saved,wasReplay=reply.WasReplay,
                        rawFile,payloadBytes=packet.Payload.Length,sha256=TcpFixture.Sha(packet.Payload),stateFile});
                });
                wireMatches&=received?.Opcode==CombatTestOp.Reply&&
                    outer is{Accepted:true,Saved:true,WasReplay:false,RequestOpcode:CombatTestOp.StateRequest}&&
                    postRespawnRequestIds.Add(outer.RequestId)&&Matches(state,wave[2].After.Single(x=>x.CharacterId==owner.Id))&&
                    state.Combat!.Events.Count(e=>e.Kind=="Respawn"&&e.TargetId==TcpFixture.TargetId)==1;
                Save(stateFile,state);
            }
            Check(ExpectedLabels[11],wireMatches);SnapshotFile(f,"three-ready-respawned");
            phase="genuine-reconnect-readiness";
            offline=await f.Reconnect(offline,false);
            var loginTicks=await f.Ticks(a,2);ticks.AddRange(loginTicks);
            Check(ExpectedLabels[12],(await f.Travel(offline)).Phase=="loading"&&loginTicks.All(t=>t.RespawnedOwners.Length==0)&&
                loginTicks[^1].After.Single(x=>x.CharacterId==offline.Id).TargetHp==0);
            var reconnectBefore=loginTicks[^1].After.Single(x=>x.CharacterId==offline.Id);
            var reconnectTicks=await f.ReadyWithTicks(offline,3);ticks.AddRange(reconnectTicks);
            var reconnectAfter=reconnectTicks[^1].After.Single(x=>x.CharacterId==offline.Id);
            Check(ExpectedLabels[13],RespawnOnly(reconnectBefore,reconnectAfter)&&reconnectTicks.SelectMany(t=>t.RespawnedOwners).Count(id=>id==offline.Id)==1&&
                Matches(await f.State(offline),reconnectAfter)&&Same(reconnectTicks[^2].After,reconnectTicks[^1].After));
            var lateBefore=reconnectTicks[^1].After.Single(x=>x.CharacterId==notReady.Id);
            var lateTicks=await f.ReadyWithTicks(notReady,3);ticks.AddRange(lateTicks);
            var lateAfter=lateTicks[^1].After.Single(x=>x.CharacterId==notReady.Id);
            Check(ExpectedLabels[14],RespawnOnly(lateBefore,lateAfter)&&lateTicks.SelectMany(t=>t.RespawnedOwners).Count(id=>id==notReady.Id)==1&&
                Matches(await f.State(notReady),lateAfter)&&Same(lateTicks[^2].After,lateTicks[^1].After));
            phase="old-intent-and-replay-fences";
            var old=deaths.Single(x=>x.Owner.Id==a.Id).Cast;
            var fresh=await f.State(a);var currentTarget=fresh.Combat!.Monsters.Single(m=>m.EntityId==TcpFixture.TargetId);
            var obsolete=await f.Intent(a,old.Intent with{ExpectedTargetRevision=currentTarget.Revision});byte[] beforeObsolete=f.Disk;
            var obsoleteReply=(await a.Wire.Call(CombatTestOp.Command,obsolete)).Json<CombatTestReply>();
            Check(ExpectedLabels[15],!obsoleteReply.Accepted&&obsoleteReply.Code=="combat_test_target_stale"&&beforeObsolete.SequenceEqual(f.Disk));
            var replay=(await a.Wire.Call(CombatTestOp.Command,old.Intent with{RequestId=Guid.NewGuid().ToString("N")})).Json<CombatTestReply>();
            Check(ExpectedLabels[16],replay.Accepted&&replay.Saved&&replay.WasReplay&&beforeObsolete.SequenceEqual(f.Disk)&&
                replay.State!.Combat!.Monsters.Single(m=>m.EntityId==TcpFixture.TargetId).Generation==currentTarget.Generation);
            SnapshotFile(f,"all-five-respawned");
            Owner[] credentials=f.Owners.ToArray();OwnerEvidence[] finalEvidence=await f.Snapshot(a);byte[] finalDisk=f.Disk;long finalNow=f.Clock.UnixMs;
            string save=f.Save;await f.DisposeAsync();f=null;
            phase="cold-business-server-reopen";
            f=new(root,maps,save,rules,deadline.Token,finalNow+1000);await f.Host.StartAsync();
            foreach(var prior in credentials){var restored=await f.Reconnect(prior,false);await f.Ready(restored);}
            var coldEvidence=await f.Snapshot(f.Owners[0]);
            Check(ExpectedLabels[17],Same(finalEvidence,coldEvidence)&&finalDisk.SequenceEqual(f.Disk)&&!f.Host.UnpublishedRecoveryRequired);
            var coldTicks=await f.Ticks(f.Owners[0],3,1000);ticks.AddRange(coldTicks);
            Check(ExpectedLabels[18],coldTicks.All(t=>t.RespawnedOwners.Length==0)&&Same(finalEvidence,coldTicks[^1].After)&&finalDisk.SequenceEqual(f.Disk));
            SnapshotFile(f,"cold-reopened");
            // Complete teardown before publishing a terminal pass.
            await f.DisposeAsync();
            f=null;
            phase="complete";
            Report(true);
            Console.WriteLine("PASS total="+passed.Count);
        }
        catch(Exception e){Report(false,e);Console.Error.WriteLine(e);Environment.ExitCode=1;}
        finally{if(f is not null)await f.DisposeAsync();}
    }
}
