using System.Reflection;using System.Text.Json;using Jianxia2.Server.GS.Actors;
using M=Jianxia2.Server.GS.Actors.Recovered_Player87328Member;using G=Jianxia2.Server.GS.Actors.New_OwnedPlayer87328Members;using K=Jianxia2.Server.GS.Actors.Recovered_Player87328ByteKind;using P=Jianxia2.Server.GS.Actors.New_Player87328Point;using GP=Jianxia2.Server.GS.Actors.New_Player87328CohortPoint;
static class Program
{
 static int checks,faults;static JsonElement[] members=[];static JsonElement[] identities=[];
 static void C(bool x,string s){checks++;if(!x)throw new Exception("FAIL: "+s);}
 static T R<T>(Action a,string s)where T:Exception{try{a();}catch(Exception e){if(e is T t){checks++;return t;}throw new Exception("FAIL wrong error: "+s,e);}throw new Exception("FAIL missing error: "+s);}
 static object? Field(object x,string s)=>x.GetType().GetField(s,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(x);
 static void Set(object x,string s,object? v)=>x.GetType().GetField(s,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(x,v);
 static M Create(int i)=>i switch{0=>M.Recovered_ConstructAt4f2a98(),1=>M.Recovered_ConstructAtA2491c(),_=>M.Recovered_ConstructAtA3cfa4()};
 static Recovered_Player87328Byte[] Oracle(int p,int count=int.MaxValue)
 {
  var b=new Recovered_Player87328Byte[members[p].GetProperty("representedExtent").GetInt32()];
  foreach(var w in members[p].GetProperty("writes").EnumerateArray().Take(count))
  {int offset=w.GetProperty("offset").GetInt32(),width=w.GetProperty("width").GetInt32();long value=w.GetProperty("value").GetInt64();var kind=Enum.Parse<K>(w.GetProperty("kind").GetString()!);for(int i=0;i<width;i++)b[offset+i]=kind switch{K.Scalar=>new(kind,unchecked((byte)((ulong)value>>(8*Math.Min(i,7)))),null,null,null),K.SelfReference=>new(kind,null,null,(int)value,null),K.SymbolicVtable=>new(kind,null,(int)value,null,"_ZTV11KAntiPlugin+16"),_=>new(kind,null,(int)value,null,identities.Single(x=>x.GetProperty("address").GetInt32()==value).GetProperty("symbol").GetString())};}
  return b;
 }
 static void CheckBytes(M m,Recovered_Player87328Byte[] expected){for(int i=0;i<expected.Length;i++)C(m.ObserveRelativeByte(i)==expected[i],"actual known/scalar/self/symbol/unknown byte "+i);}
 static void Calls(Recovered_Player87328Call[] actual,JsonElement rows){var e=rows.EnumerateArray().ToArray();C(actual.Length==e.Length,"source call count");for(int i=0;i<e.Length;i++)C(actual[i]==new Recovered_Player87328Call(e[i].GetProperty("site").GetInt32(),e[i].GetProperty("target").GetInt32()),"actual source call order");}
 static void Normal()
 {
  for(int round=0;round<8;round++)for(int p=0;p<3;p++)
  {
   using var m=Create(p);using var other=Create(p);var view=m.BorrowView();CheckBytes(m,Oracle(p));C(m.SourceEntry==members[p].GetProperty("entry").GetInt32()&&m.SourcePlayerOffset==members[p].GetProperty("playerOffset").GetInt32()&&m.NativeSize is null,"bounded source identity without native sizeof");
   C(m.ProvedClassName==(p==0?"KAntiPlugin":null),"only exact vtable-proved class name retained");
   for(int i=m.RepresentedExtent;i<members[p].GetProperty("placementWidth").GetInt32()+8;i++)C(m.ObserveRelativeByte(i).Kind==K.Unknown,"unwritten placement gap unknown");R<ArgumentOutOfRangeException>(()=>m.ObserveRelativeByte(-1),"negative offset");
   var writes=m.CopyConstructionWrites();var expected=members[p].GetProperty("writes").EnumerateArray().ToArray();C(writes.Length==expected.Length,"source write count");for(int i=0;i<writes.Length;i++){var w=expected[i];C(writes[i]==new Recovered_Player87328Write(w.GetProperty("site").GetInt32(),w.GetProperty("offset").GetInt32(),w.GetProperty("width").GetInt32(),Enum.Parse<K>(w.GetProperty("kind").GetString()!),w.GetProperty("value").GetInt64()),"exact write order including header repeats");}Calls(m.CopyConstructionCalls(),members[p].GetProperty("normalCalls"));writes[0]=default;C(m.CopyConstructionWrites()[0].Site!=0,"defensive source metadata");
   byte[]? data=null;object?[]? instances=null;Recovered_Player87328FunctionIdentity?[]? funcs=null;Recovered_FreshCircularHeader? header=null;
   if(p==0)
   {
    var poison=new object();Set(m,"vptr",123);Set(m,"pointer08",poison);Set(m,"pointer08Known",true);
    m.Fault=(s,at,i)=>{if(at!=P.CleanupWrite)return;if(i==0)C((int)Field(s,"vptr")! ==0x1c20d70&&ReferenceEquals(Field(s,"pointer08"),poison),"actual destructor vptr write precedes pointer write");else C(Field(s,"pointer08") is null&&(bool)Field(s,"pointer08Known")!,"actual +08 null source write");};
   }
   if(p==1)
   {
    header=(Recovered_FreshCircularHeader)Field(m,"header")!;var h2=(Recovered_FreshCircularHeader)Field(other,"header")!;C(header.SourceConstructorEntry==0xa2c1ca&&!ReferenceEquals(header,h2)&&!ReferenceEquals(header.Sentinel,h2.Sentinel),"actual independently owned reused header with truthful entry");
    data=(byte[])Field(m,"bytes")!;data[3]=0x57;C(view.ObserveRelativeByte(3).Value==0x57,"view reads actual72B backing");Array.Fill(data,(byte)0xa5);
   }
   if(p==2)
   {
    instances=(object?[])Field(m,"instances")!;funcs=(Recovered_Player87328FunctionIdentity?[])Field(m,"functions")!;
    for(int i=0;i<4;i++){var id=m.GetFunctionIdentity(i);C(!id.NativeCallable&&id.SourceAddress==identities[i].GetProperty("address").GetInt32()&&id.SourceSymbol==identities[i].GetProperty("symbol").GetString()&&ReferenceEquals(id,funcs[i]),"real held creator identity, never callback implementation");}
    funcs[0]=new("test-only-symbol",123);C(view.ObserveRelativeByte(0).Address==123&&view.ObserveRelativeByte(0).Symbol=="test-only-symbol","function observations read held references");funcs[0]=Player87328Facts.Functions[0];
   }
   m.Dispose();m.Dispose();var summary=m.CopyCleanupSummary();C(summary.SourceReads==members[p].GetProperty("cleanupReads").GetInt32()&&summary.SourceWrites==members[p].GetProperty("cleanupWrites").GetArrayLength()&&summary.NewClearedBytes==(p==1?72:0)&&summary.NewDroppedReferences==(p==0?0:2)&&!summary.NewPartialFailureCleanup,"source cleanup separated from actual NEW resource drop");
   C(m.ObserveLifetime()==new New_Player87328Lifetime(New_Player87328Stage.Disposed,false,1),"idempotent owned lifetime");R<ObjectDisposedException>(()=>view.ObserveRelativeByte(0),"retained member view invalidated");C(other.ObserveLifetime().Stage==New_Player87328Stage.Live,"other actual owner preserved");Calls(m.CopyFreshCleanupCalls(),members[p].GetProperty("freshCleanupCalls"));
   if(p==0){var c=m.CopyLatestSourceCleanupWrites();C(c.Length==2&&c[0].Site==0x4f2acf&&c[1].Site==0x4f2ad6,"two exact actually executed cleanup stores");}
   if(data is not null)C(data.All(x=>x==0)&&Field(m,"bytes") is null,"retained actual backing physically cleared and dropped");
   if(header is not null)C(ReferenceEquals(header.LinkAt00,header.Sentinel)&&ReferenceEquals(header.LinkAt08,header.Sentinel)&&Field(m,"header") is null,"immutable old header unchanged; only reference dropped");
   if(instances is not null)C(instances.All(x=>x is null)&&funcs!.All(x=>x is null)&&Field(m,"instances") is null&&Field(m,"functions") is null,"actual reference arrays cleared and dropped");
  }
 }
 static void ConstructionFailures()
 {
  int[][] stages=[[0,1],[0,10,1,2,3],[0,10,11,1,2,3,4,5,6]];
  for(int profile=0;profile<3;profile++)foreach(var target in stages[profile].Select(x=>(P.Construction,x)).Append((P.BeforePublication,0)))
  {
   var error=new Exception("managed ctor boundary");M? held=null;byte[]? bytes=null;Recovered_Player87328FunctionIdentity?[]? funcs=null;Recovered_Player87328View? view=null;int pp=profile;
   var actual=R<Exception>(()=>M.New_TestConstruct(profile,(s,at,i)=>{if(at!=target.Item1||i!=target.Item2)return;held=s;view=s.BorrowView();int count=at==P.BeforePublication?int.MaxValue:pp==0?(i==1?1:0):pp==1?(i is 0 or 10?0:i==1?4:i==2?5:6):i is 0 or 10 or 11?0:i;
    CheckBytes(s,Oracle(pp,count));bytes=Field(s,"bytes") as byte[];funcs=Field(s,"functions") as Recovered_Player87328FunctionIdentity?[];if(bytes is not null)Array.Fill(bytes,(byte)0x8c);throw error;}),"member construction failure");faults++;
   C(ReferenceEquals(actual,error)&&held!.ObserveLifetime().Stage==New_Player87328Stage.Disposed&&!held.ObserveLifetime().HoldsState,"same error and actual partial owner cleanup");C(held!.CopyConstructionCalls().Length==0&&held.CopyFreshCleanupCalls().Length==0&&held.CopyCleanupSummary().NewPartialFailureCleanup,"no native EH claim for unpublished managed failure");R<ObjectDisposedException>(()=>view!.ObserveRelativeByte(0),"failed constructor retained guard");if(bytes is not null)C(bytes.All(x=>x==0),"failed actual buffer cleared");if(funcs is not null)C(funcs.All(x=>x is null),"failed actual function references cleared");
  }
 }
 sealed class Uncalled : IDisposable{public int Calls;public void Dispose(){Calls++;}}
 static void NonfreshAndRetry()
 {
  foreach(string name in new[]{"linkAt00","linkAt08"})
  {
   using var m=Create(1);var view=m.BorrowView();var h=(Recovered_FreshCircularHeader)Field(m,"header")!;var other=Recovered_FreshCircularHeader.Recovered_ConstructAtA2c1ca();Set(h,name,other.Sentinel);var bytes=Field(m,"bytes");R<InvalidOperationException>(m.Dispose,"nonfresh circular refusal");faults++;
   C(ReferenceEquals(Field(m,"header"),h)&&ReferenceEquals(Field(m,"bytes"),bytes)&&m.ObserveLifetime().Stage==New_Player87328Stage.CleanupIncomplete,"same header and backing retained");R<ObjectDisposedException>(()=>view.ObserveRelativeByte(72),"failed cleanup view closed");
   // Restore only the deliberate test poison. Production retry performs no repair.
   Set(h,name,h.Sentinel);m.Dispose();C(m.ObserveLifetime().CleanupAttempts==2&&!m.ObserveLifetime().HoldsState,"retry actually drains retained header/buffer");
  }
  for(int index=0;index<4;index++)
  {
   using var m=Create(2);var array=(object?[])Field(m,"instances")!;var functions=Field(m,"functions");var uncalled=new Uncalled();array[index]=uncalled;R<InvalidOperationException>(m.Dispose,"unknown nonfresh virtual cleanup refusal");faults++;
   C(uncalled.Calls==0&&ReferenceEquals(Field(m,"instances"),array)&&ReferenceEquals(Field(m,"functions"),functions)&&ReferenceEquals(array[index],uncalled)&&(int)Field(m,"cleanupReads")! == index+1,"real ordered slot read; no invented virtual callback or early drop");array[index]=null; // explicit test-only restoration
   m.Dispose();C(m.CopyCleanupSummary().SourceReads==4&&m.CopyCleanupSummary().SourceWrites==0&&m.ObserveLifetime().CleanupAttempts==2,"fresh retry reads actual slots and performs no source null rewrites");
  }
  var error=new Exception("source cleanup write boundary");var anti=Create(0);Set(anti,"pointer08",new object());anti.Fault=(_,at,i)=>{if(at==P.CleanupWrite&&i==0)throw error;};C(ReferenceEquals(R<Exception>(anti.Dispose,"partial actual cleanup"),error),"same cleanup error");faults++;C(anti.CopyLatestSourceCleanupWrites().Length==1&&Field(anti,"pointer08") is not null&&anti.ObserveLifetime().HoldsState,"partial source vptr write retained without fabricated +08 write");anti.Fault=null;anti.Dispose();C(anti.CopyLatestSourceCleanupWrites().Length==2&&anti.ObserveLifetime().CleanupAttempts==2,"retry performs both source stores");
 }
 static void Cohort()
 {
  using(var group=G.New_ConstructSourceOrder())
  {
   C(group.ConstructedMembers==3&&group.LiveHeldMembers==3,"actual3-member order only");var held=Enumerable.Range(0,3).Select(group.HeldForTest).ToArray();var views=Enumerable.Range(0,3).Select(group.BorrowView).ToArray();for(int p=0;p<3;p++){C(held[p]!.SourceEntry==members[p].GetProperty("entry").GetInt32(),"real source factory per cohort slot");for(int i=0;i<held[p]!.RepresentedExtent;i++)C(views[p].ObserveRelativeByte(i)==held[p]!.ObserveRelativeByte(i),"same actual held instance");}group.Dispose();group.Dispose();C(group.CopyCleanupOffsets().SequenceEqual(new[]{0x87558,0x874f8,0x87328}),"actual reverse-order cohort cleanup");foreach(var v in views)R<ObjectDisposedException>(()=>v.ObserveRelativeByte(0),"cohort retained view guard");
  }
  var points=Enumerable.Range(0,3).SelectMany(i=>new[]{(GP.BeforeMember,i),(GP.AfterMember,i)}).Append((GP.BeforePublication,3));
  foreach(var target in points)
  {
   var error=new Exception("cohort construction boundary");G? owner=null;int count=-1;var actual=R<Exception>(()=>G.New_TestConstruct((g,at,i)=>{if(at==target.Item1&&i==target.Item2){owner=g;count=g.ConstructedMembers;C(Enumerable.Range(count,3-count).All(j=>g.HeldForTest(j) is null),"no later member preexecuted");throw error;}}),"cohort fault");faults++;
   C(ReferenceEquals(actual,error)&&owner!.LiveHeldMembers==0&&owner.Stage==New_Player87328Stage.Disposed,"same error and real predecessors drained");C(owner!.CopyCleanupOffsets().SequenceEqual(new[]{0x87328,0x874f8,0x87558}.Take(count).Reverse()),"actual completed prefix cleanup order");
  }
  using var partial=G.New_ConstructSourceOrder();var view=partial.BorrowView(2);var member=partial.HeldForTest(2)!;var slots=(object?[])Field(member,"instances")!;var poison=new Uncalled();slots[1]=poison;var keeper=R<New_Player87328CohortCleanupException>(partial.Dispose,"actual nonfresh cohort refusal");faults++;
  C(partial.LiveHeldMembers==1&&ReferenceEquals(partial.HeldForTest(2),member)&&partial.CopyCleanupOffsets().SequenceEqual(new[]{0x874f8,0x87328})&&poison.Calls==0,"failed actual member retained while other2 drain");R<ObjectDisposedException>(()=>view.ObserveRelativeByte(0),"cohort failure guard");slots[1]=null; // test-only restoration
  keeper.New_RetryCleanup();C(partial.LiveHeldMembers==0&&partial.CopyCleanupOffsets().Last()==0x87558,"retained cohort retry actually releases same member");
  var operation=new Exception("operation before cohort publication");G? failed=null;object?[]? retained=null;var combined=R<AggregateException>(()=>G.New_TestConstruct((g,at,i)=>{if(at==GP.AfterMember&&i==2){failed=g;retained=(object?[])Field(g.HeldForTest(2)!,"instances")!;retained[0]=new Uncalled();throw operation;}}),"operation then retained cleanup");faults++;
  C(ReferenceEquals(combined.InnerExceptions[0],operation)&&combined.InnerExceptions[1] is New_Player87328CohortCleanupException&&failed!.LiveHeldMembers==1,"operation-first errors preserve actual failed owner");retained![0]=null;((New_Player87328CohortCleanupException)combined.InnerExceptions[1]).New_RetryCleanup();C(failed!.LiveHeldMembers==0,"nested actual cleanup retry");
 }
 static void Main()
 {
  using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"contract.json")));members=doc.RootElement.GetProperty("members").EnumerateArray().ToArray();identities=doc.RootElement.GetProperty("functionIdentities").EnumerateArray().ToArray();Normal();ConstructionFailures();NonfreshAndRetry();Cohort();Console.WriteLine($"PASS: {checks} assertions; {faults} bounded failure/refusal cases;3 actual members; no creator/check callbacks; retained actual owner retry");
 }
}
