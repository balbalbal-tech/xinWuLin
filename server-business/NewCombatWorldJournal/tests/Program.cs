using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static int checks,groups,created;
    private static readonly List<string> names=new();
    private static readonly List<object> children=new();
    private static string parent="";
    private static void Check(bool b,string name){if(!b)throw new InvalidOperationException(name);checks++;names.Add(name);Console.WriteLine("PASS "+name);}
    private static string Json<T>(T x)=>JsonSerializer.Serialize(x);
    private static string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static WorldJournal Fresh(uint seed=0)
    {
        var r=WorldJournal.CreateNew(parent,new(Guid.NewGuid(),1,1,Guid.NewGuid(),1,Guid.NewGuid(),1,seed));
        Check(r.Accepted&&r.Store is not null,"fresh create "+(++created));return r.Store!;
    }
    private static WorldCommand Attack(WorldSnapshot s,long time,Guid? id=null)
    {
        Guid key=id??Guid.NewGuid();var intent=new WorldAttackIntent(key,s.WorldId,s.MapId,s.MapEpoch,s.Target.Id,s.Revision,s.Owner.CombatRevision,s.OwnerMovementRevision,s.TargetGeneration,s.Target.CombatRevision,s.TargetPoseRevision);
        return new(key,s.WorldId,s.MapId,s.MapEpoch,WorldOperation.Attack,s.Revision,time,0,0,0,0,null,intent);
    }
    private static WorldCommand Move(WorldSnapshot s,double x,long time)=>new(Guid.NewGuid(),s.WorldId,s.MapId,s.MapEpoch,WorldOperation.OwnerMovement,s.Revision,time,s.OwnerMovementRevision,0,0,0,new(x,0),null);
    private static WorldCommand Pose(WorldSnapshot s,double x,long time)=>new(Guid.NewGuid(),s.WorldId,s.MapId,s.MapEpoch,WorldOperation.TargetPose,s.Revision,time,0,s.TargetGeneration,s.Target.CombatRevision,s.TargetPoseRevision,new(x,0),null);
    private static WorldCommand Respawn(WorldSnapshot s,long time)=>new(Guid.NewGuid(),s.WorldId,s.MapId,s.MapEpoch,WorldOperation.Respawn,s.Revision,time,0,s.TargetGeneration,0,0,null,null);
    private static WorldSnapshot Snapshot(WorldJournal store){var r=store.Read();if(!r.Accepted||r.Current is null)throw new InvalidOperationException(r.Code);return r.Current;}
    private static string Files(string root)=>Json(Directory.GetFiles(root).Order(StringComparer.Ordinal).Where(f=>Path.GetFileName(f)!="writer.lock").Select(f=>new{name=Path.GetFileName(f),sha=Hash(f)}).ToArray());
    private static int Commits(string root)=>Directory.GetFiles(root,"*.json").Count(x=>Path.GetFileName(x).Length==25);
    private static string Clone(string root,string tag)
    {string area=Path.Combine(parent,"clone-"+tag);Directory.CreateDirectory(area);string destination=Path.Combine(area,Path.GetFileName(root));Directory.CreateDirectory(destination);foreach(string f in Directory.GetFiles(root))File.Copy(f,Path.Combine(destination,Path.GetFileName(f)),false);return destination;}
    private static object[] Witness()=>new[]{typeof(Program).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}
        .Select(a=>(object)new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Hash(a.Location)}).ToArray();
    private static Process StartChild(string mode,string path,string commandPath,string witness)
    {
        var psi=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        foreach(string a in new[]{typeof(Program).Assembly.Location,"child",mode,path,commandPath,witness})psi.ArgumentList.Add(a);
        return Process.Start(psi)??throw new InvalidOperationException("child not started");
    }
    private static void EndChild(Process child,string mode,string prefix,int expected)
    {
        string stdout=child.StandardOutput.ReadToEnd(),stderr=child.StandardError.ReadToEnd();if(!child.WaitForExit(5000)){child.Kill(true);throw new InvalidOperationException("child timeout");}
        File.WriteAllText(prefix+".stdout",stdout);File.WriteAllText(prefix+".stderr",stderr);children.Add(new{mode,exit=child.ExitCode,stdout=prefix+".stdout",stderr=prefix+".stderr"});Check(child.ExitCode==expected,"child "+mode+" exit "+expected);child.Dispose();
    }
    private static int Child(string[] args)
    {
        string mode=args[1],root=args[2],commandPath=args[3],witness=args[4];File.WriteAllText(witness,Json(Witness()));
        var command=JsonSerializer.Deserialize<WorldCommand>(File.ReadAllText(commandPath))!;var opened=WorldJournal.OpenExisting(root);
        if(!opened.Accepted||opened.Store is null){Console.WriteLine(opened.Code);return 3;}
        if(mode=="before")StoreTestHooks.AfterStageFlushed=_=>Environment.Exit(94);
        if(mode=="after")StoreTestHooks.AfterPublished=_=>Environment.Exit(95);
        var r=opened.Store.ApplyTrusted(command);Console.WriteLine(Json(new{r.Outcome,r.Code}));return r.Accepted||r.Outcome==WorldStoreOutcome.LockUnavailable?0:4;
    }
    private static void Run()
    {
        groups++;var one=Fresh();var initial=Snapshot(one);string before=Files(one.StorePath);
        Check(!WorldJournal.CreateNew(parent,one.Definition).Accepted&&Files(one.StorePath)==before,"create never overwrites existing world");
        Check(!WorldJournal.OpenExisting(Path.Combine(parent,"old-save-canary")).Accepted,"old namespace refused without fallback");
        Check(!one.Read(Guid.Empty).Accepted,"empty lookup ID refused");

        groups++;var movement=Move(initial,.25,0);var moved=one.ApplyTrusted(movement);Check(moved.Accepted&&moved.Current!.Revision==1,"owner movement durable revision1");
        var pose=Pose(Snapshot(one),1.25,1);Check(one.ApplyTrusted(pose).Accepted,"target pose durable revision2");
        var attack=Attack(Snapshot(one),1);var hit=one.ApplyTrusted(attack);Check(hit.Accepted&&hit.Current!.Target.Hp==80&&hit.Current.Revision==3,"mixed history actual damage20 revision3");
        var reopened=WorldJournal.OpenExisting(one.StorePath);Check(reopened.Accepted&&Json(reopened.Current)==Json(hit.Current),"reopen recovers full mixed state");
        before=Files(one.StorePath);var replay=reopened.Store!.ApplyTrusted(movement);
        Check(replay.Outcome==WorldStoreOutcome.Replay&&replay.Receipt!.After.Revision==1&&replay.Current!.Revision==3,"historical movement receipt separate from current world");
        Check(Files(one.StorePath)==before,"movement replay no new files or RNG");
        var lookup=one.Read(attack.OperationId);Check(lookup.Accepted&&lookup.Receipt!.AttackReceipt!.Arithmetic.Damage==20&&lookup.Current!.Target.Hp==80,"full-chain attack lookup");

        groups++;before=Files(one.StorePath);WorldCommand[] invalid=[Move(Snapshot(one),.5,2) with{WorldId=Guid.NewGuid()},Move(Snapshot(one),.5,2) with{MapId=2},Move(Snapshot(one),.5,2) with{MapEpoch=2},attack with{OperationId=Guid.NewGuid()},attack with{ServerTime=750},Attack(Snapshot(one),2) with{Kind=(WorldOperation)99},Attack(Snapshot(one),2) with{Position=new(0,0)},Move(Snapshot(one),.5,0),Pose(Snapshot(one),1.5,2) with{TargetGeneration=2}];
        foreach(var command in invalid)Check(!one.ApplyTrusted(command).Accepted,"invalid shape stale scope or reused content rejected");
        Check(Files(one.StorePath)==before&&Snapshot(one).Revision==3,"all domain rejection leaves full disk prefix unchanged");

        groups++;var miss=Fresh(12);var missCommand=Attack(Snapshot(miss),0);var mr=miss.ApplyTrusted(missCommand);
        Check(mr.Accepted&&mr.Receipt!.AttackReceipt!.Arithmetic.Outcome==DamageOutcome.Miss&&mr.Current!.Target.Hp==100,"accepted miss is durable zero damage");
        var mo=WorldJournal.OpenExisting(miss.StorePath);Check(mo.Accepted&&mo.Current!.Revision==1&&mo.Current.OwnerReadyAtMilliseconds==750&&mo.Current.Target.CombatRevision==0,"miss reopens RNG cooldown without target mutation");
        Check(mo.Store!.ApplyTrusted(missCommand).Outcome==WorldStoreOutcome.Replay&&Commits(miss.StorePath)==1,"miss identity replay one commit");

        groups++;var death=Fresh();WorldCommand? lethal=null;
        for(int n=0;n<5;n++){var c=Attack(Snapshot(death),n*750);var r=death.ApplyTrusted(c);Check(r.Accepted&&r.Receipt!.AttackReceipt!.Arithmetic.Damage==20,"durable hit "+n);if(n==4)lethal=c;}
        Check(Snapshot(death).Target.Hp==0,"durable death at zero");var spawn=Respawn(Snapshot(death),33000);Check(death.ApplyTrusted(spawn).Accepted,"same chain durable respawn");
        var dopen=WorldJournal.OpenExisting(death.StorePath);Check(dopen.Accepted&&dopen.Current!.TargetGeneration==2&&dopen.Current.Target.Hp==100,"reopen retains new life");
        before=Files(death.StorePath);var old=dopen.Store!.ApplyTrusted(lethal);Check(old.Outcome==WorldStoreOutcome.Replay&&old.Receipt!.AttackReceipt!.TargetDied&&old.Current!.Target.Hp==100,"old lethal receipt never reapplied after process-style reopen");
        Check(Files(death.StorePath)==before&&dopen.Store.ApplyTrusted(spawn).Outcome==WorldStoreOutcome.Replay,"death and respawn replay add no records");
        Check(dopen.Store.ApplyTrusted(Attack(Snapshot(dopen.Store),33000)).Current!.Target.Hp==80,"new generation currentHP attack continues retained RNG");

        groups++;var locked=Fresh();var lc=Attack(Snapshot(locked),0);before=Files(locked.StorePath);
        using(var hold=new FileStream(Path.Combine(locked.StorePath,"writer.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))
        {Check(locked.ApplyTrusted(lc).Outcome==WorldStoreOutcome.LockUnavailable,"cooperative writer lock busy");Check(!locked.Read(lc.OperationId).Accepted,"locked lookup not false absence");}
        Check(Files(locked.StorePath)==before&&locked.ApplyTrusted(lc).Accepted,"lock release permits original ID");

        groups++;var pre=Fresh();var pc=Attack(Snapshot(pre),0);StoreTestHooks.AfterStageFlushed=_=>throw new IOException("test after stage");WorldStoreResult pr;
        try{pr=pre.ApplyTrusted(pc);}finally{StoreTestHooks.AfterStageFlushed=null;}
        Check(pr.Outcome==WorldStoreOutcome.Rejected&&pr.Receipt is null&&pr.Current is null,"prepublication IO failure no accepted state");
        Check(Directory.GetFiles(pre.StorePath,".pending-*.json").Length==1&&Commits(pre.StorePath)==0&&Snapshot(pre).Target.Hp==100,"rejected IO may retain pending evidence");
        Check(pre.ApplyTrusted(pc).Accepted&&Snapshot(pre).Target.Hp==80,"same ID retry publishes once after ignored pending");

        groups++;var post=Fresh();var qc=Attack(Snapshot(post),0);StoreTestHooks.AfterPublished=_=>throw new IOException("test after publication");WorldStoreResult qr;
        try{qr=post.ApplyTrusted(qc);}finally{StoreTestHooks.AfterPublished=null;}
        Check(qr.Outcome==WorldStoreOutcome.OutcomeUnknown&&qr.Receipt is null&&qr.Current is null,"postpublication IO is unknown without state");
        var qo=WorldJournal.OpenExisting(post.StorePath);Check(qo.Accepted&&qo.Current!.Target.Hp==80&&qo.Store!.ApplyTrusted(qc).Outcome==WorldStoreOutcome.Replay,"reopen resolves published identity once");

        groups++;foreach(string mode in new[]{"before","after"})
        {
            var crash=Fresh();var command=Attack(Snapshot(crash),0);string prefix=Path.Combine(parent,"child-"+mode);File.WriteAllText(prefix+".command.json",Json(command));
            var child=StartChild(mode,crash.StorePath,prefix+".command.json",prefix+".witness.json");EndChild(child,mode,prefix,mode=="before"?94:95);
            var open=WorldJournal.OpenExisting(crash.StorePath);Check(open.Accepted&&open.Current!.Target.Hp==(mode=="before"?100:80),"actual process "+mode+" recovery HP");
            var recovered=open.Store!.ApplyTrusted(command);Check(recovered.Outcome==(mode=="before"?WorldStoreOutcome.Committed:WorldStoreOutcome.Replay)&&recovered.Current!.Target.Hp==80,"actual process "+mode+" original command resolution");
            Check(Commits(crash.StorePath)==1,"actual process "+mode+" one committed operation");
        }

        groups++;string final=Path.Combine(one.StorePath,"00000000000000000003.json");
        foreach(string kind in new[]{"unknown","duplicate","noncanonical","truncated","badHash","gap","manifestSchema"})
        {
            string copy=Clone(one.StorePath,kind),file=Path.Combine(copy,Path.GetFileName(final));string body=File.ReadAllText(file);
            switch(kind)
            {
                case "unknown":File.WriteAllText(file,"{\"Unexpected\":1,"+body[1..]);break;
                case "duplicate":File.WriteAllText(file,"{\"Schema\":1,"+body[1..]);break;
                case "noncanonical":File.WriteAllText(file,body+" ");break;
                case "truncated":File.WriteAllText(file,body[..20]);break;
                case "badHash":File.WriteAllText(file,body.Replace("\"PayloadHash\":\"","\"PayloadHash\":\"0",StringComparison.Ordinal));break;
                case "gap":File.Move(Path.Combine(copy,"00000000000000000002.json"),Path.Combine(parent,"gap-preserved-record.json"),false);break;
                case "manifestSchema":string m=Path.Combine(copy,"manifest.json");File.WriteAllText(m,File.ReadAllText(m).Replace("\"Schema\":1","\"Schema\":999",StringComparison.Ordinal));break;
            }
            var o=WorldJournal.OpenExisting(copy);Check(!o.Accepted&&o.Current is null&&o.Store is null,"corrupt suffix/schema "+kind+" no partial state");
        }
        // Already-open read must also verify a corrupt suffix before returning an early receipt.
        string late=Clone(one.StorePath,"late");var lateOpen=WorldJournal.OpenExisting(late);Check(lateOpen.Accepted,"late corruption starts valid");
        string last=Path.Combine(late,Path.GetFileName(final));File.WriteAllText(last,File.ReadAllText(last)+" ");var bad=lateOpen.Store!.Read(movement.OperationId);
        Check(!bad.Accepted&&bad.Current is null&&bad.Receipt is null,"early receipt blocked by later corrupt suffix");

        groups++;var identity=Fresh();var s=Snapshot(identity);var mv=Move(s,.25,0);Check(identity.ApplyTrusted(mv).Accepted,"identity fixture movement");
        var conflict=Attack(Snapshot(identity),0,mv.OperationId);Check(!identity.ApplyTrusted(conflict).Accepted&&Commits(identity.StorePath)==1,"operation identity is shared across movement and attack kinds");
        var staleMove=mv with{OperationId=Guid.NewGuid()};Check(!identity.ApplyTrusted(staleMove).Accepted,"new identity cannot reuse stale movement revision");
    }
    public static int Main(string[] args)
    {
        if(args.Length==5&&args[0]=="child")return Child(args);
        if(args.Length!=2)throw new ArgumentException("Explicit fresh fixtures and RESULT paths required");parent=Path.GetFullPath(args[0]);Directory.CreateDirectory(parent);bool passed=false;string? failure=null;
        try{Run();passed=true;}catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        File.WriteAllText(args[1],JsonSerializer.Serialize(new{passed,groups,assertions=checks,created,names,failure,children,loaded=Witness(),scope="NEW synthetic world single local journal. Not current Host, authentication, old saves, power-loss or hostile filesystem safety."},new JsonSerializerOptions{WriteIndented=true}));return passed?0:1;
    }
}
