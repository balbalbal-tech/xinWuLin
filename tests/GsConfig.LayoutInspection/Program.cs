using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Jianxia2.GS;
using Jianxia2.Server.GS.Bootstrap;
using Jianxia2.Server.GS.RegionArrayLayout;
using Jianxia2.Server.GS.PathContext;

internal static class Program
{
    private static int Checks, Scenarios;
    private static readonly List<string> Names = [];
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
    private static byte[] B(string s) => Encoding.ASCII.GetBytes(s);
    private static string Sha(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void Check(bool ok, string message) { if (!ok) throw new Exception(message); Checks++; Names.Add(message); }
    private static void Test(string name, Action action) { action(); Scenarios++; Console.WriteLine("PASS " + name); }
    private static void Reject(Action action, string message) { bool failed=false; try { action(); } catch(Exception e) when(e is ArgumentException or Recovered_PathContextException) { failed=true; } Check(failed,message); }
    private static SuppliedInput[] Base(string packs="") => [new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,B("[Package]\nPath=\\data\n"+packs),"config"),new(SuppliedInputKind.LooseIni,"/settings/gs_version.ini"u8,"[version]\nGameSvrVerion=309\n"u8,"version")];
    private static SuppliedInput Loose(string path, byte[] bytes) => new(SuppliedInputKind.MapLooseBytes,B(path),bytes,"explicit-fixture");
    private static SuppliedInput[] Metadata(string rect="0,0,1,1",string assignment="1",string stem="fixture") => [Loose("/maps/map_list.ini",B("[List]\n100="+stem+"\n")),Loose("/maps/worldset_1.ini",B("[WorldList]\nWorld_100="+assignment+"\n")),Loose("/maps/"+stem+".wor",B("[MAIN]\nrect="+rect+"\n"))];
    private static RegionLayoutInspectionRequest Request(byte[]? root=null,byte[]? prefix=null,Recovered_RegionLayoutBudget? budget=null) => new(root??B("/NEW-test-root\0PRIVATE_ROOT_TAIL"),prefix??new byte[128],budget);
    private static BootstrapReport Inspect(SuppliedInput[]? loose=null,RegionLayoutInspectionRequest? request=null,SuppliedInput[]? basis=null) => Recovered_ConfigBootstrap.Inspect(basis??Base(),new(100,1,[1]),loose??Metadata(),layoutRequest:request??Request());
    private static byte[] CorruptPackage()
    {
        var b=new byte[49]; "KAPK"u8.CopyTo(b);
        void Put(int offset,uint value) => BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(offset),value);
        Put(4,1);Put(8,33);Put(12,32);Put(33,Recovered_KapkArchive.FilenameHash("/maps/fixture/v_000/000_Region_S.dat"u8));Put(37,32);Put(41,3);Put(45,1|Recovered_KapkArchive.CompressedMethod);Put(16,Recovered_KapkArchive.Crc32(b.AsSpan(33)));return b;
    }
    private static void Synthetic()
    {
        Test("optional actual layout and bounded held-state summary",()=>{
            var old=Recovered_ConfigBootstrap.Inspect(Base());Check(old.RegionLayoutInspection is null&&!JsonSerializer.Serialize(old).Contains("RegionLayoutInspection"),"unrequested report JSON unchanged: new field omitted");
            var r=Inspect();var l=r.RegionLayoutInspection!;var h=l.HeldState!;
            Check(l.LayoutInspectionSucceeded&&l.Complete&&l.Phase==Recovered_RegionLayoutPhase.LayoutBoundaryAt6dac3f&&l.ConstructedCount==4&&l.PlacedCount==4&&l.PrefixSetCount==4,"actual four-region layout reaches normal boundary");
            Check(l.ArrayPublishedAt6da9d1&&l.LastCompletedSourceCheckpoint=="0x6dac01"&&l.CandidateCount==4,"publication and last completed checkpoint retained");
            Check(h.HeldRegions==4&&h.HeldLists==24&&h.EmptyHeldLists==24&&h.DistinctHeldLists==24&&h.DistinctSentinels==48,"actual held lists and sentinel identities observed");
            Check(h.NeighborIndexStores==32&&h.KnownZeroMapTrapCells==2048&&h.UnknownBarrierCells==2048,"actual neighbor stores, constructor trap zero and unknown Barrier counted");
            Check(h.KnownBytes+h.UnknownBytes+h.TypedNodeSlotBytes==4*8072&&h.TypedNodeSlotBytes==4*288,"all byte knowledge accounted without unknown-zero substitution");
            Check(l.SourceAllocationRequestBytes==4*8072+8&&l.AccountedManagedPayloadBytes==4*(8072L*5+IntPtr.Size),"native expression separate from accounted managed payload");
            Check(l.RootObservation.Sha256==Sha(B("/NEW-test-root\0PRIVATE_ROOT_TAIL"))&&l.PrefixObservation.ByteCount==128,"caller observations hashed including tail");
            string serialized=JsonSerializer.Serialize(l,Json);Check(!serialized.Contains("PRIVATE_ROOT_TAIL")&&!serialized.Contains(Convert.ToHexString(B("PRIVATE_ROOT_TAIL")))&&serialized.Length<12000,"no path observation bytes or huge arrays exported");
            Check(!r.ServerReady&&!l.ServerReady&&!l.MemberLoadingPerformed&&!l.NpcCreated&&!l.ScriptRegistered&&!l.ScriptExecuted&&!l.HeartbeatRegistered&&!l.WorldRegistered,"no execution/readiness or registration implied");
            Check(Inspect().RegionLayoutInspection!.HeldState!.Sha256==h.Sha256,"held-state digest deterministic across actual separate instances");
        });
        Test("assignment descriptor and independent map gates",()=>{
            var notAssigned=Inspect(Metadata(assignment:"2")).RegionLayoutInspection!;
            Check(notAssigned.AssignmentMatched==false&&!notAssigned.DescriptorAvailable&&notAssigned.Complete&&!notAssigned.LayoutInspectionSucceeded&&notAssigned.HeldState is null&&notAssigned.ConstructedCount==0,"unassigned descriptor never constructs");
            var missing=Inspect(Metadata().Take(2).ToArray()).RegionLayoutInspection!;
            Check(!missing.DescriptorAvailable&&!missing.Complete&&missing.HeldState is null,"missing wor gate retained");
            var bad=Inspect([..Metadata().Take(2),Loose("/maps/fixture.wor","invalid"u8.ToArray())]).RegionLayoutInspection!;
            Check(!bad.DescriptorAvailable&&bad.HeldState is null,"malformed selected metadata never rebuilt from report");
            var over=Inspect(Metadata("0,0,2048,0"),Request(budget:new(4096))).RegionLayoutInspection!;
            Check(!over.DescriptorAvailable&&over.HeldState is null,"2048 metadata candidate gate precedes larger layout budget");
            var regionBad=Inspect([..Metadata(),Loose("/maps/fixture/v_000/000_Region_S.dat",new byte[52])]);var layout=regionBad.RegionLayoutInspection!;
            Check(!regionBad.MapInspection!.MapInspectionSucceeded&&layout.LayoutInspectionSucceeded&&!layout.UpstreamMapInspectionSucceeded&&layout.UpstreamMapStatus==regionBad.MapInspection.Status,"successful layout does not relabel earlier selected malformed member");
            var corrupt=Inspect(basis:[..Base("0=bad.pak\n"),new(SuppliedInputKind.Package,"/data/bad.pak"u8,CorruptPackage(),"bad")]);var retained=corrupt.RegionLayoutInspection!;
            Check(!corrupt.MapInspection!.Complete&&!corrupt.MapInspection.MapInspectionSucceeded&&retained.DescriptorAvailable&&retained.LayoutInspectionSucceeded&&!retained.UpstreamMapInspectionComplete&&retained.ConstructedCount==4,"fail-fast decode scan remains incomplete beside completed actual layout");
            Reject(()=>Recovered_ConfigBootstrap.Inspect(Base(),layoutRequest:Request()),"layout requires map request");
        });
        Test("budget admission and exact bounds",()=>{
            var byCount=Inspect(request:Request(budget:new(3))).RegionLayoutInspection!;
            Check(!byCount.Complete&&!byCount.LayoutInspectionSucceeded&&byCount.DescriptorAvailable&&byCount.ConstructedCount==0&&byCount.HeldState is null&&byCount.Status.StartsWith("layout_budget_admission_rejected"),"region count admission rejects before construction");
            long exact=4*(8072L*5+IntPtr.Size);
            var byBytes=Inspect(request:Request(budget:new(4,exact-1))).RegionLayoutInspection!;
            Check(byBytes.HeldState is null&&!byBytes.Complete,"payload admission rejects before construction");
            Check(Inspect(request:Request(budget:new(4,exact))).RegionLayoutInspection!.LayoutInspectionSucceeded,"exact backing payload limit admits");
            foreach(var budget in new[]{new Recovered_RegionLayoutBudget(0),new(4097),new(1,0),new(1,268435457)}) Reject(()=>Request(budget:budget),"invalid budget rejected "+budget);
        });
        Test("explicit observation guards ownership and partial state",()=>{
            foreach(var bytes in new[]{Array.Empty<byte>(),B("no-nul"),new byte[4097]}) Reject(()=>Request(root:bytes),"invalid bounded root length/NUL "+bytes.Length);
            foreach(var bytes in new[]{Array.Empty<byte>(),B("no-nul"),new byte[4097]}) Reject(()=>Request(prefix:bytes),"invalid bounded prefix length/NUL "+bytes.Length);
            byte[] root=B("root\0secret-tail"),prefix=new byte[128];var request=Request(root,prefix);string rootHash=Sha(root),prefixHash=Sha(prefix);Array.Fill(root,(byte)99);Array.Fill(prefix,(byte)88);
            var owned=Inspect(request:request).RegionLayoutInspection!;Check(owned.RootObservation.Sha256==rootHash&&owned.PrefixObservation.Sha256==prefixHash,"request owns explicit bytes before caller mutation");
            var partial=Inspect(request:Request(prefix:[0])).RegionLayoutInspection!;var h=partial.HeldState!;
            Check(!partial.LayoutInspectionSucceeded&&!partial.Complete&&partial.Phase==Recovered_RegionLayoutPhase.NewUnsupportedPrefixObservation&&partial.ConstructedCount==4&&partial.ArrayPublishedAt6da9d1&&partial.PlacedCount==0&&partial.PrefixSetCount==0,"prefix rejection exposes actual source-earlier construction/publication state");
            Check(partial.LastCompletedSourceCheckpoint=="0x6da9f2"&&h.NeighborIndexStores==0&&h.HeldLists==24&&h.UnknownBarrierCells==2048&&h.KnownZeroMapTrapCells==2048,"partial state includes constructor planes but no placement/neighbor stores");
            Check(partial.HeldPrefixObservation!.Sha256==partial.PrefixObservation.Sha256&&partial.HeldState!.Sha256!=owned.HeldState!.Sha256,"atomic helper rejection preserves explicit prefix and changes held-state digest");
            var tail=new byte[128];tail[^1]=99;var altered=Inspect(request:Request(prefix:tail)).RegionLayoutInspection!;
            Check(altered.HeldState!.Sha256==owned.HeldState!.Sha256&&altered.PrefixObservation.Sha256!=owned.PrefixObservation.Sha256&&altered.HeldPrefixObservation!.Sha256!=owned.HeldPrefixObservation!.Sha256,"trailing prefix observation only changes path fingerprints, not region state");
        });
        Test("descriptor edits alter held state",()=>{
            var a=Inspect().RegionLayoutInspection!;var b=Inspect(Metadata("3,4,4,5")).RegionLayoutInspection!;
            Check(a.HeldState!.Sha256!=b.HeldState!.Sha256&&a.RawRectSha256!=b.RawRectSha256&&a.CandidateCount==b.CandidateCount,"same-size rectangle edit changes coordinate bytes/digest");
            var one=Inspect(Metadata("3,4,3,4")).RegionLayoutInspection!;Check(one.ConstructedCount==1&&one.HeldState!.NeighborIndexStores==8&&one.HeldState.Sha256!=a.HeldState.Sha256,"rect count controls actual constructed instances");
            var stem=Inspect(Metadata(stem:"changed")).RegionLayoutInspection!;Check(stem.MapStemSha256!=a.MapStemSha256&&stem.HeldPrefixObservation!.Sha256!=a.HeldPrefixObservation!.Sha256,"map stem changes actual setter-held prefix hash");
        });
    }
    public static int Main(string[] args)
    {
        Synthetic();object? actual=null;
        if(args.Length==4)Test("actual original Map100 bytes and original wor edit",()=>{
            var bytes=args.Take(3).Select(File.ReadAllBytes).ToArray();var hashes=bytes.Select(Sha).ToArray();
            Check(hashes[0]=="7b698beadf13a51bd1e78b2e165e9cc7efb72532a703d974960d74a08ab79b01"&&hashes[1]=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0"&&hashes[2]=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","original inputs pinned");
            SuppliedInput[] inputs=[new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,bytes[0],"original-config"),new(SuppliedInputKind.Package,"/data/settings_s.pak"u8,bytes[1],"original-settings"),new(SuppliedInputKind.Package,"/data/maps_s.pak"u8,bytes[2],"original-maps")];
            var r=Inspect([],basis:inputs);var l=r.RegionLayoutInspection!;
            Check(r.MapInspection!.MapInspectionSucceeded&&r.MapInspection.ReadableRegionMembers==301&&r.MapInspection.AbsentRegionMembers==239&&r.MapInspection.FixedNpcRecords.Count==38,"actual independent map scan preserved");
            Check(l.LayoutInspectionSucceeded&&l.ConstructedCount==540&&l.PlacedCount==540&&l.HeldState!.NeighborIndexStores==4320,"actual Map100 constructs540 regions and4320 neighbor stores");
            Check(l.HeldState!.DistinctHeldLists==3240&&l.HeldState.DistinctSentinels==6480&&l.HeldState.UnknownBarrierCells==276480&&l.HeldState.KnownZeroMapTrapCells==276480,"actual owned objects and grids counted independently of member absence");
            Check(l.SourceAllocationRequestBytes==4358888&&l.AccountedManagedPayloadBytes==540*(8072L*5+IntPtr.Size),"actual allocation expressions");
            var wor=r.MapInspection.Resources.Single(x=>x.Role=="wor");var pak=new Recovered_KapkArchive(bytes[2]);Check(pak.TryFind(Convert.FromHexString(wor.File.QueryPathHex),out var member),"original wor extracted through exact selected virtual path");
            var original=pak.Extract(member);Check(Sha(original)==wor.File.Sha256,"original wor bytes match live metadata source");
            var edited=Encoding.Latin1.GetBytes(Regex.Replace(Encoding.Latin1.GetString(original),@"(?m)^rect=[^\r\n]*","rect=76,85,77,86"));Check(!original.SequenceEqual(edited),"only original rect text edited in runtime copy");
            var file=Path.Combine(Path.GetDirectoryName(args[3])!,"explicit-NEW-layout.wor");File.WriteAllBytes(file,edited);
            var changed=Inspect([new(SuppliedInputKind.MapLooseBytes,Convert.FromHexString(wor.File.QueryPathHex),edited,"explicit-NEW-rect-edit")],basis:inputs).RegionLayoutInspection!;
            Check(changed.LayoutInspectionSucceeded&&changed.ConstructedCount==4&&changed.HeldState!.NeighborIndexStores==32&&changed.HeldState.Sha256!=l.HeldState.Sha256,"original rect edit yields four actual held regions and changed state");
            Check(changed.MetadataSources.Single(x=>x.Role=="wor").File.Sha256==Sha(edited)&&changed.RawRectSha256!=l.RawRectSha256,"edited metadata and rect hashes retained");
            for(int i=0;i<3;i++)Check(Sha(File.ReadAllBytes(args[i]))==hashes[i],"original input unchanged "+Path.GetFileName(args[i]));
            actual=new{rect=r.MapInspection.Rect,layout=l,edited=changed};
        });
        if(args.Length==4)File.WriteAllText(args[3],JsonSerializer.Serialize(new{passed=true,scenarios=Scenarios,assertions=Checks,assertionNames=Names,actual,originalGsExecuted=false},Json)+"\n");
        Console.WriteLine($"GS_LAYOUT_INSPECTION PASS scenarios={Scenarios} assertions={Checks}");return 0;
    }
}
