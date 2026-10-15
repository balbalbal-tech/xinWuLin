using System.Reflection;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;
object QueueOf(Recovered_NpcFreshConstruction h)=>typeof(Recovered_NpcFreshConstruction).GetProperty("NewMobileQueueIdentity",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(h)!;
int checks=0;void Check(bool ok){if(!ok)throw new Exception("held_action_zero");checks++;}
void Reject(Action run){try{run();throw new Exception("expected boundary");}catch(Exception e)when(e is InvalidOperationException or NotSupportedException){checks++;}}
Known<T>K<T>(T x)=>Known<T>.Of(x);
(Recovered_NpcFreshConstruction root,FiniteWalkAuthority owner) Make(int action=1,int? c2=0)
{
 var h=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c().State!;h.Recovered_StoreIdentityAt4d4878(42);h.Recovered_SetupIndexAt5ae3ee(1);
 var attrs=new Dictionary<int,int>{{0x99,77}};if(c2.HasValue)attrs[0xc2]=c2.Value;
 var initial=new WalkInitialState{SourceId=K(42u),Action140=K(action),Callback148=K(WalkDispatcher.WalkCallback),Callback150=K(9L),DispatchFlag158=K((byte)0),Counter18B0=K(21),Idle18C4=K(22),Attributes=attrs,
  C=K(new Recovered_RawNpcCommand(2,11,12,13,14,15)),S=K(new Recovered_RawNpcCommand(2,21,22,23,24,25))};
 var bytes=Enumerable.Repeat<byte?>(0,512).ToArray();
 var world=new WalkWorldSnapshot("fixture",0,0,0,1,0,0,new uint?[512],new int?[512],bytes,bytes,bytes,"Explicit fixture native planes, not live map admission");
 var seed=new WalkRootSeed{Identity="held-fixture",Basis="explicit fixture current observations",RootPoolIndex0C=K(1),PoolCount=K(2),PoolSlotRootIdentity=K("held-fixture"),ContextOwnerRootIdentity=K("held-fixture"),OwnsCurrentOccupancy=K(true)};
 var a=FiniteWalkAuthority.BindHeldRoot(h,initial,new(world),seed,new HeldCurrentObservationImport("Explicit current fixture state imported into actual held authority, no production admission claim"));return(h,a);
}
ulong Bits(Recovered_NpcFreshConstruction h,int off,int width){ulong x=0;var bytes=h.CopyCurrentRange(off,width);for(int i=0;i<width;i++){if(!bytes[i].IsKnown||bytes[i].Value is null)throw new Exception();x|=(ulong)bytes[i].Value!.Value<<(i*8);}return x;}
foreach(int action in new[]{0,1})
{
 var (h,a)=Make(action);a.Enqueue(new(2,91,92,93,94,95));var before=a.Snapshot();var fifo=QueueOf(h);
 var receipt=a.InstallHeldActionZeroAt5aaec6(h,before.RootRevision);var after=a.Snapshot();
 Check(after.Root.Action140==K(0)&&Bits(h,0x140,4)==0);
 Check(Bits(h,0x148,8)==0x5bc85e&&Bits(h,0x150,8)==0&&Bits(h,0x158,1)==1);
 Check(after.Root.Callback148==K(0x5bc85eUL)&&after.Root.Callback150==K(0L)&&after.Root.DispatchFlag158==K((byte)1));
 Check(ReferenceEquals(fifo,QueueOf(h))&&after.QueueMutationVersion==before.QueueMutationVersion&&after.PendingCommands.SequenceEqual(before.PendingCommands));
 Check(after.Root.C==before.Root.C&&after.Root.S==before.Root.S&&after.Root.Attributes[0x99]==77&&after.Root.Counter18B0==K(21)&&after.Root.Idle18C4==K(22));
 Check(a.TryConsumeHeldActionZeroCompletion(receipt,h));Check(!a.TryConsumeHeldActionZeroCompletion(receipt,h));a.DisposeHeldRoot();
}
{
 var(h,a)=Make(c2:1);Reject(()=>a.InstallHeldActionZeroAt5aaec6(h,a.Snapshot().RootRevision));Check(Bits(h,0x140,4)==0&&Bits(h,0x148,8)==0x5bc85e&&Bits(h,0x150,8)==0&&Bits(h,0x158,1)==0);Check(a.Snapshot().Root.Attributes[0xc2]==1);a.DisposeHeldRoot();
}
{
 var(h,a)=Make(c2:null);Reject(()=>a.InstallHeldActionZeroAt5aaec6(h,a.Snapshot().RootRevision));Check(Bits(h,0x140,4)==0&&Bits(h,0x148,8)==0x5bc85e&&Bits(h,0x158,1)==0);a.DisposeHeldRoot();
}
foreach(int action in new[]{7,21,27}){var(h,a)=Make(action);Reject(()=>a.InstallHeldActionZeroAt5aaec6(h,0));Check(Bits(h,0x140,4)==(ulong)action&&Bits(h,0x150,8)==9);a.DisposeHeldRoot();}
{
 var(h,a)=Make();var(other,b)=Make();Reject(()=>a.InstallHeldActionZeroAt5aaec6(other,0));Check(Bits(h,0x140,4)==1);Reject(()=>a.InstallHeldActionZeroAt5aaec6(h,99));
 var r=a.InstallHeldActionZeroAt5aaec6(h,0);Check(!b.TryConsumeHeldActionZeroCompletion(r,other));Check(a.TryConsumeHeldActionZeroCompletion(r,h));a.DisposeHeldRoot();b.DisposeHeldRoot();
}
{
 var(h,a)=Make();var r=a.InstallHeldActionZeroAt5aaec6(h,0);a.Enqueue(new(1,0,0,0,0,0));Check(!a.TryConsumeHeldActionZeroCompletion(r,h));a.DisposeHeldRoot();
}
{
 var(h,a)=Make();var r=a.InstallHeldActionZeroAt5aaec6(h,0);var newer=a.InstallHeldActionZeroAt5aaec6(h,a.Snapshot().RootRevision);Check(!a.TryConsumeHeldActionZeroCompletion(r,h));Check(a.TryConsumeHeldActionZeroCompletion(newer,h));a.DisposeHeldRoot();
}
{
 var(h,a)=Make();var r=a.InstallHeldActionZeroAt5aaec6(h,0);a.ImportFiniteHeartbeatCurrentObservation(h,1,a.Snapshot().RootRevision,"Explicit fixture current binding observation");Check(!a.TryConsumeHeldActionZeroCompletion(r,h));a.DisposeHeldRoot();
}
{
 var(h,a)=Make();var r=a.InstallHeldActionZeroAt5aaec6(h,0);a.InvalidateHeldRegistration();Check(!a.TryConsumeHeldActionZeroCompletion(r,h));a.DisposeHeldRoot();
}
Console.WriteLine($"PASS {checks} actual held-authority action0 checks; no metric route/Host integration");
