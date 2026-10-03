using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.NpcCompactRuntime.Tests")]
namespace Jianxia2.Server.GS.Actors;

public sealed partial class New_OwnedNpcBlockPool
{
    // NEW explicitly selected runtime budget, separately measured in managed storage.
    // The original audit constructor/default8/hard32 remain unchanged. This profile's
    // 2,000 registry slots include ten source-reserved local-zero slots at stride200.
    public const int New_CompactHardMaximumRoots=1990;
    public const int New_CompactHardMaximumRegistrySlots=2000;
    public static New_NpcBlockLimits New_CompactRuntimeDefaultLimits()=>new(
        New_CompactHardMaximumRoots,New_CompactHardMaximumRegistrySlots,
        New_CompactHardMaximumRoots*(SourceElementStride+8L),New_CompactHardMaximumRoots*(long)ChildHeld,
        New_CompactHardMaximumRoots*(long)ChildCumulative,New_CompactHardMaximumRoots*(long)ChildHeld+ChildPeak-ChildHeld,
        New_CompactHardMaximumRoots*ChildRequests);

    /// <summary>NEW explicitly selected compact owner. It constructs the same actual source
    /// element count and children, using packed managed knownness/history. It does not initialize
    /// the source cold pool, assign identity, activate actors or execute native code. A configured
    /// maximum must be supplied by the separate configuration/cold-initialization composition.</summary>
    public static New_OwnedNpcBlockPool New_CreateCompactRuntimeOwner(int totalIndexLimit,int blockStride,
        New_NpcBlockLimits? newLimits=null,ulong newInitialLocalGeneration=0)=>
        new(totalIndexLimit,blockStride,newLimits??New_CompactRuntimeDefaultLimits(),newInitialLocalGeneration,true);
}
