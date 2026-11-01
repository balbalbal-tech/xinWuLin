using System.Text.Json;
using GsRecovery.Scheduler20261029;
using GsRecovery.DriverRegions20261029;
using GsRecovery.SupportedRoute20261029;
using GsAiStaticRecovery.Compiled;
using GsAiStaticRecovery.Escape9Retained;

// NEW synthetic same-backing test composition, not a live allocator or Host.
sealed class Escape9BackingAdapter:IMemory,IDispatch,ICallSiteNative
{
    public const ulong EscapeAddress=0xd0000,EscapeTable=0x1c217b0;
    public const ulong Manager=0xe2000,Node=0xe3000,Array=0xe4000;
    static readonly Dictionary<ulong,ulong> Members=new(){[0x20]=0x49,[0x30]=0x69,[0x50]=0x79,[0x80]=0xd1,[0xa0]=0xc1,[0xb0]=0xa1};
    readonly Strategy escapeStrategy;readonly List<(ulong Address,ulong Bits)> escapeWords=[];
    public readonly RetentionBridge Prior;public readonly OwnershipBackingAdapter Ownership;
    public readonly EscapeRequestBackingAdapter Requests;public readonly Escape9RetainedTick Tick;
    public readonly Scheduler Scheduler;public readonly SupportedRoute Route;
    public readonly List<string> Events=[];public Action<string>? AfterRead,AfterWrite;
    public int EscapeDispatches,Consumers;
    public Fixture F=>Prior.F;public Backing M=>F.M;
    public Escape9BackingAdapter(int[] initial,JsonElement tables,JsonElement escapeTable)
    {
        Prior=new(initial,tables,true,true);var m=M;
        escapeStrategy=m.AddStrategy(EscapeAddress);m.U(EscapeAddress,EscapeTable);m.I(EscapeAddress+8,-1);
        for(ulong offset=0x10;offset<0xd0;offset++)m.Put(EscapeAddress+offset,0,1);
        foreach(var member in Members)m.U(EscapeAddress+member.Key,member.Value);
        foreach(var word in escapeTable.EnumerateArray())
        {
            ulong offset=Convert.ToUInt64(word.GetProperty("slot").GetString()![2..],16);
            ulong value=Convert.ToUInt64(word.GetProperty("entry").GetString()![2..],16);
            m.U(EscapeTable+offset,value);escapeWords.Add((EscapeTable+offset,value));
        }
        foreach(var pair in new[]{(0x10UL,0xe09052UL),(0x18UL,0xe0b932UL),(0x30UL,0x55adb6UL),(0x68UL,0xe0a4c2UL),(0xc0UL,0xe0b0faUL),(0xd0UL,0xe0b27aUL)})
            if(Raw(EscapeTable+pair.Item1,8)!=pair.Item2)throw new InvalidOperationException("required original Escape table");
        _=GsAiStaticRecovery.RegistryParameter.RegistryParameterCore.SetE0B932(new RegistryParameterImage(m,escapeStrategy),0,9);
        m.U(0x1fa8,RetentionBridge.S);m.U(0x133930,EscapeAddress);
        m.I(0x129f90,1);m.I(0x129f98,2);m.I(0x1f60,0);m.I(0x1f68,2);
        m.I(0x129f88,15); // explicit synthetic config, not recovered runtime state
        Ownership=new(m,F.A);Prior.Native.Restore=Ownership.Restore;Prior.Native.Switch=Ownership.Switch;
        Requests=new(F,true);Tick=new(Prior.Native,Requests);Scheduler=new(this,this);Route=new(this);
        // Same known command2 backing used by the published request adapter. Manager
        // storage is disjoint from the Escape strategy, not another object alias.
        m.I(0x1070,37);m.I(0x113c,-1);m.I(0x1140,0);m.I(0x1460,0);m.I(0x14c4,0);
        m.Put(0x2360,0,1);m.Put(0x2388,701,2);m.Put(0x24c4,0,1);m.Put(0x24c5,0,1);
        for(ulong a=0x244c;a<0x24c4;a+=4)m.I(a,-111);
        m.I(0x28d8,-1);m.I(0x28e4,-2);m.I(0x81010,37);m.U(0x12d9e0,0);
        m.U(0x1e8d920,Manager);m.U(Manager+0x118,Node);m.U(Node+0x10,0);m.U(Node+0x18,0);
        m.I(Node+0x20,701);m.I(Node+0x24,2);m.U(Manager+0xc8,Array);m.I(Array+2*76+0x24,0);
        m.Trace.Clear();m.AfterRead=s=>{Events.Add(s);AfterRead?.Invoke(s);};m.AfterWrite=s=>{Events.Add(s);AfterWrite?.Invoke(s);};
    }
    public ulong Raw(ulong address,int length)
    {ulong value=0;for(int i=0;i<length;i++)value|=(ulong)M.Bytes[address+(ulong)i]<<(8*i);return value;}
    public int Raw32(ulong address)=>unchecked((int)(uint)Raw(address,4));
    public int Count=>unchecked((sbyte)Raw(0x24c4,1));
    void AdmitEscape()
    {
        if(!ReferenceEquals(M.RequireStrategy(EscapeAddress),escapeStrategy)||!ReferenceEquals(escapeStrategy.Memory,M)||
           !ReferenceEquals(M.RequireLiveActor(F.A.Address),F.A)||Raw(EscapeAddress,8)!=EscapeTable||Raw(EscapeAddress+8,4)!=9)
            throw new InvalidOperationException("required canonical initialized Escape9");
        for(ulong offset=0x10;offset<0xd0;offset+=8)
            if(Raw(EscapeAddress+offset,8)!=(Members.TryGetValue(offset,out var value)?value:0))
                throw new InvalidOperationException("required exact Escape9 member image");
        foreach(var (address,bits) in escapeWords)if(Raw(address,8)!=bits)throw new InvalidOperationException("required unchanged Escape9 table");
    }
    public uint U32(ulong address)=>Prior.U32(address);public ulong U64(ulong address)=>Prior.U64(address);
    public void Put32(ulong address,uint value)=>Prior.Put32(address,value);public uint Frame()=>Prior.Frame();
    public void InvokeCaptured(ulong owner,ulong table,ulong function,ulong receiver,ulong actor)
    {
        if(owner==RetentionBridge.S){Prior.InvokeCaptured(owner,table,function,receiver,actor);return;}
        if(owner!=EscapeAddress||receiver!=EscapeAddress||table!=EscapeTable||function!=0xe09052||actor!=F.A.Address)
            throw new InvalidOperationException("required exact Escape9 scheduler dispatch");
        AdmitEscape();EscapeDispatches++;try{_=Tick.TickE09052(F.A);}finally{AdmitEscape();}
    }
    public int Schedule58B392(ulong holder)=>Scheduler.Schedule58B392(holder);
    public void Consumer5AF3CC(ulong actor){Consumers++;throw new ConsumerRequired();}
    public void Run()=>Route.RunAdmittedPath(F.A.Address,this);
}
