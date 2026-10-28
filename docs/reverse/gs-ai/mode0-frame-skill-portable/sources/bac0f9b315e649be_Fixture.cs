using GsAiStaticRecovery.KSkillFields;
using System.Text.Json;
sealed class Memory:IKSkillFieldMemory {
 public readonly Dictionary<ulong,byte> Bytes=[];public readonly List<string> Reads=[];public Action<string>? After {get;set;}
 public void Put(ulong a,ulong v,int width){for(int i=0;i<width;i++)Bytes[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 ulong Read(ulong a,int width){ulong v=0;for(int i=0;i<width;i++)v|=(ulong)Bytes[unchecked(a+(ulong)i)]<<(8*i);string trace=$"R{width}@{a:x}";Reads.Add(trace);After?.Invoke(trace);return v;}
 public int ReadI32(ulong a)=>unchecked((int)Read(a,4));public ulong ReadU64(ulong a)=>Read(a,8);
}
sealed class Skill(Memory memory,ulong address){public Memory Memory=>memory;public ulong Address=>address;public bool Live=true;}
sealed class Fixture {
 public readonly Memory M=new();public readonly KSkillLeaves Leaves;public readonly Skill S;public readonly Dictionary<ulong,Skill> Registered=[];
 public Fixture(){Leaves=new(M);S=new(M,0x40000);Registered.Add(S.Address,S);M.U(S.Address,0x1c228b0);
  var table=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"source-scope.json"))).RootElement.GetProperty("table").GetProperty("words");int i=0;
  foreach(var word in table.EnumerateArray())M.U(0x1c228a0+(ulong)(i++*8),Convert.ToUInt64(word.GetString()![2..],16));
 }
 ulong Capture(Skill s,int slot){
  if(!s.Live||!ReferenceEquals(s.Memory,M)||!Registered.TryGetValue(s.Address,out var live)||!ReferenceEquals(live,s))throw new InvalidOperationException("required live canonical KSkill");
  ulong table=M.ReadU64(s.Address);if(table!=0x1c228b0)throw new InvalidOperationException("required proven KSkill vptr");
  return M.ReadU64(unchecked(table+(ulong)slot));
 }
 public int Call10(Skill s,int selector){ulong f=Capture(s,0x10);if(f!=0x6b13e4)throw new InvalidOperationException("required original slot10");return Leaves.Field6B13E4(s.Address,selector);}
 public int Call18(Skill s,int selector,int level){ulong f=Capture(s,0x18);if(f!=0x6b1400)throw new InvalidOperationException("required original slot18");return Leaves.Field6B1400(s.Address,selector,level);}
 public int Call28(Skill s,int level,int existing){ulong f=Capture(s,0x28);if(f!=0x6aa77e)throw new InvalidOperationException("required original slot28");return Leaves.InitializedOnly6AA77E(s.Address,0,0,level,existing);}
}
