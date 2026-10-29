using System.Text.Json;
static class Program {
 static int checks;static readonly List<string> cases=new();static int[] initial=null!;static JsonDocument tables=null!;
 static (RetentionBridge,OwnershipBackingAdapter) New(bool bound=true){var b=new RetentionBridge(initial,tables.RootElement.GetProperty("tables"),true);var m=b.F.M;m.U(0x1fa8,RetentionBridge.S);m.AddStrategy(0xd0000);m.U(0xd0000,0x1c217b0);m.U(0x1c217e0,0x55adb6);m.U(0x1c217c0,0xe09052);m.U(0x133930,0xd0000);m.I(0x129f90,1);m.I(0x129f98,2);m.I(0x1f60,0);m.I(0x1f68,2);var a=new OwnershipBackingAdapter(m,b.F.A);b.Native.Restore=a.Restore;if(bound)b.Native.Switch=a.Switch;return (b,a);}
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string name,Action a){a();cases.Add(name);}
 static void Reject<T>(Action a,string? message=null)where T:Exception{try{a();}catch(T e)when(message is null||e.Message==message){checks++;return;}throw new Exception("required failure");}
 static void Main(){
 initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(x=>x.GetInt32()).ToArray();tables=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"native-tables.json")));
 Case("actual scheduler positions gate switch9 then stamp without FP",()=>{var(b,a)=New();Reject<ConsumerRequired>(b.Run);Eq(b.U64(0x1fa0),0xd0000UL);Eq(b.U64(0x1fa8),RetentionBridge.S);Eq(a.NoOpCalls,1);Eq(b.F.A.ReadI32(0xf68),0);Eq(b.F.A.ReadI32(0xf60),0);Eq(b.F.A.ReadI32(0xf20),0);Eq(b.F.A.ReadI32(0xf64),100);Eq(b.U32(0x1ef8),100u);Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.Native.Distances,0);Eq(b.Native.Rands,0);Eq(b.Dispatches,1);});
 Case("elapsed equality does not escape and range stays required",()=>{var(b,a)=New();b.F.M.I(0x1f60,82);Reject<InvalidOperationException>(b.Run,"required original CurrentSkillRange56D66A");Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(b.F.A.ReadI32(0xf68),2);Eq(a.NoOpCalls,0);});
 Case("below count threshold does not escape",()=>{var(b,a)=New();b.F.M.I(0x1f68,1);Reject<InvalidOperationException>(b.Run,"required original CurrentSkillRange56D66A");Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(b.F.A.ReadI32(0xf20),100);});
 Case("boss4000 short circuits escape condition",()=>{var(b,a)=New();b.F.M.I(0x2448,0x4000);b.F.M.Bytes.Remove(0x129f90);Reject<InvalidOperationException>(b.Run,"required original CurrentSkillRange56D66A");Eq(b.F.A.ReadI32(0xf68),2);Eq(a.NoOpCalls,0);});
 Case("missing actual position bytes fails before clear or switch",()=>{var(b,a)=New();b.F.M.Bytes.Remove(0x9016c);Reject<KeyNotFoundException>(b.Run);Eq(b.F.A.ReadI32(0xf20),100);Eq(b.U64(0x1fa0),RetentionBridge.S);});
 Case("missing registry slot preserves earlier original writes",()=>{var(b,a)=New();b.F.M.Bytes.Remove(0x133930);Reject<KeyNotFoundException>(b.Run);Eq(b.U64(0x1fa0),RetentionBridge.S);Eq(b.F.A.ReadI32(0xf68),0);Eq(b.F.A.ReadI32(0xf60),0);Eq(b.F.A.ReadI32(0xf20),0);Eq(b.F.A.ReadI32(0xf64),0);Eq(b.U32(0x1ef8),0u);});
 Case("fresh frame after successful switch is used by both stamps",()=>{var(b,a)=New();b.F.M.AfterWrite=t=>{if(t=="W8@1fa0=d0000")b.F.M.I(0x301c,105);};Reject<ConsumerRequired>(b.Run);b.F.M.AfterWrite=null;Eq(b.F.A.ReadI32(0xf64),105);Eq(b.U32(0x1ef8),105u);Eq(a.NoOpCalls,1);});
 Case("default native switch remains required after earlier clears",()=>{var(b,a)=New(false);Reject<InvalidOperationException>(b.Run,"required original SwitchCurrent58B248");Eq(b.F.A.ReadI32(0xf20),0);Eq(b.F.A.ReadI32(0xf64),0);Eq(b.U64(0x1fa0),RetentionBridge.S);});
 Case("native switch rejects foreign actor even with same address",()=>{var(b,a)=New();Reject<InvalidOperationException>(()=>b.Native.SwitchCurrent58B248(new Actor(b.F.M,b.F.A.Address),9),"required canonical actor");Eq(a.NoOpCalls,0);});
 Case("next Escape strategy tick stays outside fixed constructor domain",()=>{var(b,a)=New();Reject<ConsumerRequired>(b.Run);b.F.M.I(0x301c,120);Reject<InvalidOperationException>(b.Run,"required admitted scheduler binding");Eq(b.Dispatches,1);Eq(b.U64(0x1fa0),0xd0000UL);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_SAME_BACKING_POSITION_ESCAPE_SWITCH_CONTROL_ONLY",scenarios=cases.Count,checks,cases}));
 }
}
