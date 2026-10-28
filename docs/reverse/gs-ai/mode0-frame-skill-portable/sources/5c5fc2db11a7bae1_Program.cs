using System.Text.Json;
using GsAiStaticRecovery.CommandConsumer;
using GsAiStaticRecovery.SkillLookupPartial;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void U(Store m,long a,ulong v)=>m.Put(a,v,8);
void ManagerData(LookupBridge b,ulong manager,long node,long row,long cache,int id,ulong skill){
 var m=b.F.M;b.AddManager(manager);U(m,(long)manager+0x118,(ulong)node);U(m,node+0x10,0);U(m,node+0x18,0);m.I(node+0x20,id);m.I(node+0x24,1);
 U(m,(long)manager+0xc8,(ulong)row);m.I(row+76,id+700);m.I(row+76+0x30,10);U(m,(long)manager+0xd0,(ulong)cache);U(m,cache+8,skill);U(m,(long)manager+0xf0,0x60000);
}
void Test(string name,Action<Fixture,LookupBridge,ConsumerCore> run){
 var f=new Fixture();f.Lookup=null;f.M.After=null;var b=new LookupBridge(f);f.Gate=()=>1;f.Dispatch=()=>1;
 U(f.M,0x1e8d920,0x10000);ManagerData(b,0x10000,0x20000,0x30000,0x35000,7,0x40000);
 var words=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"source-scope.json"))).RootElement.GetProperty("table").GetProperty("words");int wi=0;
 foreach(var w in words.EnumerateArray())U(f.M,0x1c228a0+wi++*8,Convert.ToUInt64(w.GetString()![2..],16));
 foreach(ulong a in new[]{0x40000UL,0x41000UL}){b.AddSkill(a);U(f.M,(long)a,0x1c228b0);f.M.I((long)a+0x18,0);f.M.I((long)a+0x4b8,1);}
 var c=new ConsumerCore(b,f,f,f,f);run(f,b,c);rows.Add(new{name,b.Lookups,b.Calls28,b.Calls10});
}
void Run(ConsumerCore c,Fixture f)=>c.ConsumeOne5AF3CC(f.A);
void Required(Action action,string text){bool stopped=false;try{action();}catch(InvalidOperationException e)when(e.Message==text){stopped=true;}Eq(stopped,true);}
void StoppedAfterPop(Fixture f){Eq(f.A.ReadU8(0x14c4),(byte)0);Eq(f.Afters,0);Eq(f.Sends,0);}
Test("actual-initialized28-and-field10-consumer-normalizes",(f,b,c)=>{Run(c,f);Eq(b.Lookups,1);Eq(b.Calls28,1);Eq(b.Calls10,1);Eq(f.Afters,1);Eq(f.Sends,1);Eq(f.A.ReadU8(0x1441),(byte)9);Eq(ReferenceEquals(b.Skills[0x40000].Memory,f.M),true);});
Test("negative-marker-is-source-nonzero",(f,b,c)=>{f.M.I(0x404b8,-9);Run(c,f);Eq(f.Sends,1);});
Test("uninitialized28-remains-required-not-marker-success",(f,b,c)=>{f.M.I(0x404b8,0);Required(()=>Run(c,f),"required Init6A6200 before marker write");Eq(f.M.Get(0x404b8,4),0UL);StoppedAfterPop(f);});
Test("cache-miss-remains-required",(f,b,c)=>{U(f.M,0x35008,0);Required(()=>Run(c,f),"required allocation/constructor/lifetime 6C0594..6C0677");StoppedAfterPop(f);});
Test("unknown-real-table-pointer-rejected",(f,b,c)=>{U(f.M,0x40000,0xdead);Required(()=>Run(c,f),"required proven KSkill vptr");StoppedAfterPop(f);});
Test("unknown-slot28-not-default-success",(f,b,c)=>{U(f.M,0x1c228d8,0xdead);Required(()=>Run(c,f),"required original slot28 function");StoppedAfterPop(f);});
Test("unknown-slot10-not-default-type",(f,b,c)=>{U(f.M,0x1c228c0,0xdead);Required(()=>Run(c,f),"required original virtual10 semantics");StoppedAfterPop(f);});
Test("dead-skill-is-not-recreated",(f,b,c)=>{b.Skills[0x40000].Live=false;Required(()=>Run(c,f),"required live canonical skill");StoppedAfterPop(f);});
Test("signed-level-original-guard-null-no-leaf-called",(f,b,c)=>{f.M.Put(0x138a,255,1);Run(c,f);Eq(b.Calls28,0);Eq(b.Calls10,0);Eq(f.Afters,1);});
Test("missing-marker-fails-not-zero-default",(f,b,c)=>{f.M.Bytes.Remove(0x404b8);bool failed=false;try{Run(c,f);}catch(KeyNotFoundException){failed=true;}Eq(failed,true);StoppedAfterPop(f);});
Test("captured-slot28-survives-pointer-mutation",(f,b,c)=>{f.M.After=t=>{if(t.StartsWith("R8@1c228d8="))U(f.M,0x1c228d8,0xdead);};Run(c,f);Eq(f.Sends,1);});
Test("captured-slot10-and-fresh-type-field",(f,b,c)=>{f.M.I(0x40018,20);f.M.After=t=>{if(t.StartsWith("R8@1c228c0=")){U(f.M,0x1c228c0,0xdead);f.M.I(0x40018,0);}};Run(c,f);Eq(b.Calls10,1);Eq(f.Sends,1);});
Test("cache-change-after-marker-keeps-original-skill",(f,b,c)=>{f.M.I(0x41018,20);f.M.After=t=>{if(t.StartsWith("R4@404b8="))U(f.M,0x35008,0x41000);};Run(c,f);Eq(b.Calls10,1);Eq(f.Sends,1);});
Test("lifetime-loss-after-marker-required",(f,b,c)=>{f.M.After=t=>{if(t.StartsWith("R4@404b8="))b.Skills[0x40000].Live=false;};Required(()=>Run(c,f),"required live canonical skill");StoppedAfterPop(f);});
Test("special-field18-id-reloads-manager-and-stops-slot20",(f,b,c)=>{ManagerData(b,0x100000,0x200000,0x300000,0x350000,8,0x41000);f.M.I(0x40018,20);f.M.I(0x40050,8);int ids=0;f.M.After=t=>{if(t.StartsWith("R4@40050=")&&++ids==2)U(f.M,0x1e8d920,0x100000);};Required(()=>Run(c,f),"required virtual20");Eq(b.Lookups,2);Eq(b.Calls28,2);Eq(b.Calls10,3);Eq(string.Join(",",b.ManagerReads),"65536,1048576");StoppedAfterPop(f);});
Test("replacement-uninitialized-does-not-fake-special-timing",(f,b,c)=>{ManagerData(b,0x100000,0x200000,0x300000,0x350000,8,0x41000);f.M.I(0x40018,20);f.M.I(0x40050,8);f.M.I(0x414b8,0);int ids=0;f.M.After=t=>{if(t.StartsWith("R4@40050=")&&++ids==2)U(f.M,0x1e8d920,0x100000);};Required(()=>Run(c,f),"required Init6A6200 before marker write");Eq(b.Lookups,2);StoppedAfterPop(f);});
Test("actual-slot18-field-read-on-same-cached-skill",(f,b,c)=>{var selected=b.ReadSkillManager().Lookup6C0140(7,3,0,-1)!;Eq(ReferenceEquals(selected,b.Skills[0x40000]),true);f.M.I(0x404fc,-17);Eq(selected.ReadVTable00().ReadSlot18().Invoke(selected,17,3),-17);Eq(f.Sends,0);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_KSKILL_LEAVES_MODE0_CONSUMER_PARTIAL",scenarios=rows.Count,checks,actualKSkillField10AndInitialized28=true,actualKSkillField18=true,sameBacking=true,gateDispatchExplicitFixtures=true,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
