using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.MomentumGeneral;
using Recovered.GS.Configuration;
using Rule=Jianxia2.Server.GS.MomentumGeneral.New_OwnedMomentumGeneralRule;
using Outcome=Jianxia2.Server.GS.MomentumGeneral.New_MomentumGeneralOutcome;
internal static class Program
{
    static int checks;
    static byte[] A(string text)=>Encoding.ASCII.GetBytes(text);
    static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    static void Check(bool value,string message){checks++;if(!value)throw new Exception("FAIL: "+message);}
    static void Reject<T>(Action action,string message) where T:Exception
    {try{action();}catch(T){checks++;return;}catch(Exception e){throw new Exception("Wrong exception: "+message,e);}throw new Exception("Expected rejection: "+message);}
    static readonly string[] Keys={"ChangeWhenKillPlayerTimes","ChangeWhenKillNpcTimes","ChangeWhenKillBossTimes","ChangeWhenKilledByPlayerTimes","ChangeWhenKilledByNpcTimes","ChangeWhenKilledByBossTimes","IncreaseOnlineCycSec","DecreaseOfflineCycSec"};
    static string Key(int i)=>Keys[i];
    static byte[] Complete(int seed=100)
    {
        var s=new StringBuilder("[General]\n");
        for(int i=0;i<8;i++)s.Append(Key(i)).Append('=').Append(seed+i).Append(i<6?","+(seed+20+i):"").Append('\n');
        return A(s.ToString());
    }
    static int[] Values(int seed=100)=>Enumerable.Range(seed,6).Concat(Enumerable.Range(seed+20,6)).Concat(new[]{seed+6,seed+7}).ToArray();
    static void Equal(Rule rule,int[] wanted,string label)
    {
        var actual=rule.Recovered_CopyDwords();Check(actual.Length==14,"exact 14 dwords");
        for(int i=0;i<14;i++)Check(actual[i]==wanted[i],label+" offset "+(i*4));
        byte[] bytes=new byte[56],expected=new byte[56];for(int i=0;i<14;i++){BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(i*4),rule.Recovered_ReadDword(i*4));BinaryPrimitives.WriteInt32LittleEndian(expected.AsSpan(i*4),wanted[i]);}
        Check(bytes.SequenceEqual(expected),label+" full 56-byte logical result");
    }
    static void ConstructorAndLifetime()
    {
        foreach(int poison in new[]{int.MinValue,-1729,-1,0x12121212,int.MaxValue})
        {
            var f=new MomentumGeneralFaults{Poison=poison};var rule=Rule.Construct(f);Check(rule.ExecutedClearSteps==3,"3 actual clear steps");
            Check(f.ConstructorSnapshots.Count==4,"4 actual stage snapshots");
            for(int stage=0;stage<4;stage++)for(int i=0;i<14;i++)
                Check(f.ConstructorSnapshots[stage][i]==(i<(stage==3?14:stage*6)?0:poison),"ordered constructor clear footprint");
            Equal(rule,new int[14],"fresh actual zeros");var view=rule.Recovered_BorrowView();var copy=view.CopyDwords();copy[0]=999;
            Check(view.ReadDword(0)==0,"defensive snapshot");int[] backing=f.RetainedBacking!;backing[3]=711;
            Check(view.ReadDword(12)==711,"view reads actual same owner backing");rule.Dispose();
            Check(backing.All(x=>x==0)&&rule.BackingForTest is null,"physical clear then drop despite retained view");
            Reject<ObjectDisposedException>(()=>view.ReadDword(0),"retained view invalidated");Reject<ObjectDisposedException>(()=>view.CopyDwords(),"retained view snapshot invalidated");
            Reject<ObjectDisposedException>(()=>rule.Recovered_ApplyGeneralAtA8d446(new KIniFile([])),"disposed apply");rule.Dispose();Check(rule.Recovered_ObserveLastAttempt().Outcome==Outcome.Disposed,"idempotent disposal");
            for(int fail=0;fail<=3;fail++)
            {
                var broken=new MomentumGeneralFaults{Poison=poison,FailConstructionStage=fail};
                Reject<MomentumGeneralInjectedFailure>(()=>Rule.Construct(broken),"partial constructor failure");
                Check(broken.RetainedBacking!.All(x=>x==0)&&broken.RetainedRule!.BackingForTest is null,"failed construction genuinely clears/drops");
                Check(!broken.RetainedRule!.ConstructedForTest,"failed construction never published constructed state");
                Reject<ObjectDisposedException>(()=>broken.RetainedRule!.Recovered_ReadDword(0),"failed retained owner invalid");
            }
        }
        var allocation=new MomentumGeneralFaults{FailAllocation=true};Reject<MomentumGeneralInjectedFailure>(()=>Rule.Construct(allocation),"NEW allocation boundary failure");Check(allocation.RetainedBacking is null,"no acquired backing before allocation");
        using var r=Rule.Recovered_ConstructAtA940d0();foreach(int offset in new[]{-4,-1,1,2,55,56,int.MaxValue})Reject<ArgumentOutOfRangeException>(()=>r.Recovered_ReadDword(offset),"logical offset guard");
    }
    static void RepeatedAndPartial()
    {
        using var rule=Rule.Recovered_ConstructAtA940d0();var view=rule.Recovered_BorrowView();var result=rule.Recovered_ApplyGeneralAtA8d446(new KIniFile(Complete()));
        Check(result.Outcome==Outcome.GeneralStageCompleted&&result.CompletedQueries==8&&result.ReturnedStatusBits==255,"all eight returned");
        Check(!result.WholeMomentumLoaderCompleted&&!result.OriginalGlobalPublicationExecuted,"no full loader/global claim");Equal(rule,Values(),"initial values");
        int[] expected=Values();expected[12]=expected[13]=0;
        result=rule.Recovered_ApplyGeneralAtA8d446(new KIniFile("[Other]\np=99"u8.ToArray()));
        Check(result.Outcome==Outcome.GeneralStageCompleted&&result.CompletedQueries==8&&result.ReturnedStatusBits==0,"missing still executes8, scalar defaults write0");Equal(rule,expected,"missing retains actual pair priors");
        result=rule.Recovered_ApplyGeneralAtA8d446(new KIniFile(A("[General]\n"+Key(2)+"=77\n"+Key(6)+"=800")));
        expected[2]=77;expected[12]=800;Check(result.ReturnedStatusBits==64,"no comma returns0 despite first write");Equal(rule,expected,"no comma preserves real second prior");Check(view.ReadDword(8)==77,"retained view sees same object update");
        var raw=Complete(300);var ini=new KIniFile(raw);Array.Fill(raw,(byte)0);rule.Recovered_ApplyGeneralAtA8d446(ini);Equal(rule,Values(300),"defensive INI input ownership");
        var before=rule.Recovered_ObserveLastAttempt();Reject<ArgumentNullException>(()=>rule.Recovered_ApplyGeneralAtA8d446(null!),"null ini precondition");Check(rule.Recovered_ObserveLastAttempt()==before,"invalid precondition retains previous summary");
        rule.Recovered_ApplyGeneralAtA8d446(ini);Equal(rule,Values(300),"repeated same ini");
    }
    static void QueryOrderAndFailures()
    {
        for(int fail=0;fail<8;fail++)foreach(bool after in new[]{false,true})
        {
            using var rule=Rule.Recovered_ConstructAtA940d0();rule.Recovered_ApplyGeneralAtA8d446(new KIniFile(Complete(500)));int[] expected=Values(500),next=Values(900);
            var f=new MomentumGeneralFaults{FailBeforeQuery=after?-1:fail,FailAfterQuery=after?fail:-1};
            Reject<MomentumGeneralInjectedFailure>(()=>rule.Apply(new KIniFile(Complete(900)),f),"per-query NEW failure");
            int completed=fail+(after?1:0);
            for(int i=0;i<completed;i++){expected[i<6?i:i+6]=next[i<6?i:i+6];if(i<6)expected[i+6]=next[i+6];}
            var o=rule.Recovered_ObserveLastAttempt();Check(o.Outcome==Outcome.NewInjectedTestFailure&&o.CompletedQueries==completed&&o.CurrentQueryIndex==fail,"exact failure prefix count");Equal(rule,expected,"query order prior preservation");
            Check(f.QuerySnapshots.Count==completed,"completed actual query snapshots");
            for(int i=0;i<completed;i++)for(int j=0;j<14;j++)
            {int query=j<6?j:j<12?j-6:j-6;Check(f.QuerySnapshots[i][j]==(query<=i?next[j]:Values(500)[j]),"source query sequence");}
            rule.Recovered_ApplyGeneralAtA8d446(new KIniFile([]));for(int i=0;i<12;i++)Check(rule.Recovered_ReadDword(i*4)==expected[i],"failed prefix is next actual prior");
        }
        foreach(int query in Enumerable.Range(0,8))foreach(bool firstBad in new[]{false,true})
        {
            using var rule=Rule.Recovered_ConstructAtA940d0();rule.Recovered_ApplyGeneralAtA8d446(new KIniFile(Complete(10)));int[] expected=Values(10);string bad=query<6?(firstBad?"2147483648,777":"666,2147483648"):"2147483648";
            string text="[General]\n";for(int i=0;i<8;i++)text+=Key(i)+"="+(i==query?bad:(i<6?"91,92":"93"))+"\n";
            var o=rule.Recovered_ApplyGeneralAtA8d446(new KIniFile(A(text)));
            for(int i=0;i<query;i++){expected[i<6?i:i+6]=i<6?91:93;if(i<6)expected[i+6]=92;}
            if(query<6&&firstBad)expected[query+6]=777;
            Check(o.Outcome==Outcome.NewGetterDomainRejected&&o.CompletedQueries==query&&o.CurrentQueryIndex==query,"domain failure prefix");Equal(rule,expected,"actual second write preserved on first overflow");
            if(query<6&&firstBad)Check(o.NewFailure!.Contains("after second output write"),"explicit partial pair source prefix");
        }
        using var high=Rule.Recovered_ConstructAtA940d0();high.Recovered_ApplyGeneralAtA8d446(new KIniFile(Complete()));
        byte[] value=A("[General]\n"+Key(0)+"=").Concat(new byte[]{255,44,49,50}).ToArray();var refusal=high.Recovered_ApplyGeneralAtA8d446(new KIniFile(value));Check(refusal.Outcome==Outcome.NewGetterDomainRejected&&high.Recovered_ReadDword(24)==12&&high.Recovered_ReadDword(0)==100,"nonASCII first rejected after actual second write");
    }
    static Recovered_GsFileSource Loose(byte[] raw)=>new([],new[]{new Recovered_LooseMemoryFile(Rule.OriginalPath,raw,"synthetic-original-path")});
    static Recovered_KapkArchive Package(byte[] content,bool corrupt=false)
    {
        int index=32+content.Length;byte[] b=new byte[index+16];"KAPK"u8.CopyTo(b);
        void Put(int p,uint n)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(p),n);
        Put(4,1);Put(8,(uint)index);Put(12,32);content.CopyTo(b,32);Put(index,Recovered_KapkArchive.FilenameHash(Rule.OriginalPath));Put(index+4,32);Put(index+8,corrupt?3U:(uint)content.Length);Put(index+12,(uint)content.Length|(corrupt?Recovered_KapkArchive.CompressedMethod:0));Put(16,Recovered_KapkArchive.Crc32(b.AsSpan(index)));return new(b);
    }
    static void FilePathsAndResources()
    {
        using var rule=Rule.Recovered_ConstructAtA940d0();rule.Recovered_ApplyGeneralAtA8d446(new KIniFile(Complete(70)));var before=rule.Recovered_CopyDwords();
        Check(rule.New_ReadGeneralFromFileSource(new([],[])).Outcome==Outcome.UnobservedFixedPath,"missing observation not native open failure");Equal(rule,before,"unobserved unchanged");
        foreach(byte[] bad in new[]{new byte[]{0},A("[General]\nAcceptedKeyWithoutEquals")})
        {
            var f=new MomentumGeneralFaults();var o=rule.Read(Loose(bad),f);Check(o.Outcome==Outcome.NewSelectedIniRejected&&o.CompletedQueries==0,"malformed file rejected before queries");Check(f.RetainedReadBytes!.All(x=>x==0),"rejected raw read buffer cleared");Equal(rule,before,"bad ini preserves prior");
        }
        var corrupt=new Recovered_GsFileSource(new[]{new Recovered_PakMount(0,"corrupt",Package([0],true)),new Recovered_PakMount(1,"later-valid",Package(Complete(900)))},[]);
        Check(rule.New_ReadGeneralFromFileSource(corrupt).Outcome==Outcome.NewSelectedDecodeRejected,"first decode error no later fallback");Equal(rule,before,"decode failure unchanged");
        var f2=new MomentumGeneralFaults();byte[] opened=Complete(650);var source=Loose(opened);Array.Fill(opened,(byte)0);var good=rule.Read(source,f2);
        Check(good.Outcome==Outcome.GeneralStageCompleted&&good.Origin!.SourceId=="synthetic-original-path"&&good.OpenedSha256==Sha(Complete(650)),"actual Files bytes and origin");Check(f2.RetainedReadBytes!.All(x=>x==0),"successful owned read buffer clear");Equal(rule,Values(650),"actual selected bytes flow to state");
        var partial=new MomentumGeneralFaults();byte[] partialBytes=A("[General]\n"+Key(0)+"=2147483648,788\n");var no=rule.Read(Loose(partialBytes),partial);
        Check(no.Outcome==Outcome.NewGetterDomainRejected&&no.CompletedQueries==0&&rule.Recovered_ReadDword(24)==788&&rule.Recovered_ReadDword(0)==650,"file getter rejection retains partial rule");Check(partial.RetainedReadBytes!.All(x=>x==0),"partial read buffer clear");
        var crash=new MomentumGeneralFaults{FailAfterQuery=3};Reject<MomentumGeneralInjectedFailure>(()=>rule.Read(Loose(Complete(880)),crash),"file injected partial failure");Check(crash.RetainedReadBytes!.All(x=>x==0),"exceptional owned read buffer clear");
        var shadow=new Recovered_GsFileSource(new[]{new Recovered_PakMount(0,"pak",Package(Complete(999)))},new[]{new Recovered_LooseMemoryFile(Rule.OriginalPath,[],"opened-empty")});
        var empty=rule.New_ReadGeneralFromFileSource(shadow);Check(empty.Outcome==Outcome.GeneralStageCompleted&&empty.Origin!.SourceId=="opened-empty"&&empty.ReturnedStatusBits==0,"empty opened file shadows pak; eight source getters still run");
    }
    static void Real(string path,string report)
    {
        var pak=File.ReadAllBytes(path);Check(Sha(pak)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original settings pin");
        var source=new Recovered_GsFileSource(new[]{new Recovered_PakMount(0,"approved-settings_s.pak",new Recovered_KapkArchive(pak))},[]);
        using var rule=Rule.Recovered_ConstructAtA940d0();var result=rule.New_ReadGeneralFromFileSource(source);int[] expected={1,1,1,1,1,1,2,100,1,0,0,0,360,360};Equal(rule,expected,"original complete 56B General rule");
        Check(result.Outcome==Outcome.GeneralStageCompleted&&result.CompletedQueries==8&&result.ReturnedStatusBits==255,"real all eight queries");Check(result.OpenedBytes==10824&&result.OpenedSha256=="9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e","original momentum pin");
        File.WriteAllText(report,JsonSerializer.Serialize(new{schemaVersion=1,OriginalPackageSha256=Sha(pak),result.OpenedSha256,result.OpenedBytes,result.CompletedQueries,result.ReturnedStatusBits,LogicalDwords=rule.Recovered_CopyDwords(),GlobalObserved=false,WholeLoaderCompleted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
    }
    static void Allocation()
    {
        for(int i=0;i<32;i++)Rule.Recovered_ConstructAtA940d0().Dispose();long before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<1000;i++)Rule.Recovered_ConstructAtA940d0().Dispose();long bytes=GC.GetAllocatedBytesForCurrentThread()-before;Check(bytes>=56000&&bytes<1000000,"bounded measured constructor/dispose CLR allocation");Console.WriteLine("Measured warm NEW constructor/dispose allocation: "+bytes/1000+" CLR bytes per rule; no Player/pool materialization");
    }
    static void Main(string[] args)
    {
        if(args.Length!=2)throw new ArgumentException("approved settings_s.pak and writable runtime result path required");
        for(int i=0;i<8;i++)Check(MomentumGeneralFacts.Key(i).SequenceEqual(A(Keys[i])),"independent original key identity");
        ConstructorAndLifetime();RepeatedAndPartial();QueryOrderAndFailures();FilePathsAndResources();Real(args[0],args[1]);Allocation();Console.WriteLine($"PASS: {checks} assertions; actual 56B General rule, constructor/resource failures, 16 query fault prefixes, old-prior retention; whole loader remains open");
    }
}
