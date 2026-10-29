using System.Text.Json;
static class Program {
 static int checks; static readonly List<string> cases=new(); static int[] initial=null!;static JsonDocument tables=null!;
 static RetentionBridge New()=>new(initial,tables.RootElement.GetProperty("tables"));
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string name,Action a){a();cases.Add(name);}
 static void Reject<T>(Action a,string? message=null)where T:Exception{try{a();}catch(T e)when(message is null||e.Message==message){checks++;return;}throw new Exception("required failure");}
 static OwnershipBackingAdapter Bind(RetentionBridge b,ulong baseline){b.F.M.U(0x1fa8,baseline);var a=new OwnershipBackingAdapter(b.F.M,b.F.A);b.Native.Restore=a.Restore;return a;}
 static ulong Seed9(RetentionBridge b,ulong root=0x3000){const ulong address=0xd0000,table=0x1c217b0;b.F.M.AddStrategy(address);b.F.M.U(address,table);b.F.M.U(table+0x30,0x55adb6);b.F.M.U(root+0x1308e8+9*8,address);return address;}
 static void Main(){
  initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(x=>x.GetInt32()).ToArray();tables=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"native-tables.json")));
  Case("same current baseline still invokes original no-op",()=>{var b=New();var a=Bind(b,RetentionBridge.S);a.Restore();Eq(a.NoOpCalls,1);Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(b.U64(0x1fa8),RetentionBridge.S);});
  Case("null baseline writes current null after callback",()=>{var b=New();var a=Bind(b,0);a.Restore();Eq(a.NoOpCalls,1);Eq(b.U64(0x1fa0),0UL);Eq(b.U64(0x1fa8),0UL);});
  Case("null current skips callback and restores actual other canonical strategy",()=>{var b=New();var s=b.F.M.AddStrategy(0xd0000);b.F.M.U(s.Address,RetentionBridge.T);var a=Bind(b,s.Address);b.F.M.U(0x1fa0,0);a.Restore();Eq(a.NoOpCalls,0);Eq(b.U64(0x1fa0),s.Address);});
  Case("baseline captured once even if callback lookup changes baseline",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.AfterRead=trace=>{if(trace.StartsWith($"R8@{RetentionBridge.T+0x30:x}="))b.F.M.U(0x1fa8,0);};a.Restore();b.F.M.AfterRead=null;Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(b.U64(0x1fa8),0UL);Eq(a.NoOpCalls,1);});
  Case("third current read nullable receiver is not repaired",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.AfterRead=trace=>{if(trace.StartsWith($"R8@{RetentionBridge.T+0x30:x}="))b.F.M.U(0x1fa0,0);};a.Restore();b.F.M.AfterRead=null;Eq(a.NoOpCalls,1);Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("unknown callback stays required without current write",()=>{var b=New();var a=Bind(b,0);b.F.M.U(RetentionBridge.T+0x30,0xdead);Reject<InvalidOperationException>(a.Restore,"required original ownership callback");Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(a.NoOpCalls,0);});
  Case("missing baseline bytes do not become null",()=>{var b=New();var a=new OwnershipBackingAdapter(b.F.M,b.F.A);Reject<KeyNotFoundException>(a.Restore);Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("dead strategy rejected not resurrected",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.RequireStrategy(RetentionBridge.S).Live=false;Reject<InvalidOperationException>(a.Restore);Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("same address foreign actor rejected",()=>{var b=New();Reject<InvalidOperationException>(()=>new OwnershipBackingAdapter(b.F.M,new Actor(b.F.M,b.F.A.Address)),"required canonical ownership actor");});
  Case("foreign adapter view cannot enter current holder",()=>{var b=New();var a=Bind(b,0);var c=New();var other=Bind(c,RetentionBridge.S);var value=other.ReadCurrentA8();Reject<InvalidOperationException>(()=>a.WriteCurrentA8(value),"required same ownership adapter");Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("actual scheduler timeout restores then clears then stamps consumer required",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.I(0x1f64,1);Reject<ConsumerRequired>(b.Run);Eq(a.NoOpCalls,1);Eq(b.Native.Restores,1);Eq(b.F.A.ReadI32(0xf64),0);Eq(b.F.A.ReadU32(0xefc),0u);Eq(b.F.A.ReadI32(0xf00),0);Eq(b.F.A.ReadI32(0xf24),1);Eq(b.F.A.ReadI32(0xf5c),0);Eq(b.U32(0x1ef8),100u);Eq(b.Dispatches,1);Eq(b.Consumers,1);});
  Case("actual scheduler strict timeout equality does not restore",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.I(0x1f64,82);b.F.M.I(0x1efc,999);Reject<ConsumerRequired>(b.Run);Eq(a.NoOpCalls,0);Eq(b.Native.Restores,0);Eq(b.F.A.ReadI32(0xf64),82);});
  Case("actual scheduler restore null leaves null rather than recreates strategy",()=>{var b=New();var a=Bind(b,0);b.F.M.I(0x1f64,1);Reject<ConsumerRequired>(b.Run);Eq(a.NoOpCalls,1);Eq(b.U64(0x1fa0),0UL);Eq(b.U32(0x1ef8),100u);});
  Case("default unbound restore remains required before target clear",()=>{var b=New();b.F.M.I(0x1f64,1);Reject<InvalidOperationException>(b.Run,"required original restore");Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.U32(0x1ef8),0u);});
  Case("slot9 same backing switch preserves baseline then original restore",()=>{var b=New();var a=Bind(b,RetentionBridge.S);var target=Seed9(b);a.Switch(9);Eq(b.U64(0x1fa0),target);Eq(b.U64(0x1fa8),RetentionBridge.S);Eq(a.NoOpCalls,1);a.Restore();Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(a.NoOpCalls,2);});
  Case("negative registry index returns before any source read",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.Trace.Clear();a.Switch(-1);Eq(b.F.M.Trace.Count,0);Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("index24 returns before any source read",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.Trace.Clear();a.Switch(24);Eq(b.F.M.Trace.Count,0);Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("null current returns without requiring global bytes",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.U(0x1fa0,0);b.F.M.Bytes.Remove(0x1e8e4c8);a.Switch(9);Eq(b.U64(0x1fa0),0UL);Eq(a.NoOpCalls,0);});
  Case("missing registry slot does not allocate or supply strategy",()=>{var b=New();var a=Bind(b,RetentionBridge.S);Reject<KeyNotFoundException>(()=>a.Switch(9));Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("dead registered strategy cannot be revived by switch",()=>{var b=New();var a=Bind(b,RetentionBridge.S);var target=Seed9(b);b.F.M.RequireStrategy(target).Live=false;Reject<InvalidOperationException>(()=>a.Switch(9));Eq(b.U64(0x1fa0),RetentionBridge.S);});
  Case("explicit null registry entry remains null not fallback",()=>{var b=New();var a=Bind(b,RetentionBridge.S);b.F.M.U(0x3000+0x1308e8+9*8,0);a.Switch(9);Eq(b.U64(0x1fa0),0UL);Eq(b.U64(0x1fa8),RetentionBridge.S);Eq(a.NoOpCalls,1);});
  Case("new switch observes fresh global registry root",()=>{var b=New();var a=Bind(b,RetentionBridge.S);Seed9(b);a.Switch(9);b.F.M.U(0x1e8e4c8,0x300000);b.F.M.U(0x300000+0x1308e8+9*8,RetentionBridge.S);a.Switch(9);Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(b.U64(0x1fa8),RetentionBridge.S);Eq(a.NoOpCalls,2);});
  Case("lookup captures slot before callback side mutation",()=>{var b=New();var a=Bind(b,RetentionBridge.S);var target=Seed9(b);b.F.M.AfterRead=t=>{if(t.StartsWith("R8@133930="))b.F.M.U(0x133930,0);};a.Switch(9);b.F.M.AfterRead=null;Eq(b.U64(0x1fa0),target);Eq(b.U64(0x133930),0UL);});
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_SAME_BACKING_OWNERSHIP_REGISTRY_CONTROL_ONLY",scenarios=cases.Count,checks,cases}));
 }
}
