using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static int checks,groups;
    private static readonly List<string> names=new();
    private static void Check(bool condition,string name)
    {if(!condition)throw new InvalidOperationException(name);checks++;names.Add(name);Console.WriteLine("PASS "+name);}
    private static string Bytes(WorldSnapshot s)=>JsonSerializer.Serialize(s);
    private static WorldCreation Fresh(uint seed=0,int level=1,int targetLevel=1)=>SyntheticWorld.CreateFresh(new(Guid.NewGuid(),1,1,Guid.NewGuid(),level,Guid.NewGuid(),targetLevel,seed));
    private static WorldAttackIntent Intent(SyntheticWorld w,Guid? id=null)
    {var s=w.Read();return new(id??Guid.NewGuid(),s.WorldId,s.MapId,s.MapEpoch,s.Target.Id,s.Revision,s.Owner.CombatRevision,s.OwnerMovementRevision,s.TargetGeneration,s.Target.CombatRevision,s.TargetPoseRevision);}
    private static void RejectUnchanged(SyntheticWorld w,SyntheticWorld.OwnerHandle? h,WorldAttackIntent? request,long time,string label)
    {string before=Bytes(w.Read());var r=w.Attack(h,request,time);Check(!r.Accepted&&r.Receipt is null&&!r.Replay,label+" rejects without receipt");Check(Bytes(w.Read())==before,label+" leaves complete state unchanged");}
    private static void Run()
    {
        {
            groups++;var x=Fresh();Check(x.Accepted&&x.World is not null&&x.Handle is not null,"fresh explicit synthetic world");
            var w=x.World!;var s=w.Read();Check(s.Owner.Hp==100&&s.Target.Hp==100&&s.Revision==0&&s.ProbabilitySeed==0,"fresh snapshot only once");
            var f=Fresh();RejectUnchanged(w,f.Handle,Intent(w),0,"foreign reference handle");RejectUnchanged(w,null,Intent(w),0,"missing owner");
            Check(!SyntheticWorld.CreateFresh(new(Guid.Empty,1,1,Guid.NewGuid(),1,Guid.NewGuid(),1,0)).Accepted,"empty world rejected");
            Check(!Fresh(level:21).Accepted,"unsupported temporary level rejected");
        }
        {
            groups++;var x=Fresh();var w=x.World!;var i=Intent(w);
            WorldAttackIntent[] variants=[i with{RequestId=Guid.Empty},i with{WorldId=Guid.NewGuid()},i with{MapId=2},i with{MapEpoch=2},
                i with{TargetId=Guid.NewGuid()},i with{ExpectedWorldRevision=1},i with{ExpectedOwnerCombatRevision=1},i with{ExpectedOwnerMovementRevision=2},
                i with{ExpectedTargetGeneration=2},i with{ExpectedTargetCombatRevision=1},i with{ExpectedTargetPoseRevision=2}];
            for(int n=0;n<variants.Length;n++)RejectUnchanged(w,x.Handle,variants[n],0,"scope field "+n);
            RejectUnchanged(w,x.Handle,null,0,"null request");RejectUnchanged(w,x.Handle,i,-1,"negative server time");RejectUnchanged(w,x.Handle,i,long.MaxValue,"overflow server time");
        }
        {
            groups++;var x=Fresh();var w=x.World!;var old=Intent(w);var s=w.Read();
            Check(w.ObserveOwnerMovement(x.Handle,s.Revision,s.OwnerMovementRevision,new(.5,0),0).Accepted,"trusted owner observation increments world");
            Check(w.Read().OwnerMovementRevision==2&&w.Read().Revision==1&&w.Read().ProbabilitySeed==0,"movement changes no RNG or HP");
            RejectUnchanged(w,x.Handle,old,0,"held intent before movement");
            s=w.Read();Check(!w.ObserveOwnerMovement(x.Handle,s.Revision,s.OwnerMovementRevision,new(double.NaN,0),0).Accepted,"NaN owner pose refused");
            Check(!w.ObserveOwnerMovement(x.Handle,s.Revision,s.OwnerMovementRevision,new(2,0),0).Accepted,"large owner step refused");
            Check(Bytes(w.Read())==Bytes(s),"invalid observations no mutation");
            old=Intent(w);s=w.Read();Check(w.ObserveTargetPose(x.Handle,s.Revision,s.TargetGeneration,s.Target.CombatRevision,s.TargetPoseRevision,new(1.5,0),1).Accepted,"trusted target pose observed");
            RejectUnchanged(w,x.Handle,old,1,"held intent before target pose");
            Check(w.Attack(x.Handle,Intent(w),1).Accepted,"fresh request after pose change admitted");
        }
        {
            groups++;var x=Fresh();var w=x.World!;var s=w.Read();
            Check(w.ObserveTargetPose(x.Handle,s.Revision,1,0,1,new(1.5,0),0).Accepted,"target at exact1.5 boundary");
            var hit=w.Attack(x.Handle,Intent(w),0);Check(hit.Accepted&&hit.Receipt!.Arithmetic.Damage==20,"range boundary included");
            var y=Fresh();w=y.World!;s=w.Read();Check(w.ObserveTargetPose(y.Handle,0,1,0,1,new(1.50001,0),0).Accepted,"target just outside range observed");
            RejectUnchanged(w,y.Handle,Intent(w),0,"outside1.5 range");
        }
        {
            groups++;var x=Fresh();var w=x.World!;var request=Intent(w);var hit=w.Attack(x.Handle,request,0);
            Check(hit.Accepted&&!hit.Replay&&hit.Receipt!.Arithmetic.Damage==20&&hit.Current.Target.Hp==80,"current HP reduced by actual formula20");
            Check(hit.Current.Revision==1&&hit.Current.Owner.CombatRevision==1&&hit.Current.Target.CombatRevision==1&&hit.Current.ReceiptCount==1,"HP/RNG/revisions/receipt replace together");
            string before=Bytes(w.Read());var replay=w.Attack(x.Handle,request,long.MinValue);
            Check(replay.Accepted&&replay.Replay&&replay.Receipt==hit.Receipt&&Bytes(w.Read())==before,"exact historical identity replays before new time gate");
            RejectUnchanged(w,x.Handle,request with{ExpectedWorldRevision=1},750,"same ID different content");
            RejectUnchanged(w,x.Handle,Intent(w),749,"server cooldown749");
            var second=w.Attack(x.Handle,Intent(w),750);Check(second.Accepted&&second.Current.Target.Hp==60&&second.Current.Revision==2,"750 boundary uses currentHP80 to60");
        }
        {
            groups++;var x=Fresh(12);var w=x.World!;var miss=w.Attack(x.Handle,Intent(w),0);
            Check(miss.Accepted&&miss.Receipt!.Arithmetic.Outcome==DamageOutcome.Miss&&miss.Receipt.Arithmetic.ProbabilityDraws==1,"accepted miss consumes one probability draw");
            Check(miss.Current.Target.Hp==100&&miss.Current.Target.CombatRevision==0&&miss.Current.TargetGeneration==1&&miss.Current.TargetPoseRevision==1,"miss preserves target life HP/combat/pose");
            Check(miss.Current.Owner.CombatRevision==1&&miss.Current.Revision==1&&miss.Current.OwnerReadyAtMilliseconds==750&&miss.Current.ReceiptCount==1,"miss still commits owner/RNG/cooldown/identity");
            RejectUnchanged(w,x.Handle,Intent(w),749,"miss enforces cooldown");
            var critical=Fresh(23);var c=critical.World!.Attack(critical.Handle,Intent(critical.World),0);
            Check(c.Accepted&&c.Receipt!.Arithmetic.Damage==30&&c.Receipt.Arithmetic.ProbabilityDraws==5,"known critical30 consumes five draws");
            var level=Fresh(0,2);var l=level.World!.Attack(level.Handle,Intent(level.World),0);Check(l.Accepted&&l.Receipt!.Arithmetic.Damage==23,"NEW level2 damage23");
        }
        {
            groups++;var x=Fresh();var w=x.World!;WorldAttackReceipt? lethal=null;int deaths=0;
            for(int n=0;n<5;n++){var r=w.Attack(x.Handle,Intent(w),n*750);Check(r.Accepted&&r.Receipt!.Arithmetic.Damage==20,"continuous hit "+n);if(r.Receipt!.TargetDied){deaths++;lethal=r.Receipt;}}
            Check(w.Read().Target.Hp==0&&deaths==1&&lethal is not null,"one death transition for current generation");
            RejectUnchanged(w,x.Handle,Intent(w),3750,"dead target new attack");var dead=w.Read();
            Check(!w.RespawnTarget(x.Handle,dead.Revision,dead.TargetGeneration,32999).Accepted,"respawn before30000 refused");
            Check(w.RespawnTarget(x.Handle,dead.Revision,dead.TargetGeneration,33000).Accepted,"respawn exact30000 admitted");var fresh=w.Read();
            Check(fresh.Target.Hp==100&&fresh.TargetGeneration==2&&fresh.Target.CombatRevision==6&&fresh.TargetPoseRevision==2,"respawn increments life/combat/pose but fresh target HP only");
            Check(fresh.Owner==dead.Owner&&fresh.ProbabilitySeed==dead.ProbabilitySeed&&fresh.ReceiptCount==5,"respawn preserves owner RNG and identity history");
            var replay=w.Attack(x.Handle,lethal!.Intent,33000);Check(replay.Replay&&replay.Receipt!.TargetDied&&Bytes(w.Read())==Bytes(fresh),"old lethal replay after respawn never kills new generation");
            var stale=Intent(w) with{ExpectedTargetGeneration=1};RejectUnchanged(w,x.Handle,stale,33000,"old generation with current world revision");
            var hit=w.Attack(x.Handle,Intent(w),33000);Check(hit.Accepted&&hit.Current.Target.Hp==80,"new generation accepts fresh identity using retained RNG");
        }
        {
            groups++;int clips=0;
            for(int a=1;a<=20;a++)for(int t=1;t<=20;t++)
            {
                var x=Fresh(23,a,t);var w=x.World!;var r=w.Attack(x.Handle,Intent(w),0);int hp=100+10*(t-1);
                int unbounded=Math.Max(1,Math.Max(0,(25+3*(a-1))-(5+t-1))*150/100);int expected=Math.Min(unbounded,hp);
                Check(r.Accepted&&r.Receipt!.Arithmetic.Damage==expected&&r.Current.Target.Hp==hp-expected,$"NEW level critical oracle {a}/{t}");
                Check(r.Receipt!.Arithmetic.Inputs.Length==27&&r.Receipt.Arithmetic.Inputs.All(n=>n.Origin==InputOrigin.NewTemporary&&n.Evidence.Length<=256),$"27 explicit NEW inputs {a}/{t}");
                if(unbounded>hp)clips++;
            }
            Check(clips==5,"five strictHP clips in400 critical pairs");
        }
        {
            groups++;for(int round=0;round<10;round++)
            {
                var x=Fresh();var w=x.World!;var first=Intent(w);var second=first with{RequestId=Guid.NewGuid()};
                var tasks=new[]{Task.Run(()=>w.Attack(x.Handle,first,0)),Task.Run(()=>w.Attack(x.Handle,second,0))};Task.WaitAll(tasks);
                Check(tasks.Count(t=>t.Result.Accepted)==1&&w.Read().Target.Hp==80&&w.Read().Revision==1,"two-task stale-world exclusion "+round);
                string before=Bytes(w.Read());var accepted=tasks.Single(t=>t.Result.Accepted).Result.Receipt!.Intent;
                var replay=Task.Run(()=>w.Attack(x.Handle,accepted,750)).Result;Check(replay.Replay&&Bytes(w.Read())==before,"winning identity remains replayable "+round);
            }
        }
    }
    public static int Main(string[] args)
    {
        string output=args.Length==1?args[0]:throw new ArgumentException("Explicit RESULT path required");bool passed=false;string? failure=null;
        try{Run();passed=true;}catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        var loaded=new[]{typeof(Program).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()});
        File.WriteAllText(output,JsonSerializer.Serialize(new{passed,groups,assertions=checks,names,failure,loaded,scope="Fresh in-memory synthetic world only. SingleCPU Task samples, not exhaustive race, authentication, persistent CAS, Host or real-game integration."},new JsonSerializerOptions{WriteIndented=true}));return passed?0:1;
    }
}
