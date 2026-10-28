using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CurrentRange;
sealed class Script
{
 readonly Queue<(string Name,object? Value)> steps=new();readonly Dictionary<string,object> identities=new();
 public readonly List<string> Trace=new();public int Remaining=>steps.Count;
 public void E(string name,object? value)=>steps.Enqueue((name,value));
 public void Bind(string name,object value)=>identities.Add(name,value);
 public void Identity(string name,object value){if(!ReferenceEquals(identities[name],value))throw new Exception("Wrong identity "+name);}
 public T Call<T>(string name)
 {
  if(steps.Count==0)throw new Exception("Unexpected "+name);var e=steps.Dequeue();
  if(e.Name!=name)throw new Exception($"Expected {e.Name}; got {name}");
  Trace.Add(name+" => "+(e.Value is null?"null":e.Value is int or sbyte or short?e.Value.ToString():e.Value.GetType().Name));return (T)e.Value!;
 }
}
sealed class Actor(Script s):ICommandActorImage
{
 public int ReadI32(long o)=>s.Call<int>($"A.R32+{o:x}");
 public short ReadI16(long o)=>s.Call<short>($"A.R16+{o:x}");
 public sbyte ReadI8(long o)=>s.Call<sbyte>($"A.R8+{o:x}");
 public void WriteI32(long o,int v)=>throw new Exception("Range must not write actor");
 public ICommandQueueImage QueueAddress144C()=>throw new Exception("Range must not observe queue");
}
sealed class Roots(Script s):ICurrentRangeRoots
{public ICommandSkillManager ReadSkillManager()=>s.Call<ICommandSkillManager>("Root.Skill");}
sealed class Manager(Script s):ICommandSkillManager
{public ICommandSkillImage? Lookup6C0140(int id,int level,int mode,int last)=>s.Call<ICommandSkillImage?>($"Lookup({id},{level},{mode},{last})");}
sealed class Skill(Script s):ICommandSkillImage
{public ICommandSkillVTable ReadVTable00()=>s.Call<ICommandSkillVTable>("Skill.VTable");}
sealed class VTable:ICommandSkillVTable
{
 public ICommandVirtual10 ReadSlot10()=>throw new Exception("Range must not read slot10");
 public ICommandVirtual18 ReadSlot18()=>throw new Exception("Range must not read slot18");
}
sealed class Memory(Script s):ICurrentRangeMemory
{
 public ICurrentRangeVirtual20 ReadSlot20(ICommandSkillVTable table)
 {s.Identity("table",table);return s.Call<ICurrentRangeVirtual20>("VTable.Slot20");}
}
sealed class Virtual(Script s):ICurrentRangeVirtual20
{
 public int Invoke(ICommandSkillImage skill,int selector,int level,ICommandActorImage actor)
 {s.Identity("skill",skill);s.Identity("actor",actor);return s.Call<int>($"Virtual({selector},{level},actor)");}
}
