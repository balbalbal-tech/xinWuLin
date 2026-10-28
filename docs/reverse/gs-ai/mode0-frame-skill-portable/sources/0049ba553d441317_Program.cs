using System.Numerics;
using System.Text.Json;
using GsAiStaticRecovery.KSkillFields;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Test(string name,Action<Fixture> run){var f=new Fixture();run(f);rows.Add(new{name});}
ulong Address(ulong receiver,int selector,int level,bool perLevel){BigInteger address=new BigInteger(receiver)+new BigInteger(selector)*4+(perLevel?new BigInteger(level)*352+152:8);BigInteger mod=BigInteger.One<<64;return (ulong)((address%mod+mod)%mod);}
void Required(Action run,string message){bool caught=false;try{run();}catch(InvalidOperationException e)when(e.Message==message){caught=true;}Eq(caught,true);}
Test("original-table-slot10-and-signed-return",f=>{f.M.I(0x40018,-123);Eq(f.Call10(f.S,4),-123);});
Test("original-table-slot18-and-signed-return",f=>{f.M.I(Address(0x40000,17,3,true),int.MinValue);Eq(f.Call18(f.S,17,3),int.MinValue);});
Test("selector-sign-extension-edge-matrix",f=>{foreach(int selector in new[]{int.MinValue,-2,-1,0,4,18,int.MaxValue}){ulong a=Address(0x40000,selector,0,false);int value=unchecked(selector^0x12345678);f.M.I(a,value);Eq(f.Leaves.Field6B13E4(0x40000,selector),value);}});
Test("level-selector-sign-extension-edge-matrix",f=>{foreach(int level in new[]{int.MinValue,-1,0,1,99,int.MaxValue})foreach(int selector in new[]{int.MinValue,-2,-1,0,4,18,int.MaxValue}){ulong a=Address(0x40000,selector,level,true);int value=unchecked(level^selector^0x76543210);f.M.I(a,value);Eq(f.Leaves.Field6B1400(0x40000,selector,level),value);}});
Test("receiver-address-wrap64",f=>{ulong receiver=ulong.MaxValue-5;f.M.I(Address(receiver,4,0,false),99);Eq(f.Leaves.Field6B13E4(receiver,4),99);f.M.I(Address(receiver,-1,-1,true),-77);Eq(f.Leaves.Field6B1400(receiver,-1,-1),-77);});
Test("no-selector-bounds-added-negative-address-domain",f=>{f.M.I(0x3fffc,31);Eq(f.Call10(f.S,-3),31);});
Test("marker-nonzero-existing-nonzero-no-write",f=>{ulong marker=Address(0x40000,0,3,true);f.M.I(marker,-1);var before=f.M.Bytes.OrderBy(x=>x.Key).ToArray();Eq(f.Call28(f.S,3,1),1);Eq(before.SequenceEqual(f.M.Bytes.OrderBy(x=>x.Key)),true);});
Test("negative-existing-is-nonzero",f=>{f.M.I(Address(0x40000,0,-1,true),1);Eq(f.Call28(f.S,-1,-1),1);});
Test("new-object-path-required-before-marker-even-if-set",f=>{f.M.I(Address(0x40000,0,3,true),1);int count=f.M.Reads.Count;Required(()=>f.Leaves.InitializedOnly6AA77E(0x40000,0,0,3,0),"required Init6A59B6 before marker read");Eq(f.M.Reads.Count,count);});
Test("marker-zero-required-and-not-set-to-one",f=>{ulong marker=Address(0x40000,0,3,true);f.M.I(marker,0);Required(()=>f.Call28(f.S,3,1),"required Init6A6200 before marker write");Eq(f.M.ReadI32(marker),0);});
Test("missing-marker-not-default-zero-or-success",f=>{bool fault=false;try{f.Call28(f.S,3,1);}catch(KeyNotFoundException){fault=true;}Eq(fault,true);});
Test("missing-leaf-field-not-default-zero",f=>{bool fault=false;try{f.Call10(f.S,4);}catch(KeyNotFoundException){fault=true;}Eq(fault,true);});
Test("dead-canonical-skill-required",f=>{f.S.Live=false;Required(()=>f.Call10(f.S,4),"required live canonical KSkill");});
Test("copy-same-address-not-canonical-object",f=>{var copy=new Skill(f.M,f.S.Address);Required(()=>f.Call10(copy,4),"required live canonical KSkill");});
Test("foreign-backing-rejected",f=>{var copy=new Skill(new Memory(),f.S.Address);Required(()=>f.Call18(copy,0,0),"required live canonical KSkill");});
Test("unknown-vptr-required-not-name-binding",f=>{f.M.U(f.S.Address,0xdead);Required(()=>f.Call10(f.S,4),"required proven KSkill vptr");});
Test("unknown-slot10-address-required",f=>{f.M.U(0x1c228c0,0xdead);Required(()=>f.Call10(f.S,4),"required original slot10");});
Test("unknown-slot18-address-required",f=>{f.M.U(0x1c228c8,0xdead);Required(()=>f.Call18(f.S,0,0),"required original slot18");});
Test("unknown-slot28-address-required",f=>{f.M.U(0x1c228d8,0xdead);Required(()=>f.Call28(f.S,0,1),"required original slot28");});
Test("captured-function-and-fresh-leaf-field",f=>{f.M.I(0x40018,1);f.M.After=t=>{if(t=="R8@1c228c0"){f.M.U(0x1c228c0,0xdead);f.M.I(0x40018,88);}};Eq(f.Call10(f.S,4),88);});
Test("leaf-reads-current-value-every-invocation",f=>{f.M.I(0x40018,5);f.M.After=t=>{if(t=="R4@40018")f.M.I(0x40018,6);};Eq(f.Call10(f.S,4),5);Eq(f.Call10(f.S,4),6);});
Test("marker-read-capture-does-not-reread",f=>{ulong marker=Address(0x40000,0,3,true);f.M.I(marker,1);f.M.After=t=>{if(t==$"R4@{marker:x}")f.M.I(marker,0);};Eq(f.Call28(f.S,3,1),1);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_KSKILL_TWO_FULL_LEAVES_ONE_PARTIAL_BRANCH",scenarios=rows.Count,checks,fullNativeLeafBytes=92,partialSourceFunctionBytes=189,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
