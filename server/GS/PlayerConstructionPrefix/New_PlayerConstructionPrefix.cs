using System.Runtime.ExceptionServices;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Adaptations;
using Jianxia2.Server.GS.PlayerMomentum;
namespace Jianxia2.Server.GS.PlayerConstructionPrefix;

public enum New_PlayerPrefixStage { Constructing,PendingMemberAt4d9290,Disposed,CleanupIncomplete,PendingMemberAt4d92a2,PendingMemberAt4d92d8,PendingMemberAt4d930e,PendingMemberAt4d9344,PendingMemberAt4d937a,PendingMemberAt4d93c0 }
public enum New_PlayerPrefixByteKind { Unknown,Scalar,SymbolicVtable,SelfReference,OwnerReference,SymbolicFunction,NewBackingIdentity }
public readonly record struct New_PlayerPrefixByte(New_PlayerPrefixByteKind Kind,byte? Value,int? SymbolicAddress,int? ReferencePlayerOffset,string? Symbol);
public readonly record struct New_PlayerPrefixObservation(New_PlayerPrefixStage Stage,int ReturnedCalls,int? LastReturnedSite,int NextCallSite,int LiveHeldObjects,bool PlayerVptrWritten);
/// <summary>Explicit NEW cleanup diagnostic. Unknown original910d0 cleanup is never reported as performed.</summary>
public readonly record struct New_PlayerManagedCleanupObservation(New_PlayerPrefixObservation Prefix,string CleanupPolicy,bool UsesNewManagedCleanup,bool Child910d0Selected,int? Child910d0SourceCleanupEntry,Recovered_Player910d0CleanupKnowledge Child910d0SourceCleanupBehavior,bool Child910d0SourceCleanupExecuted);
public enum New_PlayerPrefixReleaseKind { NewReferenceDrop,ExistingComponentDispose }
public readonly record struct New_PlayerPrefixRelease(int Ordinal,int PlayerOffset,New_PlayerPrefixReleaseKind Kind);

/// <summary>Guarded view routes every read to the same held objects. It retains no raw child/backing.</summary>
public sealed class New_PlayerPrefixView
{
 readonly New_PlayerConstructionPrefix owner;
 internal New_PlayerPrefixView(New_PlayerConstructionPrefix owner){this.owner=owner;}
 public New_PlayerPrefixByte ObserveByte(int offset)=>owner.ObserveByte(offset);
 public int StringByteLength=>owner.ReadStringLength();
 public bool Child268ReferencesThisOwner=>owner.CheckSelfOwner();
 public bool Child91158ReferencesThisOwner=>owner.CheckSelfOwner91158();
 public int ReadGeneralDword(int offset)=>owner.ReadGeneral(offset);
 public int ReadRuleDword(int rule,int offset)=>owner.ReadRule(rule,offset);
 public bool TryGetWorldRuleIndex(int id,out int index)=>owner.FindWorld(id,out index);
}
/// <summary>NEW cleanup error retains the private partial owner solely for retrying actual cleanup.
/// It grants no constructed Player, active slot, identity or native completion.</summary>
public sealed class New_PlayerPrefixCleanupException : Exception
{
 readonly New_PlayerConstructionPrefix owner;
 internal New_PlayerPrefixCleanupException(New_PlayerConstructionPrefix owner,Exception error):base("NEW prefix cleanup incomplete; actual held references retained",error){this.owner=owner;}
 public void New_RetryCleanup()=>owner.Dispose();
}

/// <summary>Six existing fixed prefixes remain unchanged; the added fixed49 entry is an explicit NEW managed-cleanup composition.
/// Original +910d0 cleanup is Unknown/null and is never executed by its managed Dispose.
/// Borrows one actual momentum globals owner. Stops at the selected proved boundary; not Player/pool readiness.
/// Managed reference slots are compact and do not allocate the native0x92e90 root layout.</summary>
public sealed class New_PlayerConstructionPrefix : IDisposable
{
 private enum FixedPrefix { Calls33,Calls34,Calls37,Calls40,Calls43,Calls46,Calls49 }
 readonly object?[] held;
 readonly New_PlayerPrefixRelease[] releases;
 New_PlayerMomentumGlobals? globals;
 int completed,released;bool playerVptr,closing;
 New_PlayerPrefixStage stage=New_PlayerPrefixStage.Constructing;
 internal Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int>? Fault;
 private New_PlayerConstructionPrefix(New_PlayerMomentumGlobals globals,FixedPrefix prefix)
 {this.globals=globals;held=new object?[prefix switch{FixedPrefix.Calls33=>33,FixedPrefix.Calls34=>34,FixedPrefix.Calls37=>37,FixedPrefix.Calls40=>40,FixedPrefix.Calls43=>43,FixedPrefix.Calls46=>46,FixedPrefix.Calls49=>49,_=>throw new ArgumentOutOfRangeException(nameof(prefix))}];releases=new New_PlayerPrefixRelease[held.Length];}
 public static New_PlayerConstructionPrefix New_ConstructPrefixAt4d9010(New_PlayerMomentumGlobals globals)
 {ArgumentNullException.ThrowIfNull(globals);return Construct(globals,FixedPrefix.Calls33,null);}
 /// <summary>Fixed first34 calls on this same owner, including the accepted +872e8 member.</summary>
 public static New_PlayerConstructionPrefix New_Construct34CallPrefixAt4d9010(New_PlayerMomentumGlobals globals)
 {ArgumentNullException.ThrowIfNull(globals);return Construct(globals,FixedPrefix.Calls34,null);}
 /// <summary>Fixed first37 calls; holds the three accepted members on this same owner.</summary>
 public static New_PlayerConstructionPrefix New_Construct37CallPrefixAt4d9010(New_PlayerMomentumGlobals globals)
 {ArgumentNullException.ThrowIfNull(globals);return Construct(globals,FixedPrefix.Calls37,null);}
 /// <summary>Fixed first40 calls; directly holds the three accepted875a8 members on this owner.</summary>
 public static New_PlayerConstructionPrefix New_Construct40CallPrefixAt4d9010(New_PlayerMomentumGlobals globals)
 {ArgumentNullException.ThrowIfNull(globals);return Construct(globals,FixedPrefix.Calls40,null);}
 /// <summary>Fixed first43 calls; directly holds the three accepted90ec8 members on this owner.</summary>
 public static New_PlayerConstructionPrefix New_Construct43CallPrefixAt4d9010(New_PlayerMomentumGlobals globals)
 {ArgumentNullException.ThrowIfNull(globals);return Construct(globals,FixedPrefix.Calls43,null);}
 /// <summary>Fixed first46 calls; directly holds the three accepted91048 members on this owner.</summary>
 public static New_PlayerConstructionPrefix New_Construct46CallPrefixAt4d9010(New_PlayerMomentumGlobals globals)
 {ArgumentNullException.ThrowIfNull(globals);return Construct(globals,FixedPrefix.Calls46,null);}
 /// <summary>NEW fixed49 managed cleanup composition on this same root. Original910d0 cleanup remains Unknown/null/unexecuted.
 /// ObserveManagedCleanup() exposes that boundary before, during and after disposal.</summary>
 public static New_PlayerConstructionPrefix New_Construct49CallManagedCleanupPrefixAt4d9010(New_PlayerMomentumGlobals globals)
 {ArgumentNullException.ThrowIfNull(globals);return Construct(globals,FixedPrefix.Calls49,null);}
 static New_PlayerConstructionPrefix Construct(New_PlayerMomentumGlobals globals,FixedPrefix prefix,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int>? fault)
 {
  var s=new New_PlayerConstructionPrefix(globals,prefix){Fault=fault};
  try
  {
   for(int i=0;i<s.held.Length;i++)
   {
    s.At(New_PlayerPrefixTestPoint.BeforeCall,i);
    // One explicit direct managed factory per actual source call. No supplied-success callback.
    s.held[i]=s.ConstructOne(i);s.completed=i+1;s.At(New_PlayerPrefixTestPoint.AfterCall,i);
    if(i==0){s.playerVptr=true;s.At(New_PlayerPrefixTestPoint.AfterPlayerVptr,0);} //4d903a, after actual base return
   }
   s.stage=prefix switch{FixedPrefix.Calls33=>New_PlayerPrefixStage.PendingMemberAt4d9290,FixedPrefix.Calls34=>New_PlayerPrefixStage.PendingMemberAt4d92a2,FixedPrefix.Calls37=>New_PlayerPrefixStage.PendingMemberAt4d92d8,FixedPrefix.Calls40=>New_PlayerPrefixStage.PendingMemberAt4d930e,FixedPrefix.Calls43=>New_PlayerPrefixStage.PendingMemberAt4d9344,FixedPrefix.Calls46=>New_PlayerPrefixStage.PendingMemberAt4d937a,FixedPrefix.Calls49=>New_PlayerPrefixStage.PendingMemberAt4d93c0,_=>throw new ArgumentOutOfRangeException(nameof(prefix))};s.At(New_PlayerPrefixTestPoint.BeforePublish,s.held.Length);return s;
  }
  catch(Exception operation)
  {
   try{s.Dispose();}catch(Exception cleanup){throw new AggregateException("NEW prefix operation then cleanup errors",operation,cleanup);}
   ExceptionDispatchInfo.Capture(operation).Throw();throw;
  }
 }
 object ConstructOne(int index)=>index switch
 {
  0=>Recovered_CoreCharacterConstruction.Recovered_ConstructCoreAt4f3376(),
  1=>Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe(),
  2=>Recovered_PlayerChildC0.Recovered_ConstructAt63016c(),
  3=>Recovered_CMemberTongInfoConstruction.Recovered_ConstructAt828760(),
  4=>Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(this),
  5=>Recovered_PlayerChild2e0.Recovered_ConstructAt4f4032(),
  6=>New_OwnedByteString.New_DefaultAt4d90aa(),
  7=>Recovered_PlayerChild35c.Recovered_ConstructAt4f2ce2(),
  8=>Recovered_PlayerChild3a8.Recovered_ConstructAt761718(),
  9=>Recovered_PlayerChild50f8.Recovered_ConstructAt4f3438(),
  10=>Recovered_PlayerChild5148.Recovered_ConstructAt54180c(),
  11=>Recovered_PlayerChild51c8.Recovered_ConstructAt80133c(),
  12=>New_OwnedPlayer52d8.New_ConstructWithManagedBacking(),
  13=>Recovered_Player5b20Member.Recovered_ConstructAt5100ac(),
  14=>Recovered_Player5b20Member.Recovered_ConstructAtA6396c(),
  15=>Recovered_Player5b20Member.Recovered_ConstructAt52f1e4(),
  16=>Recovered_Player5b20Member.Recovered_ConstructAtDb8ddc(),
  17=>Recovered_Player5f00Member.Recovered_ConstructAt4ffd78(),
  18=>Recovered_Player5f00Member.Recovered_ConstructAt4f247e(),
  19=>Recovered_Player5f00Member.Recovered_ConstructAt4f24a4(),
  20=>Recovered_Player5f00Member.Recovered_ConstructAt4b9cfa(),
  21=>Recovered_Player5fa0Member.Recovered_ConstructAt4f3598(),
  22=>Recovered_Player5fa0Member.Recovered_ConstructAt517060(),
  23=>Recovered_Player5fa0Member.Recovered_ConstructAt4b9cfa(),
  24=>Recovered_Player5fa0Member.Recovered_ConstructAt4f283c(),
  25=>Recovered_Player6838Member.Recovered_ConstructAtAaa044(),
  26=>Recovered_Player6838Member.Recovered_ConstructAt4f41c0(),
  27=>Recovered_Player6838Member.Recovered_ConstructAt7e6104(),
  28=>Recovered_Player6838Member.Recovered_ConstructAt51eba8(),
  29=>globals!.Recovered_ConstructAtA8d350(),
  30=>Recovered_Player87220Member.Recovered_ConstructAt4e8970(),
  31=>Recovered_Player87220Member.Recovered_ConstructAt4f4248(),
  32=>Recovered_Player87220Member.Recovered_ConstructAt4f2db6(),
  33=>Recovered_PlayerChild872e8.Recovered_ConstructAt4f42e0(),
  34=>Recovered_Player87328Member.Recovered_ConstructAt4f2a98(),
  35=>Recovered_Player87328Member.Recovered_ConstructAtA2491c(),
  36=>Recovered_Player87328Member.Recovered_ConstructAtA3cfa4(),
  37=>Recovered_Player875a8Member.Recovered_ConstructAt4f367a(),
  38=>Recovered_Player875a8Member.Recovered_ConstructAtA83328(),
  39=>Recovered_Player875a8Member.Recovered_ConstructAt4f2e1e(),
  40=>Recovered_Player90ec8Member.Recovered_ConstructAt92dba8(),
  41=>Recovered_Player90ec8Member.Recovered_ConstructAt4f2b8a(),
  42=>Recovered_Player90ec8Member.Recovered_ConstructAt93c30c(),
  43=>Recovered_Player91048Member.Recovered_ConstructAt982888(),
  44=>Recovered_Player91048Member.Recovered_ConstructAtAb66de(),
  45=>Recovered_Player91048Member.Recovered_ConstructAt79d8e4(),
  46=>Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc(),
  47=>Recovered_PlayerChild91130.Recovered_ConstructAt4f44a4(),
  48=>Recovered_PlayerChild91158<New_PlayerConstructionPrefix>.Recovered_ConstructAtB8b8ac(this),
  _=>throw new ArgumentOutOfRangeException(nameof(index))
 };
 void At(New_PlayerPrefixTestPoint point,int index)=>Fault?.Invoke(this,point,index);
 void Live(){if(stage is New_PlayerPrefixStage.Disposed or New_PlayerPrefixStage.CleanupIncomplete||closing)throw new ObjectDisposedException(nameof(New_PlayerConstructionPrefix));}
 T Required<T>(int i)where T:class{Live();return held[i] as T??throw new InvalidOperationException("Source call has not returned for this held child");}
 public New_PlayerPrefixObservation Observe()=>new(stage,completed,completed==0?null:PlayerPrefixSourceFacts.Calls[completed-1].Site,completed<PlayerPrefixSourceFacts.Calls.Length?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d93c0,held.Count(x=>x is not null),playerVptr);
 public New_PlayerManagedCleanupObservation ObserveManagedCleanup()=>new(Observe(),"NEW managed component cleanup",true,held.Length==49,null,Recovered_Player910d0CleanupKnowledge.Unknown,false);
 public New_PlayerPrefixCall[] CopyReturnedCalls()=>PlayerPrefixSourceFacts.Calls[..completed];
 public New_PlayerPrefixRelease[] CopyExecutedReleases()=>releases[..released];
 public New_PlayerPrefixView BorrowView(){Live();return new(this);}
 internal int ReadStringLength()=>Required<New_OwnedByteString>(6).ByteLength;
 internal bool CheckSelfOwner(){var x=Required<Recovered_PlayerChild268<New_PlayerConstructionPrefix>>(4);return x.OwnerAt08.IsKnown&&ReferenceEquals(x.OwnerAt08.Value,this);}
 internal bool CheckSelfOwner91158(){Live();if(held.Length<=48||held[48] is not Recovered_PlayerChild91158<New_PlayerConstructionPrefix> child)throw new InvalidOperationException("Source call has not returned for the borrowed-root member");var x=child.CopyFields().OwnerAt00;return x.IsKnown&&ReferenceEquals(x.Value,this);}
 internal int ReadGeneral(int offset)=>Required<Recovered_KPlayerMomentum>(29).BorrowGeneralView().ReadDword(offset);
 internal int ReadRule(int rule,int offset)=>Required<Recovered_KPlayerMomentum>(29).BorrowRule(rule).ReadDword(offset);
 internal bool FindWorld(int id,out int index)=>Required<Recovered_KPlayerMomentum>(29).TryGetWorldRuleIndex(id,out index);
 static New_PlayerPrefixByte Scalar(byte? b)=>b.HasValue?new(New_PlayerPrefixByteKind.Scalar,b,null,null,null):default;
 static New_PlayerPrefixByte Symbol(New_PlayerPrefixByteKind kind,int? address=null,int? target=null,string? name=null)=>new(kind,null,address,target,name);
 static New_PlayerPrefixByte Tree(Recovered_FreshTreeHeader t,int rel,int origin)
 {
  if(rel>=8&&rel<12)return Scalar(unchecked((byte)((uint)t.DwordAt08>>(8*(rel-8)))));
  if(rel>=16&&rel<24)return t.RootAt10 is null?Scalar(0):default;
  if(rel>=24&&rel<40)return ReferenceEquals(rel<32?t.LeftAt18:t.RightAt20,t.HeaderAt08)?Symbol(New_PlayerPrefixByteKind.SelfReference,target:origin+8):default;
  if(rel>=40&&rel<48)return Scalar(unchecked((byte)(t.CountAt28>>(8*(rel-40)))));return default;
 }
 public New_PlayerPrefixByte ObserveByte(int offset)
 {
  Live();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));
  int index=-1;for(int i=0;i<completed;i++)if(offset>=PlayerPrefixSourceFacts.Calls[i].PlayerOffset)index=i;
  if(index<0||held[index] is not {} value)return default;
  var call=PlayerPrefixSourceFacts.Calls[index];int r=offset-call.PlayerOffset;if(r>=call.RepresentedExtent)return default;
  switch(value)
  {
   case Recovered_CoreCharacterConstruction core:
    if(r<8)return Symbol(New_PlayerPrefixByteKind.SymbolicVtable,playerVptr?0x1c20cf0:null,name:playerVptr?"_ZTV7KPlayer+16":"KCoreObject");
    if(r>=16&&r<64)return Tree(core.CoreChildAt10.TreeAt00,r-16,16);
    if(r>=64)return Tree(core.CoreChildAt10.TreeAt30,r-64,64);return default;
   case Recovered_FreshTreeHeader t:return Tree(t,r,call.PlayerOffset);
   case Recovered_PlayerChildC0 c:return Scalar(c.Recovered_ObserveRelativeByte(r));
   case Recovered_CMemberTongInfoConstruction c:
    var b1=c.Recovered_ObserveRelativeByte(r);return b1.Kind==Recovered_PlayerChild1a0ByteKind.SymbolicVtable?Symbol(New_PlayerPrefixByteKind.SymbolicVtable,name:c.SourceVtable.Symbol):Scalar(b1.RawSourceByte);
   case Recovered_PlayerChild268<New_PlayerConstructionPrefix> c:
    var b2=c.Recovered_ObserveRelativeByte(r);return b2.Kind==Recovered_PlayerChild268ByteKind.OwnerReference?CheckSelfOwner()?Symbol(New_PlayerPrefixByteKind.OwnerReference,target:0):default:Scalar(b2.RawSourceByte);
   case Recovered_PlayerChild2e0 c:return Scalar(c.Recovered_ObserveRelativeByte(r));
   case Recovered_PlayerChild35c c:return Scalar(c.Recovered_ObserveRelativeByte(r));
   case Recovered_PlayerChild3a8 c:
    var b3=c.ObserveRelativeByte(r);return b3.Kind==Recovered_Player3a8ByteKind.SelfReference?Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b3.ReferenceOffset):Scalar(b3.RawValue);
   case Recovered_PlayerChild50f8 c:
    var b4=c.ObserveRelativeByte(r);return b4.Kind==Recovered_Player50f8ByteKind.SelfReference?Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b4.ReferenceOffset):Scalar(b4.RawValue);
   case Recovered_PlayerChild5148 c:return Cohort(c.ObserveRelativeByte(r),call.PlayerOffset);
   case Recovered_PlayerChild51c8 c:return Cohort(c.ObserveRelativeByte(r),call.PlayerOffset);
   case New_OwnedPlayer52d8 c:
    var b5=c.ObserveRelativeByte(r);return b5.Kind==New_Player52d8ByteKind.NewManagedBackingIdentity?Symbol(New_PlayerPrefixByteKind.NewBackingIdentity):Scalar(b5.RawValue);
   case Recovered_Player5b20Member c:
    var b6=c.ObserveRelativeByte(r);return b6.Kind==Recovered_Player5b20ByteKind.FunctionIdentity?Symbol(New_PlayerPrefixByteKind.SymbolicFunction,b6.Function!.SourceAddress,name:b6.Function.OriginalSymbol):Scalar(b6.RawValue);
   case Recovered_Player5f00Member c:
    var b7=c.ObserveRelativeByte(r);return b7.Kind switch{Recovered_Player5f00ByteKind.SymbolicVtable=>Symbol(New_PlayerPrefixByteKind.SymbolicVtable,b7.SourceAddress),Recovered_Player5f00ByteKind.SelfReference=>Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b7.TargetOffset),_=>Scalar(b7.RawValue)};
   case Recovered_Player5fa0Member c:
    var b8=c.ObserveRelativeByte(r);return b8.Kind switch{Recovered_Player5fa0ByteKind.SymbolicVtable=>Symbol(New_PlayerPrefixByteKind.SymbolicVtable,b8.SourceAddress),Recovered_Player5fa0ByteKind.SelfReference=>Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b8.TargetOffset),_=>Scalar(b8.RawValue)};
   case Recovered_Player6838Member c:return Scalar(c.ObserveRelativeByte(r));
   case Recovered_KPlayerMomentum c:return Scalar(c.ObserveLogicalByte(r).Value);
   case Recovered_PlayerChild872e8 c:
    var b10=c.ObserveRelativeByte(r);return b10.Kind==Recovered_Player872e8ByteKind.SelfReference?Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b10.ReferenceOffset):Scalar(b10.Value);
   case Recovered_Player87328Member c:
    var b11=c.ObserveRelativeByte(r);return b11.Kind switch{Recovered_Player87328ByteKind.SymbolicVtable=>Symbol(New_PlayerPrefixByteKind.SymbolicVtable,b11.Address,name:b11.Symbol),Recovered_Player87328ByteKind.SymbolicFunction=>Symbol(New_PlayerPrefixByteKind.SymbolicFunction,b11.Address,name:b11.Symbol),Recovered_Player87328ByteKind.SelfReference=>Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b11.ReferenceOffset),_=>Scalar(b11.Value)};
   case Recovered_Player875a8Member c:
    var b12=c.ObserveRelativeByte(r);return b12.Kind switch{Recovered_Player875a8ByteKind.SymbolicFunction=>Symbol(New_PlayerPrefixByteKind.SymbolicFunction,b12.Address,name:b12.Symbol),Recovered_Player875a8ByteKind.SelfReference=>Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b12.ReferenceOffset),_=>Scalar(b12.Value)};
   case Recovered_Player90ec8Member c:
    var b13=c.ObserveRelativeByte(r);return b13.Kind==Recovered_Player90ec8ByteKind.SymbolicVtable?Symbol(New_PlayerPrefixByteKind.SymbolicVtable,b13.Address,name:b13.Symbol):Scalar(b13.Value);
   case Recovered_Player91048Member c:
    var b14=c.ObserveRelativeByte(r);return b14.Kind==Recovered_Player91048ByteKind.SelfReference?Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b14.ReferenceOffset):Scalar(b14.Value);
   case Recovered_PlayerChild910d0 c:return Scalar(c.ObserveRelativeByte(r).Value);
   case Recovered_PlayerChild91130 c:return Scalar(c.ObserveRelativeByte(r).Value);
   case Recovered_PlayerChild91158<New_PlayerConstructionPrefix> c:
    var b15=c.ObserveRelativeByte(r);return b15.Kind==Recovered_Player91158ByteKind.OwnerReference?b15.Owner.IsKnown&&ReferenceEquals(b15.Owner.Value,this)?Symbol(New_PlayerPrefixByteKind.OwnerReference,target:0):default:Scalar(b15.Value);
   case Recovered_Player87220Member c:
    var b9=c.ObserveRelativeByte(r);return b9.Kind switch{Recovered_Player87220ByteKind.SymbolicFunction=>Symbol(New_PlayerPrefixByteKind.SymbolicFunction,b9.SourceFunctionAddress),Recovered_Player87220ByteKind.SelfReference=>Symbol(New_PlayerPrefixByteKind.SelfReference,target:call.PlayerOffset+b9.TargetOffset),_=>Scalar(b9.RawValue)};
   default:return default;
  }
 }
 static New_PlayerPrefixByte Cohort(Recovered_CohortByte b,int origin)=>b.Kind switch{Recovered_CohortByteKind.SymbolicVtable=>Symbol(New_PlayerPrefixByteKind.SymbolicVtable,b.SymbolicValue),Recovered_CohortByteKind.SelfReference=>Symbol(New_PlayerPrefixByteKind.SelfReference,target:origin+b.SymbolicValue),_=>Scalar(b.RawValue)};
 public void Dispose()
 {
  if(stage==New_PlayerPrefixStage.Disposed)return;if(closing)throw new InvalidOperationException("NEW exclusive prefix cleanup required");closing=true;
  List<Exception>? errors=null;
  for(int i=completed-1;i>=0;i--)
  {
   if(held[i] is not {} child)continue;
   try
   {
    bool resource=child is IDisposable;if(child is IDisposable d)d.Dispose();
    held[i]=null;releases[released++]=new(i,PlayerPrefixSourceFacts.Calls[i].PlayerOffset,resource?New_PlayerPrefixReleaseKind.ExistingComponentDispose:New_PlayerPrefixReleaseKind.NewReferenceDrop);
    At(New_PlayerPrefixTestPoint.AfterRelease,i);
   }
   catch(Exception e){(errors??=[]).Add(e);} // continue draining later actual owned resources
  }
  globals=null;closing=false;stage=held.Any(x=>x is not null)?New_PlayerPrefixStage.CleanupIncomplete:New_PlayerPrefixStage.Disposed;
  Fault=null;
  if(errors is not null){Exception e=errors.Count==1?errors[0]:new AggregateException("NEW reverse-order cleanup errors",errors);if(stage==New_PlayerPrefixStage.CleanupIncomplete)throw new New_PlayerPrefixCleanupException(this,e);ExceptionDispatchInfo.Capture(e).Throw();}
 }
 internal static New_PlayerConstructionPrefix New_TestConstruct(New_PlayerMomentumGlobals globals,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int> fault)=>Construct(globals,FixedPrefix.Calls33,fault);
 internal static New_PlayerConstructionPrefix New_TestConstruct34(New_PlayerMomentumGlobals globals,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int> fault)=>Construct(globals,FixedPrefix.Calls34,fault);
 internal static New_PlayerConstructionPrefix New_TestConstruct37(New_PlayerMomentumGlobals globals,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int> fault)=>Construct(globals,FixedPrefix.Calls37,fault);
 internal static New_PlayerConstructionPrefix New_TestConstruct40(New_PlayerMomentumGlobals globals,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int> fault)=>Construct(globals,FixedPrefix.Calls40,fault);
 internal static New_PlayerConstructionPrefix New_TestConstruct43(New_PlayerMomentumGlobals globals,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int> fault)=>Construct(globals,FixedPrefix.Calls43,fault);
 internal static New_PlayerConstructionPrefix New_TestConstruct46(New_PlayerMomentumGlobals globals,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int> fault)=>Construct(globals,FixedPrefix.Calls46,fault);
 internal static New_PlayerConstructionPrefix New_TestConstruct49(New_PlayerMomentumGlobals globals,Action<New_PlayerConstructionPrefix,New_PlayerPrefixTestPoint,int> fault)=>Construct(globals,FixedPrefix.Calls49,fault);
 internal object? HeldForTest(int index)=>held[index];
}
internal enum New_PlayerPrefixTestPoint { BeforeCall,AfterCall,AfterPlayerVptr,BeforePublish,AfterRelease }
