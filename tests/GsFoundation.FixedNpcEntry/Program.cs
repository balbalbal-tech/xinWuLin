using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.FixedNpcEntry;
using W=Jianxia2.Server.GS.FixedNpcEntry.Recovered_FixedNpcRecordWorkspace;
using C=Jianxia2.Server.GS.FixedNpcEntry.New_ObservedNpcRecordCursor;
using E=Jianxia2.Server.GS.FixedNpcEntry.Recovered_FixedNpcEntry;
using P=Jianxia2.Server.GS.FixedNpcEntry.Recovered_FixedNpcEntryPhase;
using B=Jianxia2.Server.GS.FixedNpcEntry.Recovered_FixedNpcByteEvidence;

static class Program
{
    static int checks;static readonly List<string> passed=[];static readonly List<object> vectors=[];static readonly JsonSerializerOptions Json=new(){WriteIndented=true};
    static void Check(bool yes,string name){checks++;if(!yes)throw new Exception(name);}
    static void Test(string name,Action act){act();passed.Add(name);Console.WriteLine("PASS "+name);}
    static void Reject<T>(Action act)where T:Exception{checks++;try{act();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    static string Sha(byte[]bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    static byte[] Record(ushort length){byte[]b=Enumerable.Range(0,80).Select(x=>(byte)(x+1)).ToArray();BinaryPrimitives.WriteUInt16LittleEndian(b.AsSpan(78),length);return b;}
    static W Prior()=>W.NewExplicitPrior(Enumerable.Repeat((byte)0xa5,208).ToArray());
    static E Begin(C c,W w,int count=1,int index=0)=>E.Recovered_BeginAt6ce51e(c,w,-91,count,index);
    static void RecordSame(W w,byte[] raw){Check(w.TryCopyKnownRange(0,80,out var actual)&&actual!.SequenceEqual(raw),"all80 original bytes retained");}
    static void WriteVector(string name,byte[]input,int at,bool priorKnown,E e,W w){var s=e.Snapshot;vectors.Add(new{name,inputHex=Convert.ToHexString(input),initialPosition=at,priorKnown,phase=s.Phase.ToString(),cursor=s.CursorPosition,length=s.RawScriptLengthAt78,readCalls=s.CompletedReadCalls,scriptReturn=s.OriginalScriptValidationReturn,checkpoint=s.LastCompletedSourceCheckpoint,unsupported=s.UnsupportedReadCallAddress,workspace=w.CopyObservations().Select(v=>new{value=v.Value,evidence=v.Evidence.ToString()}).ToArray()});}
    static void Main(string[]args)
    {
        if(args.Length!=2)throw new ArgumentException("Original package directory and runtime output required");Directory.CreateDirectory(args[1]);
        Test("fresh backing zeros remain unknown and explicit prior is owned",()=>{
            var w=W.NewUnknownPrior();for(int i=0;i<208;i++)Check(w.ReadByte(i)==new Recovered_FixedNpcByteObservation(null,B.Unknown),"unknown byte not CLR zero");Check(!w.TryCopyKnownRange(0,1,out _)&&!w.TryCopyKnownCString(0,32,out _),"unknowns not read");var prior=new byte[208];prior[80]=99;var p=W.NewExplicitPrior(prior);prior[80]=0;Check(p.ReadByte(80).Value==99,"owned prior");var copy=p.CopyObservations();copy[80]=default;Check(p.ReadByte(80).Value==99,"owned output");Reject<ArgumentException>(()=>W.NewExplicitPrior(new byte[207]));Reject<ArgumentOutOfRangeException>(()=>p.ReadByte(-1));Reject<ArgumentOutOfRangeException>(()=>p.ReadByte(208));Reject<ArgumentOutOfRangeException>(()=>p.TryCopyKnownRange(207,2,out _));
        });
        Test("all65536 raw uint16 lengths preserve source unsigned127 split",()=>{
            for(int n=0;n<=ushort.MaxValue;n++){
                byte[]raw=Record((ushort)n);byte[]input=n<=127?[..raw,..Enumerable.Repeat((byte)0x42,n)]:raw;var c=new C(input,0,"exhaustive-length");var w=W.NewUnknownPrior();var e=Begin(c,w);var s=e.Recovered_RunToBoundary();
                Check(s.RawScriptLengthAt78==n&&s.WorldField08Operand==-91,"raw length and explicit operand");Check(s.CursorPosition==(n<=127?80+n:80)&&s.CompletedReadCalls==(n<=127?2:1),"exact successful read count and consumption");
                Check(s.Phase==(n>0&&n<=127?P.PendingRegistryLookupAt6ce5b0:P.PendingNameReplacementAt6ce5fc),"entry boundary");Check(s.OriginalScriptValidationReturn==(n==0?0:null),"empty lookup0 vs skipped/unresolved");RecordSame(w,raw);
                if(n>127){Check(w.ReadByte(80)==new Recovered_FixedNpcByteObservation(0,B.OverlongClearAt6ce5c7)&&w.ReadByte(81).Value is null,"only first script byte cleared");}
                else Check(w.ReadByte(80+n).Value==0,"explicit terminal byte only");
            }
        });
        Test("length0 still observes zero-byte call then empty lookup before clear",()=>{
            var c=new C(Record(0),0,"zero-tail");var w=Prior();var e=Begin(c,w);e.Recovered_Advance();Check(c.Position==80&&w.ReadByte(80).Value==0xa5,"record read first");e.Recovered_Advance();e.Recovered_Advance();Check(c.Position==80&&e.Snapshot.CompletedReadCalls==2&&w.ReadByte(80).Value==0xa5,"zero read not terminator store");e.Recovered_Advance();Check(w.ReadByte(80).Evidence==B.TerminatorAt6ce590&&e.Snapshot.OriginalScriptValidationReturn is null,"terminator before wrapper");e.Recovered_Advance();Check(e.Snapshot.OriginalScriptValidationReturn==0&&w.ReadByte(80).Evidence==B.TerminatorAt6ce590,"wrapper0 before clear");e.Recovered_Advance();Check(w.ReadByte(80).Evidence==B.EmptyLookupClearAt6ce5be,"actual last source write");for(int i=81;i<208;i++)Check(w.ReadByte(i)==new Recovered_FixedNpcByteObservation(0xa5,B.ExplicitPrior),"prior tail retained");
        });
        Test("127 reads full tail while128 and65535 never consume supplied tail",()=>{
            foreach(ushort n in new ushort[]{0,1,127,128,65535})foreach(bool priorKnown in new[]{false,true}){
                byte[]input=[1,2,3,..Record(n),..Enumerable.Repeat((byte)0x41,130)];var c=new C(input,3,"boundary-tail");var w=priorKnown?Prior():W.NewUnknownPrior();var e=Begin(c,w);var s=e.Recovered_RunToBoundary();Check(c.Position==3+80+(n<=127?n:0),"source does not skip overlong payload");Check(s.ObservedBytesConsumed==80+(n<=127?n:0),"consumed count is relative");if(n>127)for(int i=81;i<208;i++)Check(w.ReadByte(i).Value==(priorKnown?(byte)0xa5:null),"unwritten bytes retain prior knowledge");WriteVector("length-"+n,input,3,priorKnown,e,w);
            }
        });
        Test("embedded NUL controls only later CString not read length or copied tail",()=>{
            foreach(byte[]tail in new byte[][]{[0,7,8],[65,0,66],[65,66,0],[65,66,67]}){
                byte[]input=[..Record((ushort)tail.Length),..tail];var c=new C(input,0,"embedded-nul");var w=W.NewUnknownPrior();var e=Begin(c,w);var s=e.Recovered_RunToBoundary();Check(s.CursorPosition==83&&s.CompletedReadCalls==2,"full declared tail read despite NUL");Check(w.TryCopyKnownRange(80,3,out var copied)&&copied!.SequenceEqual(tail),"all tail bytes copied");Check(w.TryCopyKnownCString(80,128,out var path),"explicit bounded C string known");int end=Array.IndexOf(tail,(byte)0);if(end<0)end=tail.Length;Check(path!.SequenceEqual(tail[..end]),"exact first-NUL path bytes");Check(s.Phase==(tail[0]==0?P.PendingNameReplacementAt6ce5fc:P.PendingRegistryLookupAt6ce5b0),"only firstbyte decides wrapper empty branch");WriteVector("embedded-nul",input,0,false,e,w);
            }
        });
        Test("all insufficient80 observations stop before virtual read and preserve prior",()=>{
            for(int n=0;n<80;n++)foreach(bool known in new[]{false,true}){
                byte[]input=new byte[n];var c=new C(input,0,"incomplete-record");var w=known?Prior():W.NewUnknownPrior();var before=w.CopyObservations();var e=Begin(c,w);var s=e.Recovered_RunToBoundary();Check(s.Phase==P.NewInsufficientReadObservation&&s.UnsupportedReadCallAddress==0x6ce544&&s.CompletedReadCalls==0&&c.Position==0,"NEW pre-call stop");Check(w.CopyObservations().SequenceEqual(before)&&s.RawScriptLengthAt78 is null&&s.LastCompletedSourceCheckpoint is null,"no invented partial read or scriptlen");if(n is 0 or 79)WriteVector("short-record",input,0,known,e,w);
            }
        });
        Test("every insufficient tail observation preserves complete record and consumes no tail",()=>{
            for(int length=1;length<=127;length++)for(int available=0;available<length;available++){
                byte[]input=[..Record((ushort)length),..Enumerable.Repeat((byte)0x42,available)];var c=new C(input,0,"incomplete-tail");var w=Prior();var e=Begin(c,w);var s=e.Recovered_RunToBoundary();Check(s.Phase==P.NewInsufficientReadObservation&&s.UnsupportedReadCallAddress==0x6ce582&&s.CompletedReadCalls==1&&c.Position==80,"before unobserved read: no partial advance");Check(s.LastCompletedSourceCheckpoint==0x6ce551&&s.OriginalScriptValidationReturn is null,"past length branch only");RecordSame(w,Record((ushort)length));for(int i=80;i<208;i++)Check(w.ReadByte(i)==new Recovered_FixedNpcByteObservation(0xa5,B.ExplicitPrior),"tail entirely untouched");if(length==127&&available is 0 or 126)WriteVector("short-tail",input,0,true,e,w);
            }
        });
        Test("workspace reuse preserves old tail and old snapshots keep their own cursor point",()=>{
            var w=W.NewUnknownPrior();byte[]b=[..Record(127),..Enumerable.Repeat((byte)0x77,127)];var c1=new C(b,0,"prior-independent-observation");var first=Begin(c1,w);first.Recovered_RunToBoundary();var firstSnapshot=first.Snapshot;var before=w.CopyObservations();var c2=new C(Record(128),0,"next-explicit-independent-observation");var next=Begin(c2,w);next.Recovered_RunToBoundary();for(int i=81;i<208;i++)Check(w.ReadByte(i)==before[i],"only written positions change");Check(first.Snapshot==firstSnapshot,"previous metadata does not alias new cursor");Reject<InvalidOperationException>(()=>first.Recovered_Advance());Check(next.Snapshot.OriginalScriptValidationReturn is null,"overlong branch never consulted registry");
            //Reuse the same actual cursor in a different independently admitted entry. No automatic loop continuation.
            byte[]two=[..Record(128),..Record(0)];var c=new C(two,0,"two-independent-offset-observations");var a=Begin(c,W.NewUnknownPrior());a.Recovered_RunToBoundary();var prior=a.Snapshot;var z=Begin(c,W.NewUnknownPrior());z.Recovered_RunToBoundary();Check(c.Position==160&&a.Snapshot==prior,"old source point stays80 while cursor goes160");Reject<InvalidOperationException>(()=>a.Recovered_Advance());
        });
        Test("concurrent aliases are NEW stale admissions not synthetic successful reads",()=>{
            var c=new C(Record(128),0,"shared");var w=W.NewUnknownPrior();var a=Begin(c,w);var b=Begin(c,w);a.Recovered_Advance();var before=w.CopyObservations();Reject<InvalidOperationException>(()=>b.Recovered_Advance());Check(c.Position==80&&w.CopyObservations().SequenceEqual(before),"stale operation makes no further writes");
        });
        Test("owned cursor and returned ranges cannot be changed by caller",()=>{
            byte[]input=[..Record(2),1,2];string hash=Sha(input);var c=new C(input,0,"owned");Array.Fill(input,(byte)0);var w=W.NewUnknownPrior();var e=Begin(c,w);e.Recovered_RunToBoundary();Check(c.ContentSha256==hash&&c.Position==82,"input copy and hash");Check(w.TryCopyKnownRange(80,3,out var copy)&&copy!.SequenceEqual(new byte[]{1,2,0}),"retained copied payload");copy![0]=9;Check(w.ReadByte(80).Value==1,"output copy defensive");
        });
        Test("explicit signed loop-entry and resource admission reject without effects",()=>{
            var c=new C([],0,"empty");var w=W.NewUnknownPrior();foreach(var pair in new[]{(0,0),(-1,0),(int.MinValue,0),(1,-1),(1,1),(int.MaxValue,int.MaxValue)})Reject<ArgumentException>(()=>Begin(c,w,pair.Item1,pair.Item2));Check(c.Position==0&&w.ReadByte(0).Value is null,"admission before effects");Check(Begin(c,w,int.MaxValue,int.MaxValue-1).Snapshot.ObservedLoopIndex==int.MaxValue-1,"signed positive index observation admitted");Reject<ArgumentOutOfRangeException>(()=>new C([],1,"bad"));Reject<ArgumentOutOfRangeException>(()=>new C([],-1,"bad"));Reject<ArgumentException>(()=>new C([],0,new string('x',257)));Reject<ArgumentException>(()=>new C(new byte[C.MaximumObservationBytes+1],0,"large"));
        });
        Test("terminal prefix repeat is stable and provides no fake continuation API",()=>{
            var c=new C(Record(128),0,"terminal");var w=W.NewUnknownPrior();var e=Begin(c,w);var s=e.Recovered_RunToBoundary();var prior=w.CopyObservations();for(int i=0;i<5;i++)Check(e.Recovered_Advance()==s,"stable terminal metadata");Check(w.CopyObservations().SequenceEqual(prior)&&c.Position==80,"no implicit next record");Check(typeof(E).GetMethods().All(m=>!m.Name.Contains("Spawn")&&!m.Name.Contains("Register")&&!m.GetParameters().Any(p=>typeof(Delegate).IsAssignableFrom(p.ParameterType))),"no arbitrary callback/registered override");
        });
        byte[]packed=File.ReadAllBytes(Path.Combine(args[0],"maps_s.pak"));Check(Sha(packed)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","original archive hash");var pak=new Recovered_KapkArchive(packed);var map=Recovered_MapInputs.DescribeMap(100,pak.Read("\\maps\\map_list.ini"u8),pak.Read(Recovered_MapInputs.WorldsetPath(1)),pak.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72")),1,[1]);var rows=new List<object>();int present=0,npcMembers=0,countRecords=0;object? editResult=null;
        Test("actual38 original records independently prepare at proven Maps file offsets",()=>{
            foreach(var coord in map.EnumerateRegions()){
                byte[]path=map.GetRegionPath(coord);if(!pak.TryFind(Recovered_KapkArchive.FilenameHash(path),out var entry))continue;present++;byte[]member=pak.Extract(entry);var region=Recovered_MapInputs.ParseRegion(member);if(region.FixedNpcRecords.Count>0)npcMembers++;
                foreach(var record in region.FixedNpcRecords){countRecords++;var c=new C(member,record.FileOffset,"original-member-independent-record");var w=W.NewUnknownPrior();var e=E.Recovered_BeginAt6ce51e(c,w,7,region.FixedNpcRecords.Count,record.Index);var q=e.Recovered_RunToBoundary();Check(q.Phase==P.PendingRegistryLookupAt6ce5b0&&q.OriginalScriptValidationReturn is null,"actual nonempty script stops without invented registration");Check(q.CursorPosition==record.FileOffset+80+record.ScriptPayloadLength&&q.WorldField08Operand==7&&q.ObservedLoopIndex==record.Index,"explicit independent offset and operands");RecordSame(w,record.CopyRaw80());Check(w.TryCopyKnownRange(80,record.ScriptPayloadLength,out var tail)&&tail!.SequenceEqual(record.CopyScriptPayload()),"old raw locator and actual preparation agree");Check(w.TryCopyKnownCString(80,128,out var script)&&script!.SequenceEqual(record.CopyScriptPathBytes()),"source raw script path bytes retained");for(int i=81+record.ScriptPayloadLength;i<208;i++)Check(w.ReadByte(i).Value is null,"unread original stack tail remains unknown");
                    rows.Add(new{x=coord.X,y=coord.Y,pathHex=Convert.ToHexString(path),fileId=entry!.FileId.ToString("x8"),memberSha256=Sha(member),recordIndex=record.Index,fileOffset=record.FileOffset,raw80Hex=Convert.ToHexString(record.CopyRaw80()),scriptPayloadHex=Convert.ToHexString(record.CopyScriptPayload()),scriptPathHex=Convert.ToHexString(script!),cursorAfter=q.CursorPosition,phase=q.Phase.ToString(),originalScriptValidationReturn=q.OriginalScriptValidationReturn,originalNpcCreated=false});
                    if(editResult is null){var edited=(byte[])member.Clone();BinaryPrimitives.WriteUInt16LittleEndian(edited.AsSpan(record.FileOffset+78),128);var editCursor=new C(edited,record.FileOffset,"explicit-edited-length");var editWorkspace=W.NewUnknownPrior();var edit=E.Recovered_BeginAt6ce51e(editCursor,editWorkspace,7,region.FixedNpcRecords.Count,record.Index).Recovered_RunToBoundary();Check(edit.Phase==P.PendingNameReplacementAt6ce5fc&&edit.CursorPosition==record.FileOffset+80&&edit.OriginalScriptValidationReturn is null,"edited length changes actual consumption not just catalogue");editResult=new{pathHex=Convert.ToHexString(path),recordOffset=record.FileOffset,originalSha256=Sha(member),editedSha256=Sha(edited),byteOffset=record.FileOffset+78,newLength=128,cursorAfter=edit.CursorPosition,phase=edit.Phase.ToString()};}
                }
            }
            Check(present==301&&npcMembers==36&&countRecords==38,"301 members36 nonempty38 independent preparations");
        });
        File.WriteAllText(Path.Combine(args[1],"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=passed.Count,checks,passed,originalGsExecuted=false,registryLookupsInvented=false,npcsCreated=0},Json)+"\n");
        File.WriteAllText(Path.Combine(args[1],"record-vectors.json"),JsonSerializer.Serialize(vectors,Json)+"\n");
        File.WriteAllText(Path.Combine(args[1],"map100-fixed-entry.json"),JsonSerializer.Serialize(new{packageSha256=Sha(packed),present,npcMembers,independentRecords=countRecords,originalLoopCompleted=false,editResult,records=rows},Json)+"\n");Console.WriteLine($"FIXED_NPC_ENTRY_PASS scenarios={passed.Count} checks={checks}");
    }
}
