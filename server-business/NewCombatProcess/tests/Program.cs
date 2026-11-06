using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatJournal;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatProcess.Tests;

internal static class Runner
{
    private static int assertions;
    private static readonly List<string> cases=new(),checks=new();
    private static readonly List<object> children=new();
    private static string root="",app="",dotnet="";
    private static void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);assertions++;checks.Add(name);Console.WriteLine("PASS "+name);}
    private static string Parent(string name){string p=Path.Combine(root,name);Directory.CreateDirectory(p);return p;}
    private static Request Create(Guid id)=>new(Protocol.Version,id,Operation.Create,id,1,1,0);
    private static Request Attack(Guid id,ArenaSnapshot s)=>new(Protocol.Version,id,Operation.Attack,s.ScenarioId,
        ExpectedArenaRevision:s.Revision,ExpectedAttackerRevision:s.Actors[0].Revision,ExpectedTargetRevision:s.Actors[1].Revision);
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string Files(string path)=>JsonSerializer.Serialize(Directory.EnumerateFiles(path).Order().Select(p=>new{
        name=Path.GetFileName(p),length=new FileInfo(p).Length,hash=Path.GetFileName(p).EndsWith(".lock",StringComparison.Ordinal)?"lock-not-read":Hash(File.ReadAllBytes(p))}));
    private static void Throws(Action action,string name){bool threw=false;try{action();}catch(Exception){threw=true;}Check(threw,name);}
    private static async Task Case(string name,Func<Task> test){cases.Add(name);await test();}
    private static Process AppProcess(params string[] args)
    {
        var p=new ProcessStartInfo(dotnet){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
        p.ArgumentList.Add(app);foreach(string arg in args)p.ArgumentList.Add(arg);return Process.Start(p)!;
    }
    private static async Task<int> Finish(Process p,string name,Task<string>? capturedOutput=null)
    {
        Task<string> output=capturedOutput??p.StandardOutput.ReadToEndAsync(),error=p.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(10000);try{await p.WaitForExitAsync(timeout.Token);}catch{p.Kill(true);throw;}
        string stdout=await output,stderr=await error;File.WriteAllText(Path.Combine(root,name+".stdout.log"),stdout);File.WriteAllText(Path.Combine(root,name+".stderr.log"),stderr);
        int code=p.ExitCode;children.Add(new{name,exitCode=code,stdout,stderr});p.Dispose();return code;
    }
    private static object[] Loaded()=>new[]{typeof(Runner).Assembly,typeof(LocalService).Assembly,typeof(JournalStore).Assembly,typeof(TestArena).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}
        .Select(a=>(object)new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Hash(File.ReadAllBytes(a.Location))}).ToArray();
    public static async Task<int> Main(string[] args)
    {
        if(args.Length>0&&args[0] is "crash-before" or "crash-after" or "race")return global::Program.Main(args);
        bool passed=false;string? failure=null;
        try
        {
            if(args.Length!=4)throw new ArgumentException("repository fixture result app_paths_required");
            root=Path.GetFullPath(args[1]);app=Path.GetFullPath(args[3]);dotnet=Environment.ProcessPath!;Directory.CreateDirectory(root);
            await Case("original_journal_suite_same_source_new_lookup_build",()=>
            {
                int exit=global::Program.Main(new[]{args[0],Parent("journal-regression"),Path.Combine(root,"journal-regression-result.json")});
                Check(exit==0,"prior14group193assertion_journal_regression_passed");return Task.CompletedTask;
            });
            await Case("verified_receipt_lookup_is_readonly_and_current",()=>
            {
                Guid scenario=Guid.NewGuid(),a=Guid.NewGuid(),b=Guid.NewGuid(),id=Guid.NewGuid();var opened=JournalStore.CreateNew(Parent("lookup"),new(scenario,a,1,b,1,0));var s=opened.Store!;
                string disk=Files(s.StorePath);var absent=s.ReadReceipt(id);Check(absent.Accepted&&absent.Receipt is null&&absent.Snapshot!.Revision==0&&disk==Files(s.StorePath),"verified_absence_without_write");
                Check(!s.ReadReceipt(Guid.Empty).Accepted,"empty_lookup_id_rejected");
                var first=new AttackCommand(id,scenario,a,b,0,0,0,0);Check(s.Attack(first).Accepted,"lookup_first_commit");
                Check(s.Attack(new(Guid.NewGuid(),scenario,a,b,1,1,1,750)).Accepted,"lookup_second_commit");disk=Files(s.StorePath);
                var r=s.ReadReceipt(id);Check(r.Accepted&&r.Receipt!.Command==first&&r.Receipt.Arithmetic.HpAfter==80&&r.Snapshot!.Actors[1].CurrentHp==60,"old_receipt_with_current_same_prefix_state");
                Check(disk==Files(s.StorePath),"lookup_does_not_mutate_seed_or_files");
                using(var held=new FileStream(Path.Combine(s.StorePath,"writer.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))
                    Check(!s.ReadReceipt(id).Accepted,"lookup_obeys_writer_lock");
                string file=Path.Combine(s.StorePath,"00000000000000000002.json");byte[] bytes=File.ReadAllBytes(file);File.WriteAllText(file,"bad");
                try{var bad=s.ReadReceipt(id);Check(!bad.Accepted&&bad.Receipt is null&&bad.Snapshot is null,"later_corruption_never_returns_earlier_partial_receipt");}finally{File.WriteAllBytes(file,bytes);}
                return Task.CompletedTask;
            });
            await Case("bounded_strict_protocol_and_no_client_damage_fields",async()=>
            {
                var request=Create(Guid.NewGuid());byte[] good=Protocol.Encode(request);Check(Protocol.Decode<Request>(good,4096)==request,"canonical_request_roundtrip");
                string text=System.Text.Encoding.UTF8.GetString(good);
                foreach(string invalid in new[]{text[..^1]+",\"Damage\":999}",text[..^1]+",\"Version\":1}",text+" "})Throws(()=>Protocol.Decode<Request>(System.Text.Encoding.UTF8.GetBytes(invalid),4096),"strict_protocol_rejects_altered_shape");
                Check(!Protocol.ShapeValid(request with{Version=2})&&!Protocol.ShapeValid(request with{FirstLevel=21}),"version_and_NEW_level_domain");
                bool oversize=false;try{await Protocol.ReadLine(new MemoryStream(new byte[4097]),4096);}catch(InvalidDataException){oversize=true;}Check(oversize,"bounded_line_rejects_without_unbounded_buffer");
            });
            await Case("real_service_input_clock_replay_and_current_hp",async()=>
            {
                string parent=Parent("normal-service"),witness=Path.Combine(root,"normal-service.witness.json");using var pipe=PipeClient.Start(dotnet,app,parent,"--witness",witness);
                Guid scenario=Guid.NewGuid();var created=await pipe.Exchange(Create(scenario));Check(created?.Kind==ReplyKind.Created&&created.Snapshot!.Actors[1].CurrentHp==100,"separate_process_owns_creation");
                Request first=Attack(Guid.NewGuid(),created!.Snapshot!);var hit=await pipe.Exchange(first);
                Check(hit?.Kind==ReplyKind.Committed&&hit.Receipt!.Arithmetic.Damage==20&&hit.Snapshot!.Actors[1].CurrentHp==80,"separate_process_computes_and_persists20");
                var replay=await pipe.Exchange(first);Check(replay?.Kind==ReplyKind.Replay&&replay.Snapshot!.Revision==1,"wire_duplicate_replays_once");
                var conflict=await pipe.Exchange(first with{ExpectedTargetRevision=1});Check(conflict?.Kind==ReplyKind.Rejected&&conflict.Code=="request_identity_conflict","wire_id_conflict_rejected");
                var pending=await pipe.Exchange(Attack(Guid.NewGuid(),hit!.Snapshot!));Check(pending?.Kind==ReplyKind.Rejected&&pending.Code=="cooldown_pending","service_elapsed_clock_not_client_timestamp");
                await Task.Delay(800);var next=await pipe.Exchange(Attack(Guid.NewGuid(),hit.Snapshot!));Check(next?.Kind==ReplyKind.Committed&&next.Snapshot!.Actors[1].CurrentHp==60,"elapsed_service_clock_admits_next_action");
                var createReplay=await pipe.Exchange(Create(scenario));Check(createReplay?.Kind==ReplyKind.Replay&&createReplay.Snapshot!.Actors[1].CurrentHp==60,"creation_retry_does_not_reset_HP");
            });
            await Case("durable_outbox_and_service_process_acknowledgment_loss",async()=>
            {
                foreach(bool after in new[]{false,true})
                {
                    string tag=after?"after-publish":"before-publish",parent=Parent(tag);Request retained;Guid scenario=Guid.NewGuid();
                    using(var outbox=ClientOutbox.OpenOrCreate(parent))
                    using(var pipe=PipeClient.Start(dotnet,app,parent,after?"--test-exit-after-attack":"--test-exit-before-attack","--witness",Path.Combine(root,tag+".witness.json")))
                    {
                        var create=Create(scenario);outbox.Prepare(create);Reply c=(await pipe.Exchange(create))!;outbox.Acknowledge(c);
                        retained=Attack(Guid.NewGuid(),c.Snapshot!);outbox.Prepare(retained);Reply? missing=await pipe.Exchange(retained);
                        Check(missing is null&&pipe.ExitCode==(after?91:90),"intentional_service_exit_"+(after?91:90));children.Add(new{name=tag,exitCode=pipe.ExitCode});
                        Check(outbox.Pending==retained,"unacknowledged_original_intent_remains");Throws(()=>outbox.Prepare(Create(Guid.NewGuid())),"cannot_replace_unresolved_intent");
                    }
                    using(var restored=ClientOutbox.OpenOrCreate(parent))
                    using(var restarted=PipeClient.Start(dotnet,app,parent,"--witness",Path.Combine(root,tag+"-restart.witness.json")))
                    {
                        Check(restored.Pending==retained,"client_restart_preserves_exact_request");
                        var opened=await restarted.Exchange(new(1,Guid.NewGuid(),Operation.Open,scenario));Check(opened?.Snapshot?.Actors[1].CurrentHp==(after?80:100),"service_restart_distinguishes_published_prefix");
                        var reply=await restarted.Exchange(restored.Pending!);Check(reply?.Kind==(after?ReplyKind.Replay:ReplyKind.Committed)&&reply.Receipt!.Command.CommandId==retained.RequestId,"retry_resolves_original_id_without_client_time");
                        Check(reply!.Snapshot!.Actors[1].CurrentHp==80&&reply.Snapshot.Revision==1,"exactly_one_damage_after_restarts");restored.Acknowledge(reply);Check(restored.Pending is null,"terminal_verified_reply_acks_outbox");
                    }
                }
            });
            await Case("actual_client_exit_after_service_reply_before_outbox_ack",async()=>
            {
                string parent=Parent("client-exit"),witness=Path.Combine(root,"client-exit.witness.json");var p=AppProcess("test-client-exit-after-reply",parent,witness);p.StandardInput.Close();
                Check(await Finish(p,"client-exit")==92,"intentional_client_exit92");
                using var outbox=ClientOutbox.OpenOrCreate(parent);Request pending=outbox.Pending!;Check(pending.Operation==Operation.Attack,"actual_client_restart_finds_pending_attack");
                using var service=PipeClient.Start(dotnet,app,parent,"--witness",Path.Combine(root,"client-exit-restart.witness.json"));
                var opened=await service.Exchange(new(1,Guid.NewGuid(),Operation.Open,pending.ScenarioId));Check(opened!.Snapshot!.Actors[1].CurrentHp==80,"client_crash_does_not_roll_back_server_commit");
                var replay=await service.Exchange(pending);Check(replay?.Kind==ReplyKind.Replay&&replay.Snapshot!.Actors[1].CurrentHp==80,"client_crash_retry_is_historical");outbox.Acknowledge(replay!);
            });
            await Case("outbox_refuses_overwrite_unknown_ack_conflicts_and_corruption",()=>
            {
                string parent=Parent("outbox-guards");using(var box=ClientOutbox.OpenOrCreate(parent))
                {
                    var request=Create(Guid.NewGuid());box.Prepare(request);string files=Files(box.RootPath);
                    Throws(()=>box.Acknowledge(new(1,request.RequestId,request.Operation,request.ScenarioId,ReplyKind.Unknown,"uncertain")),"unknown_reply_does_not_clear_outbox");
                    Throws(()=>box.Acknowledge(new(1,Guid.NewGuid(),request.Operation,request.ScenarioId,ReplyKind.Created,"wrong")),"mismatched_reply_rejected");Check(Files(box.RootPath)==files,"rejected_ack_has_no_disk_write");
                    box.Acknowledge(new(1,request.RequestId,request.Operation,request.ScenarioId,ReplyKind.Rejected,"test_known_rejection"));files=Files(box.RootPath);
                    Throws(()=>box.Prepare(request),"duplicate_client_request_rejected_before_write");Check(Files(box.RootPath)==files,"duplicate_does_not_corrupt_outbox");
                    Throws(()=>ClientOutbox.OpenOrCreate(parent).Dispose(),"second_live_outbox_owner_rejected");
                }
                string manifest=Path.Combine(parent,ClientOutbox.DirectoryName,"manifest.json");byte[] old=File.ReadAllBytes(manifest);File.WriteAllText(manifest,"broken");
                try{Throws(()=>ClientOutbox.OpenOrCreate(parent).Dispose(),"corrupt_outbox_never_defaults_to_empty");Check(File.ReadAllText(manifest)=="broken","corrupt_outbox_not_repaired");}finally{File.WriteAllBytes(manifest,old);}
                string foreign=Parent("foreign-outbox"),path=Path.Combine(foreign,ClientOutbox.DirectoryName);Directory.CreateDirectory(path);File.WriteAllText(Path.Combine(path,"canary"),"synthetic foreign data");string before=Files(path);
                Throws(()=>ClientOutbox.OpenOrCreate(foreign).Dispose(),"foreign_existing_directory_not_adopted");Check(Files(path)==before,"foreign_canary_unchanged");return Task.CompletedTask;
            });
            await Case("interactive_client_runs_real_child_service",async()=>
            {
                string parent=Parent("interactive");var p=AppProcess("client",parent);
                var firstCommitted=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                async Task<string> Capture()
                {
                    var text=new System.Text.StringBuilder();
                    while(await p.StandardOutput.ReadLineAsync() is { } line)
                    {text.AppendLine(line);if(line.StartsWith("Committed attack:",StringComparison.Ordinal))firstCommitted.TrySetResult();}
                    return text.ToString();
                }
                Task<string> captured=Capture();bool finished=false;
                try
                {
                    await p.StandardInput.WriteLineAsync("new 1 1 0");await p.StandardInput.WriteLineAsync("a");await p.StandardInput.FlushAsync();
                    await firstCommitted.Task.WaitAsync(TimeSpan.FromSeconds(5));await Task.Delay(800);
                    await p.StandardInput.WriteLineAsync("a");await p.StandardInput.WriteLineAsync("quit");p.StandardInput.Close();
                    int exit=await Finish(p,"interactive",captured);finished=true;Check(exit==0,"interactive_client_exit0");
                }
                finally{if(!finished){if(!p.HasExited){p.Kill(true);p.WaitForExit();}p.Dispose();}}
                using var box=ClientOutbox.OpenOrCreate(parent);Check(box.Pending is null&&box.LastReply!.Snapshot!.Actors[1].CurrentHp==60&&box.LastReply.Snapshot.Revision==2,"interactive_two_server_attacks_persist_HP60");
                string text=File.ReadAllText(Path.Combine(root,"interactive.stdout.log"));Check(text.Contains("damage 20")&&text.Contains("existing game25/27"),"interactive_output_labels_real_receipt_and_NEW_scope");
            });
            await Case("service_loaded_binary_witnesses",()=>
            {
                string[] witnesses=Directory.GetFiles(root,"*.witness.json");Check(witnesses.Length==7,"seven_explicit_app_process_witnesses");
                foreach(string f in witnesses){using var doc=JsonDocument.Parse(File.ReadAllBytes(f));Check(doc.RootElement.GetArrayLength()==6,"six_service_assemblies_recorded");foreach(var a in doc.RootElement.EnumerateArray())Check(Hash(File.ReadAllBytes(a.GetProperty("path").GetString()!))==a.GetProperty("sha256").GetString(),"child_persisted_hash_matches_witness");}
                return Task.CompletedTask;
            });
            passed=true;
        }
        catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        var result=new{passed,cases=cases.Count,assertions,names=cases,checks,children,failure,loaded=Loaded(),scope="NEW trusted local stdin/stdout child service and synthetic stores only; no Host/old saves/network ports/authentication/power-loss proof."};
        string json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});Console.WriteLine(json);if(args.Length==4)File.WriteAllText(args[2],json+Environment.NewLine);return passed?0:1;
    }
}
