using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerIndependent87220.Tests")]
namespace Jianxia2.Server.GS.Actors;
public enum Recovered_Player87220ByteKind{Unknown,Scalar,SymbolicFunction,SelfReference}
public readonly record struct Recovered_Player87220Byte(Recovered_Player87220ByteKind Kind,byte? RawValue,int? SourceFunctionAddress,int? TargetOffset);
public readonly record struct Recovered_Player87220Write(int Site,int Offset,int Width,string Kind,long Value);
public readonly record struct Recovered_Player87220Call(int Site,int Target,int ThisOffset);
public sealed record Recovered_Player87220FunctionIdentity(string SourceSymbol,int SourceAddress){public bool NativeCallable=>false;}
public readonly record struct New_Player87220ReleaseSummary(bool SourceCleanupCompleted,int SourceReads,int SourceWrites,int NewClearedBytes);
public sealed class Recovered_Player87220SentinelView
{
 private readonly Recovered_Player87220Member owner;
 internal Recovered_Player87220SentinelView(Recovered_Player87220Member owner){this.owner=owner;}
 public int SourceOffset{get{owner.EnsureLive();return 8;}}
}
/// <summary>Independent prerequisites only. The earlier a8d350 shared-config boundary is not executed or bypassed.</summary>
public sealed class Recovered_Player87220Member : IDisposable
{
 private readonly int profile;
 private bool disposed,constructed,adopted,tailKnown;
 private byte[]? bytes;
 private ulong knownMask;
 private Recovered_Player87220FunctionIdentity?[]? functions;
 private Recovered_FreshTreeHeader? tree;
 private Recovered_Player87220SentinelView? sentinel;
 private uint tail;
 private New_Player87220ReleaseSummary release;
 private Recovered_Player87220Member(int profile){this.profile=profile;}
 public int SourceEntry=>Player87220Facts.Entries[profile];
 public int SourcePlayerOffset=>Player87220Facts.Offsets[profile];
 public int RepresentedExtent=>Player87220Facts.Extents[profile];
 public int? NativeSize=>null;
 public bool NewIsDisposed=>disposed;
 public bool PrecedingPlayerConfigBoundaryClosed=>false;
 public New_Player87220ReleaseSummary CopyReleaseSummary()=>release;
 internal void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_Player87220Member));}
 public Recovered_Player87220SentinelView HeaderIdentity{get{EnsureLive();return sentinel??throw new InvalidOperationException("No tree.");}}
 public Recovered_Player87220SentinelView LeftIdentity{get{EnsureLive();if(tree is null||!ReferenceEquals(tree.LeftAt18,tree.HeaderAt08))throw new InvalidOperationException("Nonfresh tree left link.");return sentinel!;}}
 public Recovered_Player87220SentinelView RightIdentity{get{EnsureLive();if(tree is null||!ReferenceEquals(tree.RightAt20,tree.HeaderAt08))throw new InvalidOperationException("Nonfresh tree right link.");return sentinel!;}}
 public Recovered_Player87220FunctionIdentity FunctionAt(int index){EnsureLive();if(profile!=0||index<0||index>=3)throw new ArgumentOutOfRangeException(nameof(index));return functions![index]??throw new InvalidOperationException("Source function store not executed.");}
 public static Recovered_Player87220Member Recovered_ConstructAt4e8970()=>Construct(0,null);
 public static Recovered_Player87220Member Recovered_ConstructAt4f4248()=>Construct(1,null);
 public static Recovered_Player87220Member Recovered_ConstructAt4f2db6()=>Construct(2,null);
 private static Recovered_Player87220Member Construct(int profile,New_Player87220Faults? f)
 {
  var s=new Recovered_Player87220Member(profile);
  try
  {
   f?.At(profile,0,s);
   if(profile==0)
   {
    s.bytes=new byte[56];f?.At(profile,10,s);s.functions=new Recovered_Player87220FunctionIdentity?[3];f?.At(profile,11,s);if(f?.PoisonDefaults==true)Array.Fill(s.bytes,(byte)0xa7);
    s.Zero(48,8);f?.At(profile,1,s);s.Zero(0,48);f?.At(profile,2,s);
    for(int i=0;i<3;i++)
    {s.functions[i]=Player87220Facts.Identities[i];f?.At(profile,3+i*2,s);if(f?.PoisonRepeatedZeros==true)Array.Fill(s.bytes,(byte)0x9a,16*i+8,8);s.Zero(16*i+8,8);f?.At(profile,4+i*2,s);}
   }
   else
   {s.tree=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();f?.At(profile,3,s);s.sentinel=new(s);f?.At(profile,1,s);if(profile==2){s.tail=0;s.tailKnown=true;f?.At(profile,2,s);}}
   s.constructed=true;return s;
  }
  catch{int reads=s.tree is not null?s.ExecuteFreshTreeCleanup():0;int cleared=s.Drop();f?.FailureCleanup(reads,cleared);throw;}
 }
 private void Zero(int offset,int count){Array.Clear(bytes!,offset,count);for(int i=offset;i<offset+count;i++)knownMask|=1UL<<i;}
 private static Recovered_Player87220Byte Scalar(ulong value,int n)=>new(Recovered_Player87220ByteKind.Scalar,unchecked((byte)(value>>(8*n))),null,null);
 public Recovered_Player87220Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return default;
  if(profile==0)
  {
   if((knownMask&(1UL<<offset))==0)return default;
   if(offset<48&&offset%16<8&&functions![offset/16] is { } id)return new(Recovered_Player87220ByteKind.SymbolicFunction,null,id.SourceAddress,null);
   return Scalar(bytes![offset],0);
  }
  if(offset>=48)return tailKnown?Scalar(tail,offset-48):default;
  if(tree is null)return default;
  if(offset>=8&&offset<12)return Scalar(unchecked((uint)tree.DwordAt08),offset-8);
  if(offset>=16&&offset<24)return tree.RootAt10 is null?Scalar(0,0):default;
  if(offset>=24&&offset<40)
  {var link=offset<32?tree.LeftAt18:tree.RightAt20;return ReferenceEquals(link,tree.HeaderAt08)?new(Recovered_Player87220ByteKind.SelfReference,null,null,8):default;}
  if(offset>=40)return Scalar(tree.CountAt28,offset-40);return default;
 }
 public Recovered_Player87220Byte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 public Recovered_Player87220Write[] CopyConstructionWrites()=>constructed?(Recovered_Player87220Write[])Player87220Facts.Writes[profile].Clone():[];
 public Recovered_Player87220Call[] CopyConstructionCalls()=>constructed?(Recovered_Player87220Call[])Player87220Facts.Calls[profile].Clone():[];
 public Recovered_Player87220Write[] CopySourceCleanupWrites()=>[]; // Full original fresh paths independently prove no stores.
 internal void EnsureCanCleanup()
 {EnsureLive();if(!constructed)throw new InvalidOperationException("Incomplete member.");if(profile>0)RequireFreshTree();}
 private void RequireFreshTree()
 {if(tree is null||tree.RootAt10 is not null||tree.DwordAt08!=0||tree.CountAt28!=0||!ReferenceEquals(tree.LeftAt18,tree.HeaderAt08)||!ReferenceEquals(tree.RightAt20,tree.HeaderAt08))throw new InvalidOperationException("Nonfresh tree cleanup unclosed.");}
 private int ExecuteFreshTreeCleanup(){RequireFreshTree();var root=tree!.RootAt10;if(root is not null)throw new InvalidOperationException("Unclosed erase/release path.");return 1;}
 public void Dispose(){if(disposed)return;if(adopted)throw new InvalidOperationException("NEW lifetime: dispose owning independent set.");DisposeCore();}
 internal void NewAdopt(){EnsureLive();adopted=true;}
 internal void NewDisposeOwned()=>DisposeCore();
 private void DisposeCore(){if(disposed)return;EnsureCanCleanup();int reads=profile==0?0:ExecuteFreshTreeCleanup();int cleared=Drop();release=new(true,reads,0,cleared);}
 private int Drop()
 {int cleared=0;if(bytes is not null){Array.Clear(bytes);cleared=bytes.Length;bytes=null;}if(functions is not null){Array.Clear(functions);functions=null;}tree=null;sentinel=null;disposed=true;return cleared;}
 internal static Recovered_Player87220Member New_TestConstruct(int profile,New_Player87220Faults f)=>Construct(profile,f);
 internal void New_TestCapture(New_Player87220Faults f){f.Facts=CopyByteObservations();f.Member=this;f.Backing=bytes;f.FunctionReferences=functions;f.Sentinel=sentinel;if(bytes is not null)Array.Fill(bytes,(byte)0x9d);}
}
/// <summary>Owns only three independent later members. It cannot satisfy or cross Player+871a8.</summary>
public sealed class New_OwnedIndependentPlayer87220Members : IDisposable
{
 private readonly Recovered_Player87220Member?[] members=new Recovered_Player87220Member?[3];private readonly int[] cleanup=new int[3];private int completed,cleaned;private bool disposed;
 public bool PrecedingPlayerConfigBoundaryClosed=>false;
 private New_OwnedIndependentPlayer87220Members(){}
 public static New_OwnedIndependentPlayer87220Members New_ConstructIndependentMembers()=>Construct(null);
 private static New_OwnedIndependentPlayer87220Members Construct(New_Player87220Faults? f)
 {
  var s=new New_OwnedIndependentPlayer87220Members();
  try{for(int i=0;i<3;i++){s.members[i]=f is null?i switch{0=>Recovered_Player87220Member.Recovered_ConstructAt4e8970(),1=>Recovered_Player87220Member.Recovered_ConstructAt4f4248(),_=>Recovered_Player87220Member.Recovered_ConstructAt4f2db6()}:Recovered_Player87220Member.New_TestConstruct(i,f);s.members[i]!.NewAdopt();s.completed++;}return s;}
  catch{s.Dispose();f?.SetCleanup(s.CopyCleanupOffsets());throw;}
 }
 public Recovered_Player87220Member GetMember(int i){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedIndependentPlayer87220Members));if(i<0||i>=3)throw new ArgumentOutOfRangeException(nameof(i));return members[i]!;}
 public int[] CopyCleanupOffsets()=>cleanup[..cleaned];
 public void Dispose(){if(disposed)return;for(int i=0;i<completed;i++)members[i]!.EnsureCanCleanup();for(int i=completed-1;i>=0;i--){members[i]!.NewDisposeOwned();cleanup[cleaned++]=members[i]!.SourcePlayerOffset;members[i]=null;}disposed=true;completed=0;}
 internal static New_OwnedIndependentPlayer87220Members New_TestConstruct(New_Player87220Faults f)=>Construct(f);
}
internal sealed class New_Player87220InjectedFailure : Exception{}
internal sealed class New_Player87220Faults
{
 internal int Profile{get;init;}=-1;internal int Stage{get;init;}=-1;internal bool PoisonDefaults{get;init;}internal bool PoisonRepeatedZeros{get;init;}
 internal Recovered_Player87220SentinelView? Sentinel;internal Recovered_Player87220Byte[]? Facts;internal Recovered_Player87220Member? Member;internal byte[]? Backing;internal Recovered_Player87220FunctionIdentity?[]? FunctionReferences;
 internal int SourceChildReads{get;private set;}internal int NewClearedBytes{get;private set;}internal int[] CompletedMembersCleanup{get;private set;}=[];
 internal void At(int p,int stage,Recovered_Player87220Member s){if(p==Profile&&stage==Stage){s.New_TestCapture(this);throw new New_Player87220InjectedFailure();}}
 internal void FailureCleanup(int reads,int cleared){SourceChildReads=reads;NewClearedBytes=cleared;}
 internal void SetCleanup(int[] x)=>CompletedMembersCleanup=x;
}
