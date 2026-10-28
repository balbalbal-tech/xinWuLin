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
 foreach(var (a,v) in new[]{(0x40000UL,0x50000UL),(0x41000UL,0x51000UL)}){b.AddSkill(a);U(f.M,(long)a,v);U(f.M,(long)v+0x28,0x90028);U(f.M,(long)v+0x10,0x90010);}
 b.Virtual28=(s,data,id,level,existing)=>1;b.Virtual10=(s,selector)=>0;
 var c=new ConsumerCore(b,f,f,f,f);run(f,b,c);rows.Add(new{name,b.Lookups,b.Calls28,b.Calls10});
}
void Run(ConsumerCore c,Fixture f)=>c.ConsumeOne5AF3CC(f.A);
void Required(Action action,string text){bool stopped=false;try{action();}catch(InvalidOperationException e)when(e.Message==text){stopped=true;}Eq(stopped,true);}
void StoppedAfterPop(Fixture f){Eq(f.A.ReadU8(0x14c4),(byte)0);Eq(f.Afters,0);Eq(f.Sends,0);}
Test("same-store-canonical-cache-hit-to-consumer-normalization",(f,b,c)=>{b.Virtual28=(s,data,id,level,existing)=>{Eq(ReferenceEquals(s,b.Skills[0x40000]),true);Eq(ReferenceEquals(s.Memory,f.M),true);Eq((data,id,level,existing),(0x60000UL,707,3,1));return 1;};b.Virtual10=(s,selector)=>{Eq(ReferenceEquals(s,b.Skills[0x40000]),true);Eq(selector,4);return 0;};Run(c,f);Eq(b.Lookups,1);Eq(f.Afters,1);Eq(f.Sends,1);Eq(f.A.ReadU8(0x1441),(byte)9);});
Test("cache-virtual-zero-is-original-null-not-error",(f,b,c)=>{b.Virtual28=(s,d,id,l,e)=>0;Run(c,f);Eq(b.Calls10,0);Eq(f.Afters,1);Eq(f.Sends,1);});
Test("slot-map-miss-original-null",(f,b,c)=>{f.M.Put(0x1388,9,2);Run(c,f);Eq(b.Calls28,0);Eq(f.Afters,1);});
Test("signed-level-negative-reject-original-null",(f,b,c)=>{f.M.Put(0x138a,255,1);Run(c,f);Eq(b.Calls28,0);Eq(f.Afters,1);});
Test("cache-miss-remains-required-after-pop",(f,b,c)=>{U(f.M,0x35008,0);Required(()=>Run(c,f),"required allocation/constructor/lifetime 6C0594..6C0677");StoppedAfterPop(f);});
Test("unknown-manager-root-not-default-null",(f,b,c)=>{U(f.M,0x1e8d920,0xdead);Required(()=>Run(c,f),"required live canonical manager");StoppedAfterPop(f);});
Test("dead-skill-not-copy-or-null",(f,b,c)=>{b.Skills[0x40000].Live=false;Required(()=>Run(c,f),"required live canonical skill");StoppedAfterPop(f);});
Test("missing-slot28-semantics-required",(f,b,c)=>{b.Virtual28=null;Required(()=>Run(c,f),"required slot28 semantics");StoppedAfterPop(f);});
Test("unknown-slot28-address-required",(f,b,c)=>{U(f.M,0x50028,0x9999);Required(()=>Run(c,f),"required original slot28 function");StoppedAfterPop(f);});
Test("missing-consumer-virtual10-semantics-required",(f,b,c)=>{b.Virtual10=null;Required(()=>Run(c,f),"required original virtual10 semantics");StoppedAfterPop(f);});
Test("captured-cache-skill-not-replaced-by-callback-slot-change",(f,b,c)=>{b.Virtual28=(s,d,id,l,e)=>{U(f.M,0x35008,0x41000);return 1;};b.Virtual10=(s,k)=>{Eq(s.Address,0x40000UL);return 0;};Run(c,f);Eq(f.Sends,1);});
Test("lifetime-loss-during-slot28-requires-live-return-object",(f,b,c)=>{b.Virtual28=(s,d,id,l,e)=>{s.Live=false;return 1;};Required(()=>Run(c,f),"required live canonical skill");StoppedAfterPop(f);});
Test("fresh-consumer-vtable-after-slot28-mutation",(f,b,c)=>{b.Virtual28=(s,d,id,l,e)=>{U(f.M,0x40000,0x51000);U(f.M,0x51010,0x9999);return 1;};Required(()=>Run(c,f),"required original virtual10 semantics");StoppedAfterPop(f);});
Test("special-replacement-fresh-manager-root-stops-required-virtual20",(f,b,c)=>{ManagerData(b,0x100000,0x200000,0x300000,0x350000,8,0x41000);int idReads=0;b.Virtual10=(s,k)=>{if(k==4)return 20;if(k==0x12){idReads++;if(idReads==2)U(f.M,0x1e8d920,0x100000);return 8;}throw new Exception("unexpected selector");};Required(()=>Run(c,f),"required virtual20");Eq(b.Lookups,2);Eq(b.Calls28,2);Eq(string.Join(",",b.ManagerReads),"65536,1048576");StoppedAfterPop(f);});
Test("special-replacement-unknown-new-manager-not-old-manager-reuse",(f,b,c)=>{int ids=0;b.Virtual10=(s,k)=>{if(k==4)return 20;ids++;if(ids==2)U(f.M,0x1e8d920,0xdead);return 8;};Required(()=>Run(c,f),"required live canonical manager");Eq(b.Lookups,1);StoppedAfterPop(f);});
Test("missing-raw-cache-storage-is-not-cache-miss-null",(f,b,c)=>{f.M.Bytes.Remove(0x35008);bool fail=false;try{Run(c,f);}catch(KeyNotFoundException){fail=true;}Eq(fail,true);StoppedAfterPop(f);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PARTIAL_MODE0_CONSUMER_COMPOSITION",scenarios=rows.Count,checks,sameBacking=true,virtualSemanticsExplicitFixtures=true,gateDispatchExplicitFixtures=true,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
