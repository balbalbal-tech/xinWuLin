using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.GS;
using Jianxia2.Server.GS.Bootstrap;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.OwnedRegionMember;
using Jianxia2.Server.GS.RegionMemberLoading;

internal static class Program
{
    static int Checks,Scenarios;static readonly List<string> Names=[];
    static readonly JsonSerializerOptions Json=new(){WriteIndented=true,Converters={new JsonStringEnumConverter()}};
    static byte[] B(string s)=>Encoding.ASCII.GetBytes(s);
    static string Sha(byte[]b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Put(byte[]b,int p,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(p),v);
    static void Check(bool x,string why){if(!x)throw new Exception(why);Checks++;Names.Add(why);}
    static void Test(string name,Action a){a();Scenarios++;Console.WriteLine("PASS "+name);}
    static void Reject(Action a,string why){bool x=false;try{a();}catch(ArgumentException){x=true;}Check(x,why);}
    static SuppliedInput[] Base(string packs="")=>[new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,B("[Package]\nPath=\\data\n"+packs),"config"),new(SuppliedInputKind.LooseIni,"/settings/gs_version.ini"u8,"[version]\nGameSvrVerion=309\n"u8,"version")];
    static SuppliedInput Loose(string path,byte[]b)=>new(SuppliedInputKind.MapLooseBytes,B(path),b,"explicit-loose-fixture");
    static SuppliedInput[] Metadata(string rect="0,0,1,1",string assignment="1")=>[Loose("/maps/map_list.ini","[List]\n100=fixture\n"u8.ToArray()),Loose("/maps/worldset_1.ini",B("[WorldList]\nWorld_100="+assignment+"\n")),Loose("/maps/fixture.wor",B("[MAIN]\nrect="+rect+"\n"))];
    static byte[] Count(uint n){var b=new byte[12];Put(b,0,n);return b;}
    static byte[] Region(byte[]?npc=null,byte[]?obj=null)
    {
        byte[]barrier=new byte[2048];for(int i=0;i<512;i++)Put(barrier,i*4,(uint)i);
        byte[][] sections=[barrier,[],npc??[],obj??[],[],[]];var b=new byte[52+sections.Sum(x=>x.Length)];Put(b,0,6);int offset=52;
        for(int i=0;i<6;i++){Put(b,4+i*8,(uint)(offset-52));Put(b,8+i*8,(uint)sections[i].Length);sections[i].CopyTo(b,offset);offset+=sections[i].Length;}return b;
    }
    static byte[] Package(byte[]path,byte[]data,bool corrupt=false)
    {int at=32+data.Length;var b=new byte[at+16];"KAPK"u8.CopyTo(b);Put(b,4,1);Put(b,8,(uint)at);Put(b,12,32);data.CopyTo(b,32);Put(b,at,Recovered_KapkArchive.FilenameHash(path));Put(b,at+4,32);Put(b,at+8,corrupt?3U:(uint)data.Length);Put(b,at+12,(uint)data.Length|(corrupt?Recovered_KapkArchive.CompressedMethod:0));Put(b,16,Recovered_KapkArchive.Crc32(b.AsSpan(at)));return b;}
    static SuppliedInput Pack(byte[]b,string name="test.pak")=>new(SuppliedInputKind.Package,B("/data/"+name),b,"explicit-NEW-"+name);
    static RegionLayoutInspectionRequest Layout(byte[]?prefix=null)=>new("explicit-root\0private-tail"u8,prefix??new byte[256]);
    static BootstrapReport Inspect(byte[]?region=null,SuppliedInput[]?metadata=null,OwnedRegionMemberInspectionRequest?request=null,byte[]?prefix=null,SuppliedInput[]?basis=null)
        =>Recovered_ConfigBootstrap.Inspect(basis??(region is null?Base():[..Base("0=test.pak\n"),Pack(Package("/maps/fixture/v_000/000_Region_S.dat"u8.ToArray(),region))]),new(100,1,[1]),metadata??Metadata(),layoutRequest:Layout(prefix),ownedMemberRequest:request??new(7));
    static void Clean(OwnedRegionMemberInspectionReport r)
    {
        Check(r.CleanupComplete&&r.FinalActiveSessions==0&&r.FinalSessionOwnedInputBytes==0&&r.FinalActiveLeases==0&&r.FinalPoolOwnedBufferBytes==0,"all concrete owner/pool input ownership ended");
        Check(r.Candidates.All(x=>x.Cleanup is null||x.Cleanup is{LeaseOwnedBytesAfter:0,ObservationOwnedBytesAfter:0,RetainsLoaderAfter:false}),"each ended session drops both input layers");
        Check(r.Candidates.All(x=>x.SourceStop?.OriginalOuterReturn is null),"positive and unobserved original outer return stays unknown");
    }
    static void Synthetic()
    {
        Test("optional and same held layout with raw provenance",()=>{
            var old=Recovered_ConfigBootstrap.Inspect(Base());Check(old.OwnedRegionMemberInspection is null&&!JsonSerializer.Serialize(old).Contains("OwnedRegionMemberInspection"),"unrequested output field omitted");
            var r=Inspect(Region());var o=r.OwnedRegionMemberInspection!;var c=o.Candidates[0];
            Check(o.OwnedMemberInspectionSucceeded&&o.ObservationPassComplete&&o.PackageMembersObserved==1&&o.UnobservedMembers==3&&o.ManagedAdaptedReleases==1,"bounded package/unobserved classification");
            Check(o.MemberPrefixSetCountAt6dac80==4&&o.Candidates.All(x=>x.SeparatorComponentMappingProved)&&c.RawRequestedPathHex!=c.CanonicalPathHex,"actual per-candidate setter and canonical/raw separator proof");
            Check(c.SelectedOrigin!.RequestedPathHex==c.RawRequestedPathHex&&c.SelectedOrigin.SourceId=="explicit-NEW-test.pak"&&c.SelectedOrigin.PackageFileId==Convert.ToUInt32(c.CommonFileIdHex,16),"exact FileSource origin retained without canonical rewriting");
            Check(o.WorldField08Operand==7&&o.MapId==100&&c.SourceStop!.WorldField08Operand==7,"raw world08 independent from MapId");
            Check(r.RegionLayoutInspection!.HeldState!.UnknownBarrierCells==2048&&o.PostMemberGrids!.KnownBarrierCells==512&&o.PostMemberGrids.UnknownBarrierCells==1536&&o.PostMemberGrids.KnownMapTrapCells==2048,"same actual held array changes only observed member planes");
            Check(r.RegionLayoutInspection.HeldState.Sha256!=o.PostMemberHeldState!.Sha256&&!r.RegionLayoutInspection.MemberLoadingPerformed,"pre-member snapshot remains distinct from post-member actual state");
            Check(c.Cleanup!.Receipt is{ManagedBufferOwnershipEnded:true,NativeCodeExecuted:false,ClosePasses:1}&&c.Cleanup.EndedState==New_OwnedRegionMemberState.ManagedAdaptedCompletion,"real concrete release receipt separate from source stop");
            Check(!o.SourceLoopCompleted&&!o.NpcCreated&&!o.ObjectCreated&&!o.ScriptExecuted&&!o.WorldRegistered&&!o.ServerReady&&!r.ServerReady,"classification success does not execute or register source world");Clean(o);
        });
        Test("raw NPC/object header boundaries and explicit cancellation",()=>{
            foreach(bool npc in new[]{true,false})
            {
                var r=Inspect(npc?Region(npc:Count(99)):Region(obj:Count(uint.MaxValue)));var o=r.OwnedRegionMemberInspection!;var c=o.Candidates[0];
                Check(o.OwnedMemberInspectionSucceeded&&c.SourceStop!.State==(npc?New_OwnedRegionMemberState.PendingNpcRecord:New_OwnedRegionMemberState.PendingObjectRecord),"known header stop classified without executing callback "+npc);
                Check(c.Cleanup!.EndedState==New_OwnedRegionMemberState.Cancelled&&c.Cleanup.Action=="ExplicitNEWCancellation"&&c.Cleanup.Receipt is{ManagedBufferOwnershipEnded:true},"pending callback explicitly NEW-cancelled "+npc);
                Check(npc?c.SourceStop!.PendingNpcHeaderCount==99:c.SourceStop!.PendingObjectHeaderCount==uint.MaxValue,"header count is pending operand, not valid or loaded records "+npc);
                if(npc)Check(!r.MapInspection!.MapInspectionSucceeded&&!o.UpstreamMapInspectionSucceeded,"missing99 NPC records still rejected by independent map inspection");
                Check(c.SourceStop!.LeaseOwnedBytesAtBoundary>0&&c.SourceStop.ObservationOwnedBytesAtBoundary==c.SourceStop.LeaseOwnedBytesAtBoundary,"both copies live at unresolved source boundary");Clean(o);
            }
        });
        Test("selected loose/decode rejection and unsupported cleanup",()=>{
            var loose=Inspect(Region(),[..Metadata(),Loose("/maps/fixture/v_000/000_Region_S.dat",Region())]).OwnedRegionMemberInspection!;
            Check(!loose.OwnedMemberInspectionSucceeded&&loose.SelectedLooseUnsupported==1&&loose.PackageMembersObserved==0&&loose.Candidates[0].SelectedOrigin!.Kind==Recovered_FileOriginKind.LooseMemory&&loose.Candidates[0].Cleanup is null,"selected loose does not become KPackFile or fall back");Clean(loose);
            var bad=Inspect(new byte[52]).OwnedRegionMemberInspection!;
            Check(!bad.OwnedMemberInspectionSucceeded&&bad.CancelledUnsupportedBoundaries==1&&bad.Candidates[0].SourceStop!.Phase==Recovered_RegionMemberPhase.NewUnsupportedInput&&bad.Candidates[0].Cleanup!.EndedState==New_OwnedRegionMemberState.Cancelled,"unsupported source directory retains stop then actual cancellation");Clean(bad);
            var corrupt=Package("/maps/fixture/v_000/000_Region_S.dat"u8.ToArray(),[0],true);
            var err=Inspect(basis:[..Base("0=bad.pak\n1=good.pak\n"),Pack(corrupt,"bad.pak"),Pack(Package("/maps/fixture/v_000/000_Region_S.dat"u8.ToArray(),Region()),"good.pak")]);var o=err.OwnedRegionMemberInspection!;
            Check(!err.MapInspection!.Complete&&!o.ObservationPassComplete&&o.AttemptedCandidates==1&&o.ReadOrAdmissionErrors==1&&o.Candidates[0].SelectedOrigin is null&&o.Candidates[0].SelectedContentSha256 is null,"selected corrupt archive stops without later fallback or invented origin");Clean(o);
        });
        Test("all explicit gates and one-session budgets",()=>{
            var shortPrefix=Inspect(Region(),prefix:[0]).OwnedRegionMemberInspection!;Check(!shortPrefix.LayoutBoundaryAvailable&&shortPrefix.AttemptedCandidates==0&&shortPrefix.MemberPrefixSetCountAt6dac80==0,"layout partial state prevents member pass");Clean(shortPrefix);
            var missing=Inspect(metadata:Metadata().Take(2).ToArray()).OwnedRegionMemberInspection!;Check(!missing.DescriptorAvailable&&missing.PostMemberGrids is null,"missing metadata gate");
            var notAssigned=Inspect(metadata:Metadata(assignment:"2")).OwnedRegionMemberInspection!;Check(!notAssigned.DescriptorAvailable&&notAssigned.AttemptedCandidates==0,"assignment gate retained");
            var region=Region();foreach(var req in new[]{new OwnedRegionMemberInspectionRequest(-123,maximumMemberBytes:region.Length-1),new(7,maximumSteadyBytes:2L*region.Length-1),new(7,maximumAdmissionBytes:3L*region.Length-1),new(7,totalDecodedByteBudget:region.Length-1)})
            {var o=Inspect(region,request:req).OwnedRegionMemberInspection!;Check(!o.ObservationPassComplete&&!o.OwnedMemberInspectionSucceeded&&o.Candidates[0].Cleanup is null&&o.PostMemberGrids!.KnownBarrierCells==0,"budget refuses before lease/held write");Clean(o);}
            var exact=Inspect(region,request:new(int.MinValue,region.Length,2L*region.Length,3L*region.Length,region.Length)).OwnedRegionMemberInspection!;
            Check(exact.OwnedMemberInspectionSucceeded&&exact.WorldField08Operand==int.MinValue,"exact budgets and raw signed32 operand admitted");
            Reject(()=>new OwnedRegionMemberInspectionRequest(7,maximumMemberBytes:-1),"negative member budget rejected");Reject(()=>new OwnedRegionMemberInspectionRequest(7,maximumAdmissionBytes:136L*1024*1024+1),"hard admission budget rejected");
            Reject(()=>Recovered_ConfigBootstrap.Inspect(Base(),ownedMemberRequest:new(7)),"explicit layout required");
        });
    }
    static public int Main(string[]args)
    {
        Synthetic();object?actual=null;
        if(args.Length==4)Test("actual original package profile and byte-edited package provenance",()=>{
            var original=args.Take(3).Select(File.ReadAllBytes).ToArray();var hashes=original.Select(Sha).ToArray();Check(hashes[2]=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","actual original maps package pinned");
            SuppliedInput[] inputs=[new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,original[0],"original-config"),new(SuppliedInputKind.Package,"/data/settings_s.pak"u8,original[1],"original-settings"),new(SuppliedInputKind.Package,"/data/maps_s.pak"u8,original[2],"original-maps")];
            var r=Inspect(metadata:[],basis:inputs);var o=r.OwnedRegionMemberInspection!;
            Check(o.OwnedMemberInspectionSucceeded&&o.ObservationPassComplete&&o.PackageMembersObserved==301&&o.UnobservedMembers==239&&o.ManagedAdaptedReleases==265&&o.CancelledNpcBoundaries==36&&o.CancelledObjectBoundaries==0,"actual301/239/265/36 independently obtained");
            Check(o.MemberPrefixSetCountAt6dac80==540&&o.Candidates.All(x=>x.SeparatorComponentMappingProved),"all540 actual raw mappings and prefix resets");
            Check(o.Candidates.Where(x=>x.SelectedOrigin is not null).All(x=>x.SelectedOrigin is{SourceId:"original-maps",ConfigurationKey:3,MountIndex:1}&&x.SelectedOrigin.RequestedPathHex==x.RawRequestedPathHex),"all original FileSource package origins preserved");
            Check(o.PostMemberGrids is{KnownBarrierCells:154112,UnknownBarrierCells:122368,KnownMapTrapCells:276480,UnknownMapTrapCells:0},"actual301 loaded grids and239 constructor-only Barrier fields");Clean(o);
            var sample=o.Candidates.First(x=>x.Status=="PendingManagedRelease"&&x.SelectedByteCount>2100);var pak=new Recovered_KapkArchive(original[2]);var originalMember=pak.Read(Convert.FromHexString(sample.RawRequestedPathHex!));var edited=(byte[])originalMember.Clone();int header=checked(4+(int)BinaryPrimitives.ReadUInt32LittleEndian(edited)*8);int cell=checked(header+(int)BinaryPrimitives.ReadUInt32LittleEndian(edited.AsSpan(4)));Put(edited,cell,0x12345678);
            var dir=Path.GetDirectoryName(args[3])!;File.WriteAllBytes(Path.Combine(dir,"explicit-NEW-edited-member.dat"),edited);
            var editedPak=Package(Convert.FromHexString(sample.RawRequestedPathHex!),edited);File.WriteAllBytes(Path.Combine(dir,"explicit-NEW-edited.pak"),editedPak);
            byte[]objectMember=[..edited,..Count(1)];Put(objectMember,28,(uint)(edited.Length-header));Put(objectMember,32,12);File.WriteAllBytes(Path.Combine(dir,"explicit-NEW-object.pak"),Package(Convert.FromHexString(sample.RawRequestedPathHex!),objectMember));
            byte[]npcHeader=[..edited,..Count(99)];Put(npcHeader,20,(uint)(edited.Length-header));Put(npcHeader,24,12);File.WriteAllBytes(Path.Combine(dir,"explicit-NEW-npc-header-only.pak"),Package(Convert.FromHexString(sample.RawRequestedPathHex!),npcHeader));
            File.WriteAllBytes(Path.Combine(dir,"explicit-NEW-unsupported.pak"),Package(Convert.FromHexString(sample.RawRequestedPathHex!),new byte[52]));
            var config=B("[Package]\nPath=\\data\n0=settings_s.pak\n1=edited.pak\n2=maps_s.pak\n");File.WriteAllBytes(Path.Combine(dir,"explicit-NEW-package.ini"),config);
            SuppliedInput[] changed=[new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,config,"explicit-NEW-config"),inputs[1],inputs[2],Pack(editedPak,"edited.pak")];var changedReport=Inspect(metadata:[],basis:changed).OwnedRegionMemberInspection!;
            var c=changedReport.Candidates[sample.Index];Check(c.SelectedOrigin!.SourceId=="explicit-NEW-edited.pak"&&c.SelectedOrigin.ConfigurationKey==1&&c.SelectedOrigin.MountIndex==1&&c.SelectedContentSha256==Sha(edited),"actual edited archive source retained, no fabricated original-package bytes");
            Check(changedReport.PostMemberGrids!.Sha256!=o.PostMemberGrids!.Sha256&&changedReport.PostMemberHeldState!.Sha256!=o.PostMemberHeldState!.Sha256,"edited package changes actual held grid/state digests");Clean(changedReport);
            actual=new{rect=r.MapInspection!.Rect,owned=o,edited=changedReport,edit=new{sample.Index,sample.X,sample.Y,sample.CanonicalPathHex,sample.RawRequestedPathHex,byteOffset=cell,originalMemberSha256=Sha(originalMember),editedMemberSha256=Sha(edited)}};
            for(int i=0;i<3;i++)Check(Sha(File.ReadAllBytes(args[i]))==hashes[i],"original input unchanged "+Path.GetFileName(args[i]));
        });
        if(args.Length==4)File.WriteAllText(args[3],JsonSerializer.Serialize(new{passed=true,scenarios=Scenarios,assertions=Checks,assertionNames=Names,actual,originalGsExecuted=false},Json)+"\n");
        Console.WriteLine($"GS_OWNED_MEMBER_INSPECTION PASS scenarios={Scenarios} assertions={Checks}");return 0;
    }
}
