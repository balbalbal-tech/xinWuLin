using GsAiStaticRecovery.Compiled;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CommandValidation;
using GsAiStaticRecovery.CandidateGate;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Position;

// TEST-ONLY image/identity binding. All algorithms are existing published sources.
// Not a production adapter, allocator, Escape-current Tick or skill implementation.
sealed class EscapeRequestBackingAdapter : IEscapeRequestNative, ICommandProducerNative,
    ICommandRoots, IValidationRoots, IValidationNative, IValidationMemory
{
    readonly Fixture f;
    readonly bool recoveredSkillType;
    readonly CommandProducerCore producer;
    readonly ValidationCore validation;
    readonly Dictionary<Actor, ActorView> views = new();
    public EscapeRequestBackingAdapter(Fixture fixture,bool recoveredSkillType=false)
    {
        f=fixture;
        this.recoveredSkillType=recoveredSkillType;
        validation=new(this,this,this,f);
        producer=new(this,this);
    }
    static InvalidOperationException Required(string name)=>new("required original "+name);
    Actor Check(IActorImage image)
    {
        if(image is not Actor a || !ReferenceEquals(a.Memory,f.M) ||
            !ReferenceEquals(f.M.RequireLiveActor(a.Address),a))
            throw new InvalidOperationException("required same-backing canonical actor");
        return a;
    }
    ActorView View(IActorImage image)
    {
        Actor a=Check(image);
        if(!views.TryGetValue(a,out var view)) views.Add(a,view=new(this,a));
        return view;
    }
    ActorView CheckView(ICommandActorImage image)
    {
        if(image is not ActorView view || !ReferenceEquals(view.Owner,this) ||
            !ReferenceEquals(View(view.Actor),view))
            throw new InvalidOperationException("required same-backing command view");
        return view;
    }
    public Point32 Position5FFC8A(IActorImage actor)
    {
        var p=f.Position.PositionValue5FFC8A(Check(actor));
        return new(p.X,p.Y);
    }
    public void Request5ACA52(IActorImage actor,CommandRequest request)
        =>producer.Request5ACA52(View(actor),new(request.Command,request.P1,request.P2,
            request.P3,request.P4,request.P5,request.P6,request.P7));
    public int Gate5ACCE2(ICommandActorImage actor,int command,int p1,int p2,int p3,int p4)
        =>validation.Gate5ACCE2(CheckView(actor),command,p1,p2,p3,p4);
    public int Action23Effect5BB940(ICommandActorImage actor)
    { CheckView(actor); throw Required("Action23Effect5BB940"); }

    sealed class ActorView(EscapeRequestBackingAdapter owner,Actor actor):IValidationActorImage
    {
        public EscapeRequestBackingAdapter Owner=>owner;
        public Actor Actor=>actor;
        Actor Current=>owner.Check(actor);
        ulong Address(long offset)=>unchecked(Current.Address+(ulong)offset);
        public int ReadI32(long offset)=>owner.f.M.ReadI32(Address(offset));
        public int ReadI32(int offset)=>ReadI32((long)offset);
        public short ReadI16(long offset)=>unchecked((short)owner.f.M.Get(Address(offset),2));
        public sbyte ReadI8(long offset)=>unchecked((sbyte)owner.f.M.Get(Address(offset),1));
        public void WriteI32(long offset,int value)=>owner.f.M.I(Address(offset),value);
        public IGateStrategyImage? ReadCurrentStrategyFA0()=>Current.ReadCurrentStrategyFA0();
        public ICommandQueueImage QueueAddress144C()=>new Queue(owner.f.M,Address(0x144c));
    }
    sealed class Queue(Backing memory,ulong address):ICommandQueueImage
    {
        public sbyte ReadI8(int offset)=>unchecked((sbyte)memory.Get(unchecked(address+(ulong)(long)offset),1));
        public void WriteI8(int offset,sbyte value)=>memory.Put(unchecked(address+(ulong)(long)offset),unchecked((byte)value),1);
        public ICommandSlotImage SlotAddressAtByteOffset(long offset)=>new Slot(memory,unchecked(address+(ulong)offset));
    }
    sealed class Slot(Backing memory,ulong address):ICommandSlotImage
    { public void WriteI32(int offset,int value)=>memory.I(unchecked(address+(ulong)(long)offset),value); }
    sealed class Pool(Backing memory,ulong address):IPredicatePoolImage
    {
        public int ReadCapacity08()=>memory.ReadI32(unchecked(address+8));
        public IPredicatePointerArrayImage? ReadArray00()
        { ulong a=memory.ReadU64(address);return a==0?null:new Pointers(memory,a); }
    }
    sealed class Pointers(Backing memory,ulong address):IPredicatePointerArrayImage
    {
        public IPredicateActorImage? ReadActorAtByteOffset(long offset)
        { ulong a=memory.ReadU64(unchecked(address+(ulong)offset));return a==0?null:memory.RequireLiveActor(a); }
    }
    sealed class Global(Backing memory,ulong address):ICommandGlobalImage
    {
        public int ReadI32(int offset)=>memory.ReadI32(unchecked(address+(ulong)(long)offset));
        public IPredicatePoolImage? ReadRelatedPool12A9E0()
        { ulong a=memory.ReadU64(unchecked(address+0x12a9e0));return a==0?null:new Pool(memory,a); }
    }
    public ICommandGlobalImage ReadGlobalVariable()=>new Global(f.M,f.M.ReadU64(0x1e8e4c8));
    public object? ReadWorldSetRootAddress()=>f.M.ReadU64(0x1e8df68);
    ICommandSkillManager ICommandRoots.ReadSkillManager()=>throw Required("CommandSkillManager");
    IValidationSkillManager IValidationRoots.ReadSkillManager()
    { ulong manager=f.M.ReadU64(0x1e8d920);return recoveredSkillType
        ? new SameBackingSkillTypeManager(f.M,manager) : new RequiredSkillManager(); }
    sealed class RequiredSkillManager:IValidationSkillManager
    { public int Query5D7250(int id)=>throw Required($"Query5D7250({id})"); }
    public IPredicatePoolImage? ReadActorPool12A9E8()=>f.Uid.ReadActorPool641938();
    public IPositionWorldTable ReadWorldTable5AD3B7()=>f.Uid.PositionWorlds();
    public sbyte ReadI8(IPredicateActorImage actor,long offset)
    {
        if(actor is IActorImage image)return unchecked((sbyte)f.M.Get(unchecked(Check(image).Address+(ulong)offset),1));
        if(actor is ICommandActorImage command)return CheckView(command).ReadI8(offset);
        throw new InvalidOperationException("required same-backing target image");
    }
    public object ReadMessageAddressAE100()=>throw Required("MessageAddressAE100");
    public IValidationRegionManager ReadRegionManager3420()=>throw Required("RegionManager3420");
    public IValidationTemplateManager ReadTemplateManager()=>throw Required("TemplateManager");
    public IValidationSender ReadSender2950()=>throw Required("Sender2950");
    public IPredicateActorImage? Resolve5FFB94(IPredicateActorImage actor)=>throw Required("Resolve5FFB94");
    public void Notify4E7A20(IPredicateActorImage receiver,object messageAddress,int three)=>throw Required("Notify4E7A20");
    public int Direction5D787E(int signedDirection,int sixtyFour)=>throw Required("Direction5D787E");
    public int Direction5D7854(int signedDirection,int sixtyFour)=>throw Required("Direction5D7854");
    public int Navigate5EA968(IValidationActorImage actor,int memberOffset,int x,int y,int one)=>throw Required("Navigate5EA968");
    public object DispatcherC8D948()=>throw Required("DispatcherC8D948");
    public void InvokeC8DA2A(object dispatcher,int fourteen,ulong fixedAddress,IPredicateActorImage related,int skillId,int zero5,object? null6,int zero7)=>throw Required("InvokeC8DA2A");
}
