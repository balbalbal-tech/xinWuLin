using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
static class Program
{
 static int checks;static int[] initial=[];static JsonDocument tables=null!,escape=null!;static readonly List<object> cases=[];
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Fail<T>(Action action)where T:Exception{try{action();}catch(T){checks++;return;}throw new Exception("required rejection");}
 static ConsumerBackingAdapter New(){var t=new ConsumerBackingAdapter(initial,tables.RootElement.GetProperty("tables"),escape.RootElement.GetProperty("KEscapeAI"));t.EnqueueViaRecoveredEscape();return t;}
 static void Case(string name,Action<ConsumerBackingAdapter> action){var t=New();action(t);var trace=t.Prior.Events;cases.Add(new{name,operations=trace.Count,traceSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",trace)))).ToLowerInvariant(),trace});}
 static void Untouched(ConsumerBackingAdapter t){Eq(t.Prior.Raw32(0x22f0),-777);Eq(t.Prior.Raw32(0x2308),-777);Eq(t.Prior.Raw32(0x2320),-777);Eq(t.Dispatches,0);}
 static void Popped(ConsumerBackingAdapter t){Eq(t.Prior.Count,0);Eq(t.Prior.Raw(0x24c5,1),1UL);Eq(t.Prior.Raw32(0x244c),0);Eq(t.Prior.Raw32(0x2450),-210);}
 static void AcceptedPrefix(ConsumerBackingAdapter t){Fail<DispatchRequired>(t.Run);Popped(t);int[] expected=[2,-210,-200,37,0,0];for(int i=0;i<6;i++){Eq(t.Prior.Raw32(0x22f0+(ulong)i*4),expected[i]);Eq(t.Prior.Raw32(0x2308+(ulong)i*4),expected[i]);}Eq(t.Prior.Raw32(0x2320),-777);Eq(t.Dispatches,1);}
 static void Main()
 {
  initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
  tables=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"native-tables.json")));escape=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"escape-vtables.json")));
  Case("actual Escape9 enqueue then original consumer prefix to DispatchRequired",AcceptedPrefix);
  foreach(int action in new[]{2,8,9,10,11,14,15,16})Case($"action{action} retains queued command2",t=>{t.M.I(0x1140,action);t.Prior.Events.Clear();t.Run();Eq(t.Prior.Count,1);Eq(t.Prior.Raw32(0x244c),2);Untouched(t);Eq(t.Prior.Events.Count(s=>s=="R4@244c=2"),action==2?8:6);});
  Case("action21 gate pop rejects without consumer copy",t=>{t.M.I(0x1140,21);t.Prior.Events.Clear();t.Run();Popped(t);Untouched(t);Eq(t.Prior.Events.Count(s=>s=="R4@244c=2"),9);});
  foreach(int action in new[]{1,3,6,12,17,20,22,-1,int.MinValue})Case($"action unsigned branch{action} accepts prefix",t=>{t.M.I(0x1140,action);t.Prior.Events.Clear();AcceptedPrefix(t);Eq(t.Prior.Events.Count(s=>s=="R4@244c=2"),7);});
  Case("action7 remains required no skill lookup default",t=>{t.M.I(0x1140,7);Fail<InvalidOperationException>(t.Run);Eq(t.Prior.Count,1);Untouched(t);});
  Case("linked kind7 remains required before linked object reads",t=>{t.M.I(0x115c,7);Fail<InvalidOperationException>(t.Run);Eq(t.Prior.Count,1);Untouched(t);});
  foreach(int count in new[]{0,-1})Case($"nonpositive queue count{count} does not call gate",t=>{t.M.Put(0x24c4,unchecked((byte)count),1);t.Run();Eq(t.GateCalls,0);Untouched(t);});
  // Changes at EACH original command read are rejected at the next original read.
  for(int point=1;point<=6;point++){int at=point;Case($"changed command after original read{at} is not cached as2",t=>{int n=0;t.Prior.AfterRead=s=>{if(s=="R4@244c=2"&&++n==at)t.M.I(0x244c,3);};Fail<InvalidOperationException>(t.Run);Eq(t.Prior.Count,1);Untouched(t);});}
  Case("last gate read changed command rejected before first copy",t=>{int n=0;t.Prior.AfterRead=s=>{if(s=="R4@244c=2"&&++n==7)t.M.I(0x244c,24);};Fail<InvalidOperationException>(t.Run);Eq(t.Prior.Count,1);Untouched(t);});
  Case("legitimate pop reveals different command3 head without revalidating it",t=>{t.M.Put(0x24c4,2,1);t.M.I(0x2464,3);Fail<DispatchRequired>(t.Run);Eq(t.Prior.Count,1);Eq(t.Prior.Raw32(0x244c),0);Eq(t.Prior.Raw32(0x2464),3);Eq(t.Prior.Raw32(0x22f0),2);Eq(t.Prior.Raw32(0x2308),2);Eq(t.Dispatches,1);});
  Case("action21 pop new command25 head needs no command2 assertion",t=>{t.M.I(0x1140,21);t.M.Put(0x24c4,2,1);t.M.I(0x2464,25);t.Run();Eq(t.Prior.Count,1);Eq(t.Prior.Raw32(0x2464),25);Untouched(t);});
  Case("consumer slot copies are interleaved not preloaded24 bytes",t=>{t.Prior.AfterWrite=s=>{if(s.StartsWith("W8@22f0="))t.M.I(0x2454,-999);};Fail<DispatchRequired>(t.Run);Eq(t.Prior.Raw32(0x22f8),-999);Eq(t.Prior.Raw32(0x2310),-999);Popped(t);});
  Case("missing third slot read preserves first two writes and queued head",t=>{t.Prior.AfterWrite=s=>{if(s.StartsWith("W8@22f8="))t.M.Bytes.Remove(0x245c);};Fail<KeyNotFoundException>(t.Run);Eq(t.Prior.Raw32(0x22f0),2);Eq(t.Prior.Raw32(0x22f8),-200);Eq(t.Prior.Raw32(0x2300),-777);Eq(t.Prior.Count,1);Eq(t.Dispatches,0);});
  Case("after pop raw snapshot failure preserves queue mutation and first raw write",t=>{t.Prior.AfterWrite=s=>{if(s.StartsWith("W8@2308="))t.M.Bytes.Remove(0x22f8);};Fail<KeyNotFoundException>(t.Run);Popped(t);Eq(t.Prior.Raw32(0x2308),2);Eq(t.Prior.Raw32(0x2310),-777);Eq(t.Dispatches,0);});
  Case("changed action after original read is not silently reread",t=>{t.Prior.AfterRead=s=>{if(s=="R4@1140=0")t.M.I(0x1140,7);};AcceptedPrefix(t);});
  Case("foreign consumer view cannot borrow original actor identity",t=>{Fail<InvalidOperationException>(()=>t.Consumer.ConsumeOne5AF3CC(new ConsumerBackingAdapter.View(t)));Eq(t.Prior.Count,1);Untouched(t);});
  Console.WriteLine(JsonSerializer.Serialize(new{passed=true,scenarios=cases.Count,checks,scope="synthetic shared-backing actual recovered Escape enqueue and fixed-command2 gate/consumer prefix only; dispatch remains Required; no GS, skills, packet delivery or movement",cases},new JsonSerializerOptions{WriteIndented=true}));
 }
}
