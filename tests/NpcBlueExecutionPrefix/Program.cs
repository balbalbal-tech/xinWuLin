using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
foreach(int initial in new[]{0,1,int.MaxValue})
{
 var calls=new Calls{Count=initial};var stop=NpcBlueExecutionPrefix.Run9061b6(7,calls);
 C(stop==BlueExecutionStop.BeforeRemainingAttributes90632a);C(calls.Count==unchecked(initial+1));C(calls.Npc.D5==4&&calls.Npc.Fields[0x99]==4&&calls.Npc.Fields[0x9a]==4);
 C(calls.Log.SequenceEqual(new[]{"lookup7","level","select20","flag200000:1","key","world","count","setcount","bind3","attributes","d5","word","setd5","d5","w99","d5","w9a"}));
}
var none=new Calls{Selected=-1};C(NpcBlueExecutionPrefix.Run9061b6(7,none)==BlueExecutionStop.NoSelectedRecord&&none.Log.SequenceEqual(new[]{"lookup7","level","select20"}));
var missing=new Calls{Missing=true};bool rejected=false;try{NpcBlueExecutionPrefix.Run9061b6(7,missing);}catch(NotSupportedException){rejected=true;}C(rejected&&missing.Log.Count==1);
var failure=new Calls{FailWord=true};bool failed=false;try{NpcBlueExecutionPrefix.Run9061b6(7,failure);}catch(ApplicationException){failed=true;}C(failed&&failure.Count==1&&failure.Npc.Flag==0x200000&&failure.Npc.D5==250);
// No idempotence added: every reached invocation increments again.
var repeat=new Calls();NpcBlueExecutionPrefix.Run9061b6(7,repeat);NpcBlueExecutionPrefix.Run9061b6(7,repeat);C(repeat.Count==2&&repeat.Npc.D5==14);
// Selected record is freshly obtained, never imported from the earlier admission.
var changed=new Calls{Selected=9};NpcBlueExecutionPrefix.Run9061b6(7,changed);C(changed.Log.Contains("bind9"));
var raw=new NpcTemplateRawTable(File.ReadAllBytes("docs/npc-blue-movement-execution-20261108/blue_boss_settings.original.txt"),false);
var source=new Calls{Word=NpcBlueMovement.ReadReachedMoveSpeed(raw,1)};NpcBlueExecutionPrefix.Run9061b6(7,source);C(source.Word==0&&source.Npc.D5==250&&source.Npc.Fields[0x99]==-6);
Console.WriteLine($"PASS {n}; fresh NPC/level -> actual flag dependency -> count setter -> selected record -> D5 writes; stops90632a, no Host");
sealed class Calls:IBlueExecutionCalls
{
 public readonly List<string>Log=new();public Npc Npc;public int Count,Selected=3;public ushort Word=10;public bool Missing,FailWord;
 public Calls(){Npc=new Npc(Log);}
 public IBlueExecutionNpc?Lookup4bb42e(int i){Log.Add($"lookup{i}");return Missing?null:Npc;}
 public int Select9060e8(int l){Log.Add($"select{l}");return Selected;}
 public int Count5d78e4(int w,int k){Log.Add("count");return Count;}
 public void Count5d79d0(int w,int k,int value){Log.Add("setcount");Count=value;}
 public Func<ushort>BindSelectedMoveWord(int s){Log.Add($"bind{s}");return ()=>{Log.Add("word");if(FailWord)throw new ApplicationException();return Word;};}
}
sealed class Npc(List<string>log):IBlueExecutionNpc
{
 public byte D5=250;public int Flag;public Dictionary<int,int>Fields=new();
 public int ReadField(int o){log.Add(o==0xd6?"level":"world");return o==0xd6?20:2;}
 public void Flag5a9398(int mask,int mode){log.Add($"flag{mask:x}:{mode}");Flag|=mask;}
 public int Template4d48ce(){log.Add("key");return 42;}
 public byte ReadD5(){log.Add("d5");return D5;}public void WriteD5(byte b){log.Add("setd5");D5=b;}
 public IDamageRawSource Attributes{get{log.Add("attributes");return new DamageModifierMaps(_=>0,(id,v,m)=>{log.Add($"w{id:x}");Fields[id]=v;});}}
}
