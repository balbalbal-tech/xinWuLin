using System.Buffers.Binary;
using Jianxia2.BusinessHost;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.CheckerDrain;
using P=Jianxia2.BusinessHost.OwnerHpAdmissionFixture;

int passed=0,failed=0;
void Check(bool yes,string why="assertion"){if(!yes)throw new Exception(why);}
void Throws<T>(Action action)where T:Exception{try{action();}catch(T){return;}throw new Exception("expected "+typeof(T).Name);}
void Test(string name,Action test){try{test();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e);}}
ObjGuid hero=ObjGuid.Create(0x01020304,11);
byte[] native=Convert.FromHexString("3410000000443322111200341213007856");
byte[] expectedFrame=Convert.FromHexString("1e005500040302010b000000080000000000000000007856341200000000");
P Fixture(uint hp=0x12345678,Func<Packet,int>? send=null)=>new(7,hero,hp,send??(_=>0));
uint Cache(P f)=>f.Snapshot().CacheHp;
int Slot(P f)=>f.Snapshot().Slot;
int Count(P f)=>f.Snapshot().PendingCount;
void NativeRejected(byte[] bytes,int? len=null,ulong sender=P.Sender,int link=7)=>Throws<InvalidDataException>(()=>P.ProjectNativeHp(sender,link,bytes,len??bytes.Length,7,hero));

P? fix=null;
Test("real checker native34 then mobile85 independent golden",()=>{
 Packet? sent=null;var f=Fixture(send:p=>{sent=p;Check(Slot(fix!)==2);Check(Count(fix!)==2);return 0;});fix=f;f.RunOnce();
 Check(f.NativePacket!.SequenceEqual(native));Check(sent is not null);
 var frame=Jianxia2.Shared.FrameCodec.Encode(sent!.Opcode,sent.Payload);Check(frame.SequenceEqual(expectedFrame));
 Check(Slot(f)==2&&Count(f)==0&&Cache(f)==0x12345678&&f.Outcome==CheckerTickOutcome.Completed);
 Check(f.Checker.AsSpan(0x1a8,8).SequenceEqual(native.AsSpan(9,8)),"physical pairs retained");
 Check(f.Trace.Last()=="normal-return");fix=null;
});
Test("normal sender negative is not ACK and clears count",()=>{var f=Fixture(send:_=>-99);f.RunOnce();Check(Count(f)==0&&Slot(f)==2&&f.Trace.Contains("sender-normal:-99"));});
Test("normal sender positive clears count",()=>{var f=Fixture(send:_=>99);f.RunOnce();Check(Count(f)==0);});
Test("sender throw preserves slot cache and pending",()=>{var f=Fixture(send:_=>throw new IOException("send-failure"));Throws<IOException>(f.RunOnce);Check(Slot(f)==2&&Count(f)==2&&Cache(f)==0x12345678&&f.Outcome is null);});
Test("equal first HP causes no sender and reads once",()=>{int sends=0;var f=Fixture(100,_=>{sends++;return 0;});f.RunOnce();Check(sends==0&&Count(f)==0&&Slot(f)==2&&f.Trace.Count(s=>s==$"r4:{P.HpAddress:x}")==1);});
Test("HP second getter supplies emitted value",()=>{Packet? sent=null;var f=Fixture(send:p=>{sent=p;return 0;});f.Observe32(P.HpAddress,101,77);f.RunOnce();Check(Cache(f)==77&&AttributeCodec.Decode(sent!,ObjectPropertyType.Hero).Values.Single().RawBits==77);});
Test("dirty compare second getter may return original cache",()=>{int sends=0;var f=Fixture(send:_=>{sends++;return 0;});f.Observe32(P.HpAddress,101,100);f.RunOnce();Check(Cache(f)==100&&sends==1&&f.NativePacket is not null);});
Test("unknown preceding field throws without source slot advance",()=>{var f=Fixture();f.Forget(P.Npc+0x1800,8);Throws<InvalidOperationException>(f.RunOnce);Check(Slot(f)==1&&Count(f)==0&&Cache(f)==100&&f.NativePacket is null);});
Test("unknown later field preserves HP append before slot advance",()=>{var f=Fixture();f.Forget(P.Npc+0x1c0+4*0x0f,4);Throws<InvalidOperationException>(f.RunOnce);Check(Slot(f)==1&&Count(f)==2&&Cache(f)==0x12345678&&f.NativePacket is null);});
Test("unknown raw width never defaults zero",()=>{var f=Fixture();Throws<InvalidOperationException>(()=>f.Read8(P.Npc+0x138));Throws<InvalidOperationException>(()=>f.Read16(P.Npc+0x138));});
Test("source negative link exits before missing NPC read",()=>{var f=Fixture();f.Put32(P.Player+0x2fc,uint.MaxValue);f.Forget(P.Player+0x178,4);f.RunOnce();Check(f.Outcome==CheckerTickOutcome.NegativeLink&&Slot(f)==1&&Cache(f)==100);});
Test("source missing NPC normal exit leaves checker",()=>{var f=Fixture();f.Put64(P.NpcTable+8,0);f.RunOnce();Check(f.Outcome==CheckerTickOutcome.MissingNpc&&Slot(f)==1&&Cache(f)==100&&f.NativePacket is null);});
Test("unknown actual NPC pool fails not null fallback",()=>{var f=Fixture();f.Forget(P.NpcPool+8,4);Throws<InvalidOperationException>(f.RunOnce);Check(Slot(f)==1);});
Test("strict capacity count3 cannot admit HP",()=>{int sends=0;var f=Fixture(send:_=>{sends++;return 0;});f.Checker[0x1bc]=3;Throws<InvalidDataException>(f.RunOnce);Check(Cache(f)==100&&Count(f)==3&&Slot(f)==2&&sends==0);});
Test("count4 and5 cannot admit HP",()=>{foreach(byte n in new byte[]{4,5}){var f=Fixture();f.Checker[0x1bc]=n;Throws<InvalidDataException>(f.RunOnce);Check(Cache(f)==100&&Count(f)==n&&Slot(f)==2);}});
Test("count1 and2 admit HP prefix but refuse unmapped pending",()=>{foreach(byte n in new byte[]{1,2}){var f=Fixture();f.Checker[0x1bc]=n;Throws<InvalidDataException>(f.RunOnce);Check(Cache(f)==0x12345678&&Count(f)==n+2&&Slot(f)==2);}});
Test("preceding dirty64 second read consumes three pairs blocks HP",()=>{int sends=0;var f=Fixture(send:_=>{sends++;return 0;});f.Observe64(P.Npc+0x1800,1,0x1122334455667788);Throws<InvalidDataException>(f.RunOnce);Check(sends==0&&Cache(f)==100&&Count(f)==3&&Slot(f)==2);Check(BinaryPrimitives.ReadUInt64LittleEndian(f.Checker.AsSpan(0xa8))==0x1122334455667788);Check(f.Trace.Count(s=>s==$"r8:{P.Npc+0x1800:x}")==2);});
Test("source self route has fresh owner and captured sender order",()=>{var f=Fixture();f.RunOnce();string[] t=f.Trace.ToArray();int senderRead=Array.LastIndexOf(t,$"r8:{P.Global+0x130b20:x}");int lastOwnerFlag=Array.LastIndexOf(t,$"r4:{P.Npc+0x138:x}");int finalLink=Array.LastIndexOf(t,$"r4:{P.Player+0x2fc:x}");Check(senderRead>=0&&lastOwnerFlag>senderRead&&finalLink>lastOwnerFlag);Check(t.Count(s=>s==$"r4:{P.Player+0x2fc:x}")==2);});
Test("changed second routed link rejects before mobile enqueue",()=>{int sends=0;var f=Fixture(send:_=>{sends++;return 0;});f.Observe32(P.Player+0x2fc,7,8);Throws<InvalidOperationException>(f.RunOnce);Check(sends==0&&Slot(f)==2&&Count(f)==2);});
Test("zero captured sender is never replaced singleton",()=>{var f=Fixture();f.Put64(P.Global+0x130b20,0);Throws<InvalidOperationException>(f.RunOnce);Check(Count(f)==2&&Slot(f)==2);});
Test("high-bit accepted source value fails NEW projection preserves prefix",()=>{foreach(uint hp in new[]{0x80000000u,uint.MaxValue}){int sends=0;var f=Fixture(hp,_=>{sends++;return 0;});Throws<InvalidDataException>(f.RunOnce);Check(sends==0&&Cache(f)==hp&&Count(f)==2&&Slot(f)==2);}});
Test("common raw32 boundaries use full signed64 mobile bits",()=>{foreach(uint hp in new uint[]{0,1,65535,65536,int.MaxValue}){Packet? sent=null;var f=Fixture(hp,p=>{sent=p;return 0;});f.RunOnce();var v=AttributeCodec.Decode(sent!,ObjectPropertyType.Hero);Check(v.Guid==hero&&v.Values.Single().Index==3&&v.Values.Single().RawBits==hp&&v.Mask!.Value.Length==10);}});
Test("strict projector every truncation",()=>{for(int n=0;n<native.Length;n++)NativeRejected(native[..n]);});
Test("strict projector trailing bytes",()=>NativeRejected(native.Concat(new byte[]{0}).ToArray()));
Test("strict projector wrong provided length",()=>NativeRejected(native,16));
Test("strict projector wrong opcode and native length",()=>{var b=native.ToArray();b[0]=0x35;NativeRejected(b);b=native.ToArray();b[1]=17;NativeRejected(b);});
Test("strict projector wrong NPC identity",()=>{var b=native.ToArray();b[5]^=1;NativeRejected(b);});
Test("strict projector reversed duplicate and missing pair types",()=>{foreach((byte a,byte b) in new[]{((byte)0x13,(byte)0x12),((byte)0x12,(byte)0x12),((byte)0,(byte)0x13)}){var x=native.ToArray();x[9]=a;x[13]=b;NativeRejected(x);}});
Test("strict projector checks high type bytes",()=>{var x=native.ToArray();x[10]=1;NativeRejected(x);x=native.ToArray();x[14]=1;NativeRejected(x);});
Test("strict sender identity and recipient",()=>{Throws<InvalidOperationException>(()=>P.ProjectNativeHp(0,7,native,17,7,hero));Throws<InvalidOperationException>(()=>P.ProjectNativeHp(P.Sender,-1,native,17,7,hero));});
Test("source AOI is mandatory unavailable never self substitute",()=>{var f=Fixture();Throws<InvalidOperationException>(()=>f.Aoi64844a(1,2,new byte[1],1,100));});
Test("diagnostic snapshot owns packet and trace copies",()=>{var f=Fixture();f.RunOnce();var a=f.Snapshot();a.NativePacket![0]=0;a.Trace[0]="changed";Check(f.Snapshot().NativePacket![0]==0x34&&f.Snapshot().Trace[0]=="run-once");});
Test("projection does not give Creature or zero GUID Hero schema",()=>{Throws<InvalidOperationException>(()=>P.ProjectNativeHp(P.Sender,7,native,17,7,ObjGuid.Create(1,10)));Throws<InvalidOperationException>(()=>P.ProjectNativeHp(P.Sender,7,native,17,7,ObjGuid.Create(0,11)));});
Console.WriteLine($"RESULT {passed} passed, {failed} failed");return failed==0?0:1;
