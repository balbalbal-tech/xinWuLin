using System.Buffers.Binary;
using GsAiStaticRecovery.Compiled;

// TEST ONLY. No default success/fallbacks: every native call must consume one exact
// declared expectation. Hypothetical return values are NOT observations of GS.
sealed class ScriptedNative:IActiveAttack2Native
{
    public readonly List<string> Trace=new();
    readonly Queue<(string Key,object? Result,Action? Effect)> steps=new();
    public int Consumed {get;private set;}
    public void E(string key,object? result=null,Action? effect=null)=>steps.Enqueue((key,result,effect));
    object? Take(string key)
    {
        Trace.Add("N:"+key);
        if(steps.Count==0)throw new InvalidOperationException("UNSCRIPTED native call: "+key);
        var next=steps.Dequeue();if(next.Key!=key)throw new InvalidOperationException($"ORDER: expected {next.Key}, got {key}");
        Consumed++;next.Effect?.Invoke();return next.Result;
    }
    T T<T>(string key)=>(T)(Take(key)??throw new InvalidOperationException("Missing nonnull fixture result: "+key));
    public void Done(){if(steps.Count!=0)throw new InvalidOperationException("Unconsumed: "+steps.Peek().Key);}
    public int ReadGlobalI32(int o)=>T<int>($"G:{o:x}");
    public uint Frame4D4A8A()=>T<uint>("Frame");
    public int DispatchAiVirtual10(object v,object r,IActorImage a)=>T<int>($"Dispatch:{v}:{r}:{a}");
    public int ActorVirtual10(IActorImage a)=>T<int>($"ActorV10:{a}");
    public void RestoreBaseline58B2A4(IActorImage a)=>Take($"Restore:{a}");
    public void SwitchCurrent58B248(IActorImage a,int r)=>Take($"Switch:{a}:{r}");
    public int RegionUid64140A(int w,int r,uint u)=>T<int>($"RegionUid:{w}:{r}:{u}");
    public IActorImage? PoolLookup4BB42E(int i)=>(IActorImage?)Take($"Pool:{i}");
    public int ActionEquals4D4906(IActorImage a,int x)=>T<int>($"Action:{a}:{x}");
    public int Flags1448And4D48E2(IActorImage a,int x)=>T<int>($"Flags:{a}:{x:x}");
    public int Flags138And2004B9EEE(IActorImage a)=>T<int>($"Flag138:{a}");
    public int RecursivePredicate5D0C1A(IActorImage a)=>T<int>($"Predicate:{a}");
    public int Attribute4D483A(IActorImage a,int x)=>T<int>($"Attr:{a}:{x:x}");
    public IActorImage? Search641C32(IActorImage a,int v)=>(IActorImage?)Take($"Search:{a}:{v}");
    public int Index4D48BC(IActorImage a)=>T<int>($"Index:{a}");
    public uint Uid4B9ECA(IActorImage a)=>T<uint>($"Uid:{a}");
    public int Distance4CA0A4(int a,int b)=>T<int>($"Distance:{a}:{b}");
    public Point32 Position5FFC8A(IActorImage a)=>T<Point32>($"Position:{a}");
    public Point32 ApproachPoint641FAA(Point32 a,Point32 b,int s)=>T<Point32>($"Approach:{a.X},{a.Y}:{b.X},{b.Y}:{s}");
    public int CurrentSkillRange56D66A(IActorImage a)=>T<int>($"Range:{a}");
    public int LibcRand44BEE8()=>T<int>("Rand");
    public uint LcgF628C6(uint b)=>T<uint>($"Lcg:{b}");
    public void Command5ACA52(IActorImage a,CommandRequest r)=>Take($"Command:{a}:{r.Command}:{r.P1}:{r.P2}:{r.P3}:{r.P4}:{r.P5}:{r.P6}:{r.P7}");
    public int CurrentSkillId56D63C(IActorImage a)=>T<int>($"CurrentId:{a}");
    public int CurrentSkillLevel56D652(IActorImage a)=>T<int>($"CurrentLevel:{a}");
    public int TrySetCurrent5C115E(IActorImage a,int id,int level)=>T<int>($"SetCurrent:{a}:{id}:{level}");
    public ISkillImage? SkillLookup6C0140(int id,int lv,int mode,int last)=>(ISkillImage?)Take($"Skill:{id}:{lv}:{mode}:{last}");
    public int SkillVirtual10(ISkillImage s,int q)=>T<int>($"SkillV10:{s}:{q}");
    public int SkillVirtual18(ISkillImage s,int q,int lv)=>T<int>($"SkillV18:{s}:{q}:{lv}");
    public int TemplateId4D48CE(IActorImage a)=>T<int>($"Template:{a}");
    public sealed record BossReply(int Changed,int Id,int Level,byte[] Text);
    public int BossOverride935066(int template,int ratio,int state,IActorImage a,int o,ref int id,ref int level,byte[] text)
    {
        BossReply reply=T<BossReply>($"Boss:{template}:{ratio}:{state}:{a}:{o:x}:{id}:{level}");
        id=reply.Id;level=reply.Level;reply.Text.CopyTo(text,0);return reply.Changed;
    }
    public ulong Strlen44B3D8(byte[] text)=>T<ulong>($"Strlen:{text[0]}");
    public void TextEffect5AB1B0(IActorImage a,int k,byte[] text,ulong len,int p4,int p5,int p6)=>Take($"Text:{a}:{k}:{text[0]}:{len}:{p4}:{p5}:{p6}");
    public int OwnedSkill56D5EE(IActorImage a,int id)=>T<int>($"Owned:{a}:{id}");
    public int OwnedSkillValue4F24E6(IActorImage a,int id,int q)=>T<int>($"OwnedValue:{a}:{id}:{q}");
    public int RegisterSkill6B2E4C(IActorImage a,int id,int lv,int p3,int p4)=>T<int>($"Register:{a}:{id}:{lv}:{p3}:{p4}");
}
sealed class Actor:IActorImage
{
    readonly string name;readonly List<string> trace;readonly byte[] image=new byte[0x2000];
    public readonly Dictionary<int,Queue<int>> ScriptReads=new();
    public Actor(string name,List<string> trace){this.name=name;this.trace=trace;}
    public override string ToString()=>name;
    public void Set(int o,int v)=>BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(o),v);
    public void Set16(int o,short v)=>BinaryPrimitives.WriteInt16LittleEndian(image.AsSpan(o),v);
    public int Peek(int o)=>BinaryPrimitives.ReadInt32LittleEndian(image.AsSpan(o));
    public int ReadI32(int o){trace.Add($"R:{name}:i32:{o:x}");return ScriptReads.TryGetValue(o,out var q)?q.Dequeue():Peek(o);}
    public short ReadI16(int o){trace.Add($"R:{name}:i16:{o:x}");return BinaryPrimitives.ReadInt16LittleEndian(image.AsSpan(o));}
    public uint ReadU32(int o){trace.Add($"R:{name}:u32:{o:x}");return unchecked((uint)Peek(o));}
    public void WriteI32(int o,int v){trace.Add($"W:{name}:{o:x}:{v}");Set(o,v);}
    public void WriteU32(int o,uint v){trace.Add($"W:{name}:{o:x}:{v}");Set(o,unchecked((int)v));}
    public void WriteU8(int o,byte v){trace.Add($"W8:{name}:{o:x}:{v}");image[o]=v;}
}
sealed class Holder:IHolderImage
{
    readonly List<string> trace;public uint Stamp,Interval;public object? Current;public IActorImage? Owner;
    public Holder(List<string> trace)=>this.trace=trace;
    public uint ReadU32(int o){trace.Add($"HR:{o:x}");return o==0?Stamp:o==0x1c?Interval:throw new Exception("Unknown holder offset");}
    public void WriteU32(int o,uint v){if(o!=0)throw new Exception();trace.Add($"HW:0:{v}");Stamp=v;}
    public object? ReadCurrentA8(){trace.Add("HP:A8");return Current;}
    public IActorImage? ReadOwnerB8(){trace.Add("HP:B8");return Owner;}
}
sealed class Skill:ISkillImage { public override string ToString()=>"S"; }
