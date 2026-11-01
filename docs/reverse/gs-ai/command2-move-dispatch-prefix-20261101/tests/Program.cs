using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using GsAiStaticRecovery.Command2MoveDispatch;
static class Program
{
 static int checks;static int[] initial=[];static JsonDocument tables=null!,escape=null!;static readonly List<object> cases=[];
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Fail<T>(Action action)where T:Exception{try{action();}catch(T){checks++;return;}throw new Exception("required rejection");}
 static ConsumerBackingAdapter New(){var t=new ConsumerBackingAdapter(initial,tables.RootElement.GetProperty("tables"),escape.RootElement.GetProperty("KEscapeAI"));t.EnqueueViaRecoveredEscape();return t;}
 static void Case(string name,Action<ConsumerBackingAdapter> action){var t=New();action(t);var trace=t.Prior.Events;cases.Add(new{name,operations=trace.Count,traceSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",trace)))).ToLowerInvariant(),trace});}
 static void InitCurrent(ConsumerBackingAdapter t){int[] fields=[2,10,20,30,40,50];for(int i=0;i<6;i++)t.M.I(0x22f0+(ulong)i*4,fields[i]);t.Prior.Events.Clear();}
 static void PostUntouched(ConsumerBackingAdapter t){Eq(t.Prior.Raw32(0x2320),-777);Eq(t.Prior.Raw32(0x2328),-777);Eq(t.Prior.Raw32(0x2330),-777);}
 static void Main()
 {
  initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
  tables=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"native-tables.json")));escape=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"escape-vtables.json")));
  foreach(int count in new[]{3,4,5})Case($"real recovered enqueue plus synthetic backlog{count} consumed then rejected without movement",t=>{
   t.M.Put(0x24c4,(byte)count,1);t.M.I(0x2464,25);t.Run();Eq(t.Prior.Count,count-1);Eq(t.Prior.Raw32(0x244c),0);Eq(t.Prior.Raw32(0x2464),25);Eq(t.Dispatches,1);Eq(t.Prior.Raw(0x1158,1),0UL);PostUntouched(t);
   int[] fields=[2,-210,-200,37,0,0];for(int i=0;i<6;i++){Eq(t.Prior.Raw32(0x22f0+(ulong)i*4),fields[i]);Eq(t.Prior.Raw32(0x2308+(ulong)i*4),fields[i]);}
  });
  foreach(int count in new[]{1,2})Case($"post-pop remaining{count-1} reaches original continuation Required",t=>{
   t.M.Put(0x24c4,(byte)count,1);t.M.I(0x2464,3);Fail<MovePrepareContinuationRequired>(t.Run);Eq(t.Prior.Count,count-1);Eq(t.Prior.Raw32(0x244c),0);Eq(t.Prior.Raw32(0x22f0),2);Eq(t.Prior.Raw32(0x2308),2);Eq(t.Prior.Raw(0x1158,1),0UL);PostUntouched(t);
  });
  foreach(int count in new[]{-128,-1,0,1,2,127})Case($"direct preparation signed byte count{count}",t=>{
   InitCurrent(t);t.M.Put(0x24c4,unchecked((byte)count),1);
   if(count>1)Eq(MovePreparePrefix.Prepare5B63E0(t.Actor),0);else Fail<MovePrepareContinuationRequired>(()=>MovePreparePrefix.Prepare5B63E0(t.Actor));
   Eq(t.Prior.Raw(0x24c4,1),unchecked((ulong)(byte)count));Eq(t.Prior.Raw(0x1158,1),77UL);
  });
  foreach(int flag in new[]{0,1,2,255})Case($"wrapper restore flag{flag} after callback observation",t=>{
   InitCurrent(t);t.M.Put(0x24c4,2,1);t.Prior.AfterRead=s=>{if(s=="R1@24c4=2"){t.M.Put(0x1158,(byte)flag,1);t.M.I(0x22f4,999);t.M.I(0x22f8,888);t.M.I(0x2300,777);}};
   Eq(t.DispatchOnly(),0);Eq(t.Prior.Raw32(0x22f4),flag==1?999:10);Eq(t.Prior.Raw32(0x22f8),flag==1?888:20);Eq(t.Prior.Raw32(0x2300),flag==1?777:40);Eq(t.Prior.Raw(0x1158,1),(ulong)flag);Eq(t.Prior.Count,2);
  });
  Case("snapshot QWORD observations are sequential not atomic",t=>{
   InitCurrent(t);t.M.Put(0x24c4,2,1);bool changed=false;t.Prior.AfterRead=s=>{if(!changed&&s.StartsWith("R8@22f0=")){changed=true;t.M.I(0x22f8,321);}};Eq(t.DispatchOnly(),0);Eq(t.Prior.Raw32(0x22f8),321);
  });
  foreach(int read in new[]{1,2,3})Case($"changed command at original dispatch or preparation read{read}",t=>{
   InitCurrent(t);t.M.Put(0x24c4,2,1);int n=0;t.Prior.AfterRead=s=>{if(s=="R4@22f0=2"&&++n==read)t.M.I(0x22f0,18);};
   if(read<3)Fail<InvalidOperationException>(()=>t.DispatchOnly());else Eq(t.DispatchOnly(),0);
   Eq(t.Prior.Raw32(0x22f0),read<3?18:2);Eq(t.Prior.Raw(0x1158,1),0UL);Eq(t.Prior.Count,2);
  });
  Case("unsupported dispatch arm preserves prior clear not fake movement",t=>{InitCurrent(t);t.M.I(0x22f0,3);Fail<InvalidOperationException>(()=>t.DispatchOnly());Eq(t.Prior.Raw(0x1158,1),0UL);Eq(t.Prior.Raw32(0x22f0),3);});
  Case("snapshot missing third QWORD preserves clear without restore",t=>{InitCurrent(t);t.M.Bytes.Remove(0x2300);Fail<KeyNotFoundException>(()=>t.DispatchOnly());Eq(t.Prior.Raw(0x1158,1),0UL);Eq(t.Prior.Raw32(0x22f0),2);});
  Case("Required continuation is not finally restoring current fields",t=>{
   InitCurrent(t);t.M.Put(0x24c4,1,1);t.Prior.AfterRead=s=>{if(s=="R1@24c4=1")t.M.I(0x22f4,999);};Fail<MovePrepareContinuationRequired>(()=>t.DispatchOnly());Eq(t.Prior.Raw32(0x22f4),999);Eq(t.Prior.Count,1);
  });
  Case("partial restoration failure preserves first restored QWORD",t=>{
   InitCurrent(t);t.M.Put(0x24c4,2,1);bool restoring=false;t.Prior.AfterRead=s=>{if(s=="R1@24c4=2"){t.M.I(0x22f4,999);t.M.I(0x22f8,888);restoring=true;}};
   t.Prior.AfterWrite=s=>{if(restoring&&s.StartsWith("W8@22f0="))throw new IOException("synthetic observation fault");};Fail<IOException>(()=>t.DispatchOnly());Eq(t.Prior.Raw32(0x22f4),10);Eq(t.Prior.Raw32(0x22f8),888);
  });
  Case("unchanged gate action21 pop does not reach dispatcher",t=>{t.M.I(0x1140,21);t.Run();Eq(t.Prior.Count,0);Eq(t.Dispatches,0);Eq(t.Prior.Raw(0x1158,1),77UL);PostUntouched(t);});
  Case("foreign canonical actor rejected before byte write",t=>{Fail<InvalidOperationException>(()=>t.Dispatch5AE43E(new ConsumerBackingAdapter.View(t)));Eq(t.Prior.Raw(0x1158,1),77UL);Eq(t.Prior.Count,1);});
  Console.WriteLine(JsonSerializer.Serialize(new{passed=true,scenarios=cases.Count,checks,scope="synthetic same-backing command2 dispatch wrapper plus initial backlog rejection only; original consumer reused; continuing preparation Required; no GS execution, skills, packet or movement",cases},new JsonSerializerOptions{WriteIndented=true}));
 }
}
