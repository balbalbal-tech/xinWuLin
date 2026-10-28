using GsAiStaticRecovery.Angle;
using GsAiStaticRecovery.NavigationProbe;
using GsAiStaticRecovery.Template;
using GsAiStaticRecovery.Direction;
using GsAiStaticRecovery.RegionUid;
using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;
using GsAiStaticRecovery.RelatedObject;
using GsAiStaticRecovery.RelatedValidation;
using GsAiStaticRecovery.CommandValidation;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CandidateGate;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Position;
// A single sparse BYTE backing, never separate per-view read queues.
sealed class Backing:IRelatedMemory,IRelatedActorIdentity,ISkillTypeMemory,IDirectionMemory,ITemplateMemory,IProbeMemory,IAngleMemory {
 public readonly Dictionary<ulong,byte> Bytes=new(); public readonly Dictionary<ulong,Actor> Actors=new();
 public readonly List<string> Trace=new(); public Action<string>? AfterRead {get;set;}
 public void Put(ulong a,ulong value,int size){for(int i=0;i<size;i++)Bytes[unchecked(a+(ulong)i)]=(byte)((value>>(8*i))&255);}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 public ulong Get(ulong a,int size){ulong v=0;for(int i=0;i<size;i++)v|=(ulong)Bytes[unchecked(a+(ulong)i)]<<(8*i);string e=$"R{size}@{a:x}={v:x}";Trace.Add(e);AfterRead?.Invoke(e);return v;}
 public int ReadI32(ulong a)=>unchecked((int)Get(a,4));public ulong ReadU64(ulong a)=>Get(a,8);
 public IPositionActorImage RequirePositionActor(ulong address)=>(IPositionActorImage)RequireLiveActor(address);
 public Actor Add(ulong address){var a=new Actor(this,address);Actors.Add(address,a);return a;}
 public ulong RequireLiveAddress(IPredicateActorImage actor){var a=(Actor)actor;if(!ReferenceEquals(a.Memory,this)||!a.Live||!Actors.TryGetValue(a.Address,out var canonical)||!ReferenceEquals(canonical,a))throw new InvalidOperationException("invalid actor identity/lifecycle");Trace.Add($"Address@{a.Address:x}");return a.Address;}
 public IPredicateActorImage RequireLiveActor(ulong address){Trace.Add($"Bind@{address:x}");if(!Actors.TryGetValue(address,out var a)||!a.Live)throw new InvalidOperationException("unmapped/dead actor");return a;}
}
sealed class Actor(Backing m,ulong address):IValidationActorImage,IPositionActorImage {
 public Backing Memory=>m;public ulong Address=>address;public bool Live=true;
 public int ReadI32(long o)=>m.ReadI32(unchecked(address+(ulong)o));public int ReadI32(int o)=>ReadI32((long)o);
 public short ReadI16(long o)=>unchecked((short)m.Get(unchecked(address+(ulong)o),2));
 public sbyte ReadI8(long o)=>unchecked((sbyte)m.Get(unchecked(address+(ulong)o),1));
 public void WriteI32(long o,int v)=>m.I(unchecked(address+(ulong)o),v);
 public ICommandQueueImage QueueAddress144C()=>throw new InvalidOperationException("unexpected queue");
 public IGateStrategyImage? ReadCurrentStrategyFA0()=>throw new InvalidOperationException("unexpected strategy");
}
sealed class Fixture:IValidationNative,IValidationRoots,IPositionRoots,IValidationMemory,IValidationSkillManager,IValidationSender,IValidationRegionManager,IProbeNative,IAngleDistance {
 public readonly Backing M=new();public readonly Actor A,B,C;public readonly RelatedValidationAdapter Adapter;public readonly ValidationCore Gate;
 readonly object message=new(),dispatcher=new();public int FinalType {set=>M.I(0x40070,value);}public int QueryCount;public Action<Actor>? OnNotify {get;set;} public Action<Actor>? OnInvoke {get;set;}public Action<int>? OnQuery {get;set;}public Actor? Notified,Invoked;public int? Sent;
 public readonly SkillTypeQuery Types; public readonly UidStorage Uid; public readonly RegionUidCore Region; public readonly DirectionTable Directions; public readonly NavigationProbe Probe; public readonly AngleTable AngleCore; public Func<int,int,int,int,int>? DistanceRead; public int Distances; public Func<ulong,int,int,byte>? FlagRead; public int ProbeFlags,ProbeAngles; public uint TargetUid; public readonly TemplateLookup TemplatesCore; readonly Dictionary<ulong,TemplateImage> templateViews=new();
 public Fixture(){AngleCore=new(M,this);Probe=new(M,this,this);TemplatesCore=new(M);Directions=new(M);Types=new(M,new SkillMapFind(M));Uid=new(M);Region=new(Uid);A=M.Add(0x1000);B=M.Add(0x8000);C=M.Add(0xa000);Adapter=new(new RelatedObjectCore(M),M);Gate=new(this,this,this,this);
 foreach(int offset in new[]{0x74,0x7c,0x140,0x138,0x13c,0x460,0x4c4,0x1448})M.I(A.Address+(ulong)offset,0);
 M.U(0x1e8d920,0x20000);M.U(0x20118,0x30000);
 M.U(0x30010,0);M.U(0x30018,0x31000);M.I(0x30020,7);M.I(0x30024,0);
 M.U(0x31010,0);M.U(0x31018,0);M.I(0x31020,13);M.I(0x31024,1);
 M.U(0x200c8,0x40000);M.I(0x40024,0);M.I(0x40070,0);
 M.Put(0x2360,0,1);M.Put(0x2388,7,2);
 M.I(0x8f20c,0);M.I(0x9120c,0); // related flag accessor exact +8720C
 M.I(0x82fc,3);M.I(0xa2fc,9);
 M.U(0x1e8e4c8,0x3000);M.U(0x12d9e0,0x4000);M.I(0x4008,2);M.U(0x4000,0x5000);M.U(0x5000,0x8000);M.U(0x5008,0xa000);
 }
 public IPredicateActorImage? Resolve5FFB94(IPredicateActorImage a){M.Trace.Add("Resolve");return Adapter.Resolve5FFB94(a);}
 public void Notify4E7A20(IPredicateActorImage a,object msg,int three){if(!ReferenceEquals(msg,message)||three!=3)throw new Exception("notify args");Notified=(Actor)a;M.Trace.Add("Notify");OnNotify?.Invoke(Notified);}
 public object ReadMessageAddressAE100(){M.Trace.Add("Message");return message;}
 public IValidationSkillManager ReadSkillManager(){M.Trace.Add("SkillRoot");return new Manager(this,M.ReadU64(0x1e8d920));}
 sealed class Manager(Fixture f,ulong address):IValidationSkillManager {public int Query5D7250(int id)=>f.QueryAt(address,id);}
 public int Query5D7250(int id)=>throw new InvalidOperationException("use captured manager address");
 int QueryAt(ulong address,int id){int n=++QueryCount;M.Trace.Add("Query"+n);OnQuery?.Invoke(n);return Types.Query5D7250(address,id);}
 public object DispatcherC8D948(){M.Trace.Add("Dispatcher");return dispatcher;}
 public void InvokeC8DA2A(object d,int fourteen,ulong addr,IPredicateActorImage a,int id,int z,object? nul,int z7){if(!ReferenceEquals(d,dispatcher)||fourteen!=14||addr!=0x1387660||id!=13||z!=0||nul!=null||z7!=0)throw new Exception("invoke args");Invoked=(Actor)a;M.Trace.Add("Invoke");OnInvoke?.Invoke(Invoked);}
 public IValidationSender ReadSender2950(){M.Trace.Add("SenderRoot");return this;}
 public void Send64F77A(int index,int value,int zero){if(value!=32||zero!=0)throw new Exception("send args");Sent=index;M.Trace.Add("Send"+index);}
 public sbyte ReadI8(IPredicateActorImage a,long o)=>((Actor)a).ReadI8(o);
 public int Direction5D787E(int d,int n)=>Directions.Direction5D787E(d,n);
 public int Direction5D7854(int d,int n)=>Directions.Direction5D7854(d,n);
 public int Navigate5EA968(IValidationActorImage a,int off,int x,int y,int one){M.Trace.Add($"Navigate({off},{x},{y},{one})");ulong address=M.RequireLiveAddress(a);return Probe.Probe5EA968(unchecked(address+(ulong)off),x,y,one);}
 public int Angle516D81(int x,int y,int tx,int ty){ProbeAngles++;M.Trace.Add($"Angle({x},{y},{tx},{ty})");return AngleCore.Angle516D81(x,y,tx,ty);}
 public int Distance506118(int x,int y,int tx,int ty){Distances++;M.Trace.Add($"Distance({x},{y},{tx},{ty})");return DistanceRead is null?throw new InvalidOperationException("required original distance"):DistanceRead(x,y,tx,ty);}
 public byte WorldFlag6D9C9E(ulong world,int x,int y){ProbeFlags++;M.Trace.Add($"Flag({world:x},{x},{y})");return FlagRead is null?throw new InvalidOperationException("required original world flag"):FlagRead(world,x,y);}
 public IValidationRegionManager ReadRegionManager3420(){M.Trace.Add("RegionRoot");return this;}
 public int RegionUid64140A(int world,int region,uint uid)=>Region.RegionUid64140A(world,region,uid);
 public IPredicatePoolImage? ReadActorPool12A9E8()=>Uid.ReadActorPool641938();
 public IValidationTemplateManager ReadTemplateManager(){M.Trace.Add("TemplateRoot");return new Templates(this,M.ReadU64(0x1e8cfb0));}
 sealed class Templates(Fixture f,ulong manager):IValidationTemplateManager {public IValidationTemplateImage Lookup5F816A(int id){f.M.Trace.Add("TemplateLookup"+id);ulong address=f.TemplatesCore.Lookup5F816A(manager,id);if(!f.templateViews.TryGetValue(address,out var view)){view=new TemplateImage(f.M,address);f.templateViews.Add(address,view);}return view;}}
 sealed class TemplateImage(Backing m,ulong address):IValidationTemplateImage {public byte ReadU8(int o)=>checked((byte)m.Get(unchecked(address+(ulong)o),1));}
 public IPositionWorldTable ReadWorldTable5AD3B7()=>throw new InvalidOperationException("unknown world");
 public IPositionWorldTable ReadWorldTable5FFCCF()=>Uid.PositionWorlds();
 public int Run(int command)=>Gate.Gate5ACCE2(A,command,0,unchecked((int)TargetUid),13,0);
}
