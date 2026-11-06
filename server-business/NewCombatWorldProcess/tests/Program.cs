using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static int checks,groups;private static readonly List<string> names=new();private static readonly List<object> childResults=new();
    private static string fixtures="",app="";
    private static void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks++;names.Add(name);Console.WriteLine("PASS "+name);}
    private static string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    private static WorldReply Receive(Process p)
    {string? line=p.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();if(line is null)throw new IOException("child stdout ended");return WorldWire.Decode<WorldReply>(Encoding.UTF8.GetBytes(line),WorldWire.MaximumReplyBytes);}
    private static WorldReply Exchange(Process p,WorldRequest request)
    {p.StandardInput.WriteLine(Encoding.UTF8.GetString(WorldWire.Encode(request)));p.StandardInput.Flush();var r=Receive(p);Check(r.RequestId==request.RequestId&&r.Protocol==WorldWire.Protocol,"wire exact response identity");return r;}
    private static Process Start(params string[] arguments)
    {
        var psi=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};psi.ArgumentList.Add(app);foreach(string a in arguments)psi.ArgumentList.Add(a);return Process.Start(psi)??throw new InvalidOperationException("start failed");
    }
    private static void Finish(Process p,string tag)
    {p.StandardInput.Close();if(!p.WaitForExit(5000)){p.Kill(true);throw new InvalidOperationException("child timeout");}string stderr=p.StandardError.ReadToEnd();File.WriteAllText(Path.Combine(fixtures,tag+".stderr"),stderr);childResults.Add(new{tag,exit=p.ExitCode,stderr});Check(p.ExitCode==0,"service "+tag+" clean process exit");p.Dispose();}
    private static void Run()
    {
        groups++;Process first=Start("create",fixtures,"1","1","0",Path.Combine(fixtures,"service-create.witness.json"));WorldRequest oldMove,oldAttack;string path;WorldSnapshot current;
        try
        {
            var hello=Receive(first);Check(hello.Kind==WorldReplyKind.Snapshot&&hello.RequestId==Guid.Empty&&hello.Current!.Target.Hp==100,"real App creates fresh NEW world");current=hello.Current!;path=Path.Combine(fixtures,WorldJournal.DirectoryPrefix+current.WorldId.ToString("N"));
            oldMove=WorldWire.Request(current,WorldAction.Left);var move1=Exchange(first,oldMove);Check(move1.Kind==WorldReplyKind.Committed&&move1.Current!.OwnerPosition.X==-.5,"server computes first half-unit move");current=move1.Current!;
            Thread.Sleep(300);var move2=Exchange(first,WorldWire.Request(current,WorldAction.Left));Check(move2.Kind==WorldReplyKind.Committed&&move2.Current!.OwnerPosition.X==-1,"server computes second bounded move");current=move2.Current!;
            var outside=Exchange(first,WorldWire.Request(current,WorldAction.Attack));Check(outside.Kind==WorldReplyKind.VerifiedRejected&&outside.Current!.Target.Hp==100,"outside range attack no HP or RNG commit");
            Thread.Sleep(300);var right=Exchange(first,WorldWire.Request(current,WorldAction.Right));Check(right.Kind==WorldReplyKind.Committed&&right.Current!.OwnerPosition.X==-.5,"server returns to exact1.5 range");current=right.Current!;
            oldAttack=WorldWire.Request(current,WorldAction.Attack);var hit=Exchange(first,oldAttack);Check(hit.Kind==WorldReplyKind.Committed&&hit.Receipt!.AttackReceipt!.Arithmetic.Damage==20&&hit.Current!.Target.Hp==80,"actual service damage formula within same world");current=hit.Current!;
            var replayMove=Exchange(first,oldMove);Check(replayMove.Kind==WorldReplyKind.Replay&&replayMove.Receipt!.After.Revision==1&&replayMove.Current!.Revision==4&&replayMove.Current.Target.Hp==80,"historical move uses pre-operation snapshot not current position");
            var wrongDirection=Exchange(first,oldMove with{Action=WorldAction.Right});Check(wrongDirection.Kind==WorldReplyKind.VerifiedRejected&&wrongDirection.Receipt is null&&wrongDirection.Current!.Revision==4,"same movement ID opposite direction conflicts");
            var foreign=Exchange(first,WorldWire.Request(current,WorldAction.Attack) with{WorldId=Guid.NewGuid()});Check(foreign.Kind==WorldReplyKind.VerifiedRejected,"foreign world request refused");
            var secondLease=WorldService.Open(path);Check(!secondLease.Accepted&&secondLease.Service is null,"active process service lease excludes local second service");
            File.WriteAllText(Path.Combine(fixtures,"old-attack-request.json"),Encoding.UTF8.GetString(WorldWire.Encode(oldAttack)));File.WriteAllText(Path.Combine(fixtures,"old-move-request.json"),Encoding.UTF8.GetString(WorldWire.Encode(oldMove)));
        }
        finally{Finish(first,"create");}

        groups++;Process second=Start("open",path,Path.Combine(fixtures,"service-reopen.witness.json"));
        try
        {
            var hello=Receive(second);Check(hello.Current!.Target.Hp==80&&hello.Current.OwnerPosition.X==-.5&&hello.Current.Revision==4,"second real service preserves world HP pose and revision");
            var old=Exchange(second,oldAttack);Check(old.Kind==WorldReplyKind.Replay&&old.Current!.Target.Hp==80&&old.Current.Revision==4,"second process exact old attack uses persisted original time");
            var movement=Exchange(second,oldMove);Check(movement.Kind==WorldReplyKind.Replay&&movement.Current!.OwnerPosition.X==-.5,"second process original move remains correlated");
            Thread.Sleep(800);var hit=Exchange(second,WorldWire.Request(old.Current!,WorldAction.Attack));Check(hit.Kind==WorldReplyKind.Committed&&hit.Current!.Target.Hp==60&&hit.Current.OwnerPosition.X==-.5,"fresh attack after conservative reopen clock advances once");current=hit.Current!;
            var read=Exchange(second,WorldWire.Request(current,WorldAction.Read));Check(read.Kind==WorldReplyKind.Snapshot&&read.Current==current,"read current state without operation");
            second.StandardInput.WriteLine("{\"Unknown\":1}");second.StandardInput.Flush();var malformed=Receive(second);Check(malformed.Kind==WorldReplyKind.VerifiedRejected&&malformed.RequestId==Guid.Empty,"actual pipe malformed JSON refused without identity");
        }
        finally{Finish(second,"reopen");}

        groups++;var opened=WorldJournal.OpenExisting(path);Check(opened.Accepted&&opened.Current!.Revision==5&&opened.Current.Target.Hp==60,"five durable operations after two service processes");
        var revision=opened.Store!.ReadRevision(0);Check(revision.Accepted&&revision.Requested!.OwnerPosition.X==0&&revision.Requested.Target.Hp==100&&revision.Current!.Target.Hp==60,"historical revision0 separate from latest");
        Check(opened.Store.ReadRevision(2).Requested!.OwnerPosition.X==-1,"historical revision2 returns exact old position");
        Check(opened.Store.ReadRevision(6) is{Accepted:true,Requested:null},"verified future revision absence");Check(!opened.Store.ReadRevision(-1).Accepted,"negative historical revision refused");
        string copyParent=Path.Combine(fixtures,"corrupt-copy");Directory.CreateDirectory(copyParent);string copy=Path.Combine(copyParent,Path.GetFileName(path));Directory.CreateDirectory(copy);
        foreach(string f in Directory.GetFiles(path)){string target=Path.Combine(copy,Path.GetFileName(f));if(Path.GetFileName(f)=="writer.lock")File.WriteAllBytes(target,Array.Empty<byte>());else File.Copy(f,target,false);}
        var c=WorldJournal.OpenExisting(copy);Check(c.Accepted,"historical-query corruption clone starts valid");string tail=Path.Combine(copy,"00000000000000000005.json");File.WriteAllText(tail,File.ReadAllText(tail)+" ");var corrupt=c.Store!.ReadRevision(0);
        Check(!corrupt.Accepted&&corrupt.Requested is null&&corrupt.Current is null,"bad suffix blocks historical initial snapshot");

        groups++;var snapshot=opened.Current!;var r=WorldWire.Request(snapshot,WorldAction.Attack);byte[] bytes=WorldWire.Encode(r);Check(WorldWire.Decode<WorldRequest>(bytes,4096)==r,"canonical request roundtrip");
        foreach(string bad in new[]{Encoding.UTF8.GetString(bytes)+" ","{\"Protocol\":\"x\","+Encoding.UTF8.GetString(bytes)[1..],"{\"Hp\":999,"+Encoding.UTF8.GetString(bytes)[1..]})
        {bool denied=false;try{WorldWire.Decode<WorldRequest>(Encoding.UTF8.GetBytes(bad),4096);}catch(JsonException){denied=true;}Check(denied,"noncanonical duplicate or HP-injection wire refused");}
        foreach(string witness in Directory.GetFiles(fixtures,"*.witness.json"))
        {var entries=JsonDocument.Parse(File.ReadAllBytes(witness)).RootElement.EnumerateArray().ToArray();Check(entries.Length==6,"six actual App assembly witnesses");foreach(var e in entries)Check(Hash(e.GetProperty("path").GetString()!)==e.GetProperty("sha256").GetString(),"App witness disk SHA "+e.GetProperty("name").GetString());}
    }
    public static int Main(string[] args)
    {
        if(args.Length!=3)throw new ArgumentException("Explicit App DLL, fresh fixtures, RESULT required");app=Path.GetFullPath(args[0]);fixtures=Path.GetFullPath(args[1]);Directory.CreateDirectory(fixtures);bool passed=false;string? failure=null;
        try{Run();passed=true;}catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        var loaded=new[]{typeof(Program).Assembly,typeof(WorldService).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Hash(a.Location)});
        File.WriteAllText(args[2],JsonSerializer.Serialize(new{passed,groups,assertions=checks,names,failure,children=childResults,loaded,scope="Actual inherited-pipe local NEW service only; no client outbox, current game, real authority, hostile server or power-loss proof."},new JsonSerializerOptions{WriteIndented=true}));return passed?0:1;
    }
}
