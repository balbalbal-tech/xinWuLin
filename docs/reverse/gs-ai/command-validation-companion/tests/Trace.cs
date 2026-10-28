using GsAiStaticRecovery.CommandValidation;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CandidateGate;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Position;
sealed class Script
{
    readonly Queue<(string Name,object? Value)> steps=new();public readonly List<string> Trace=new();
    public int Remaining=>steps.Count;
    readonly Dictionary<string,object> tokens=new();
    public object Token(string name){var t=new object();tokens.Add(name,t);return t;}
    public void Identity(string name,object actual){if(!ReferenceEquals(tokens[name],actual))throw new Exception("Required identity mismatch "+name);}
    public void E(string name,object? value=null)=>steps.Enqueue((name,value));
    public T Call<T>(string name)
    {
        if(steps.Count==0)throw new Exception("Unexpected "+name);
        var e=steps.Dequeue();if(e.Name!=name)throw new Exception("Expected "+e.Name+" got "+name);
        Trace.Add(name+" => "+(e.Value is null?"null":e.Value is int or sbyte or short or byte or uint or long?e.Value.ToString():e.Value.GetType().Name));
        return (T)e.Value!;
    }
    public void Call(string name)=>Call<object?>(name);
}
sealed class Actor(Script s,string name):IValidationActorImage
{
    public string Name=>name;
    public int ReadI32(long o)=>s.Call<int>($"{name}.R32+{o:x}");
    public int ReadI32(int o)=>ReadI32((long)o);
    public short ReadI16(long o)=>s.Call<short>($"{name}.R16+{o:x}");
    public sbyte ReadI8(long o)=>s.Call<sbyte>($"{name}.R8+{o:x}");
    public ICommandQueueImage QueueAddress144C()=>s.Call<ICommandQueueImage>($"{name}.Q@144c");
    public void WriteI32(long o,int v)=>throw new Exception("Validation must not write actor through supplied storage");
    public IGateStrategyImage? ReadCurrentStrategyFA0()=>throw new Exception("Unused inherited gate member must not be invoked");
}
sealed class QueueImage(Script s):ICommandQueueImage
{
    public sbyte ReadI8(int o)=>s.Call<sbyte>($"Q.R8+{o:x}");
    public void WriteI8(int o,sbyte v)=>throw new Exception("No queue mutation in validation");
    public ICommandSlotImage? SlotAddressAtByteOffset(long o)=>throw new Exception("No slot address in validation");
}
sealed class Roots(Script s):IValidationRoots,IPositionRoots
{
    public object ReadMessageAddressAE100()=>s.Call<object>("Root.Message@ae100");
    public IValidationSkillManager ReadSkillManager()=>s.Call<IValidationSkillManager>("Root.Skill");
    public IValidationRegionManager ReadRegionManager3420()=>s.Call<IValidationRegionManager>("Root.Region@3420");
    public IPredicatePoolImage? ReadActorPool12A9E8()=>s.Call<IPredicatePoolImage?>("Root.ActorPool");
    public IValidationTemplateManager ReadTemplateManager()=>s.Call<IValidationTemplateManager>("Root.Template");
    public IPositionWorldTable ReadWorldTable5AD3B7()=>s.Call<IPositionWorldTable>("Root.GateWorld");
    public IValidationSender ReadSender2950()=>s.Call<IValidationSender>("Root.Sender@2950");
    public IPositionWorldTable ReadWorldTable5FFCCF()=>s.Call<IPositionWorldTable>("Root.PositionWorld");
}
sealed class SkillManager(Script s):IValidationSkillManager
{public int Query5D7250(int id)=>s.Call<int>($"Skill.Query({id})");}
sealed class RegionManager(Script s):IValidationRegionManager
{public int RegionUid64140A(int w,int r,uint uid)=>s.Call<int>($"Region.Find({w},{r},{uid})");}
sealed class Pool(Script s):IPredicatePoolImage
{
    public int ReadCapacity08()=>s.Call<int>("Pool.Capacity");
    public IPredicatePointerArrayImage? ReadArray00()=>s.Call<IPredicatePointerArrayImage?>("Pool.Array");
}
sealed class ArrayImage(Script s):IPredicatePointerArrayImage
{public IPredicateActorImage? ReadActorAtByteOffset(long o)=>s.Call<IPredicateActorImage?>($"Array.Actor@{o}");}
sealed class TemplateManager(Script s):IValidationTemplateManager
{public IValidationTemplateImage Lookup5F816A(int id)=>s.Call<IValidationTemplateImage>($"Template.Lookup({id})");}
sealed class TemplateImage(Script s):IValidationTemplateImage
{public byte ReadU8(int o)=>s.Call<byte>($"Template.R8+{o:x}");}
sealed class Worlds(Script s):IPositionWorldTable
{public IPositionWorldImage? AtByteOffset(long o)=>s.Call<IPositionWorldImage?>($"Worlds@{o}");}
sealed class World(Script s):IPositionWorldImage
{
    public int ReadI32(int o)=>s.Call<int>($"World.R32+{o:x}");
    public IPositionRegionTable ReadRegions18()=>s.Call<IPositionRegionTable>("World.Regions");
}
sealed class Regions(Script s,string name):IPositionRegionTable
{public IPositionRegionImage AtByteOffset(long o)=>s.Call<IPositionRegionImage>($"{name}@{o}");}
sealed class Region(Script s,string name):IPositionRegionImage
{public int ReadI32(int o)=>s.Call<int>($"{name}.R32+{o:x}");}
sealed class Native(Script s):IValidationNative,IValidationMemory,IValidationSender
{
    static string N(IPredicateActorImage a)=>((Actor)a).Name;
    public IPredicateActorImage? Resolve5FFB94(IPredicateActorImage a)=>s.Call<IPredicateActorImage?>($"Resolve({N(a)})");
    public void Notify4E7A20(IPredicateActorImage a,object msg,int n){s.Identity("Message",msg);s.Call($"Notify({N(a)},{n})");}
    public sbyte ReadI8(IPredicateActorImage a,long o)=>s.Call<sbyte>($"Memory.R8({N(a)},+{o:x})");
    public int Direction5D787E(int d,int n)=>s.Call<int>($"DirX({d},{n})");
    public int Direction5D7854(int d,int n)=>s.Call<int>($"DirY({d},{n})");
    public int Navigate5EA968(IValidationActorImage a,int off,int x,int y,int one)=>s.Call<int>($"Navigate({N(a)},+{off:x},{x},{y},{one})");
    public object DispatcherC8D948()=>s.Call<object>("Dispatcher");
    public void InvokeC8DA2A(object d,int fourteen,ulong address,IPredicateActorImage a,int id,int z,object? nul,int z7)
    {
        s.Identity("Dispatcher",d);
        if(nul!=null)throw new Exception("Original null argument changed");
        s.Call($"Invoke({fourteen},@{address:x},{N(a)},{id},{z},null,{z7})");
    }
    public void Send64F77A(int i,int v,int z)=>s.Call($"Send({i},{v},{z})");
}
