using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.OwnedRegionMember;
using Jianxia2.Server.GS.PackFileRelease;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionArrayLayout;
using Jianxia2.Server.GS.RegionConstruction;
using Jianxia2.Server.GS.RegionMemberLoading;

namespace Jianxia2.Server.GS.Bootstrap;

public sealed class OwnedRegionMemberInspectionRequest
{
    public const long MaximumTotalDecodedBytes = 64L * 1024 * 1024;
    public int WorldField08Operand { get; }
    public New_OwnedRegionMemberLimits Limits { get; }
    public long TotalDecodedByteBudget { get; }
    public OwnedRegionMemberInspectionRequest(int worldField08Operand, int maximumMemberBytes = 8 * 1024 * 1024,
        long maximumSteadyBytes = 64L * 1024 * 1024, long maximumAdmissionBytes = 72L * 1024 * 1024,
        long totalDecodedByteBudget = MaximumTotalDecodedBytes)
    {
        if (maximumMemberBytes is < 0 or > 8 * 1024 * 1024 || maximumSteadyBytes is < 0 or > 128L * 1024 * 1024 ||
            maximumAdmissionBytes is < 0 or > 136L * 1024 * 1024 || totalDecodedByteBudget is < 0 or > MaximumTotalDecodedBytes)
            throw new ArgumentException("NEW owned-member byte budgets are outside bounded nonnegative limits");
        WorldField08Operand = worldField08Operand;
        Limits = new(maximumMemberBytes, maximumSteadyBytes, maximumAdmissionBytes, MaximumSessions: 1);
        TotalDecodedByteBudget = totalDecodedByteBudget;
    }
}
public sealed record OwnedMemberSourceStop(New_OwnedRegionMemberState State, Recovered_RegionMemberPhase Phase,
    int WorldField08Operand, int? OriginalBarrierLoaderReturn, int? OriginalTrapLoaderReturn,
    int? OriginalNpcLoaderReturn, int? OriginalObjectLoaderReturn, int? OriginalOuterReturn,
    int? PendingNpcHeaderCount, uint? PendingObjectHeaderCount, int? LastCompletedSourceCheckpoint,
    int? UnsupportedSourceBoundary, string? UnsupportedReason, int LeaseOwnedBytesAtBoundary, int ObservationOwnedBytesAtBoundary);
public sealed record OwnedMemberCleanup(New_OwnedRegionMemberState EndedState, string Action,
    int LeaseOwnedBytesAfter, int ObservationOwnedBytesAfter, bool RetainsLoaderAfter,
    Recovered_ManagedReleaseReceipt? Receipt);
public sealed record OwnedMemberCandidate(int Index, int X, int Y, string CanonicalPathHex, string? RawRequestedPathHex,
    bool SeparatorComponentMappingProved, string? CommonFileIdHex, string Status, Recovered_FileOrigin? SelectedOrigin,
    int? SelectedByteCount, string? SelectedContentSha256, OwnedMemberSourceStop? SourceStop,
    OwnedMemberCleanup? Cleanup, string? Error);
public sealed record OwnedMemberGridSummary(int HeldRegions, int KnownBarrierCells, int UnknownBarrierCells,
    int KnownMapTrapCells, int UnknownMapTrapCells, string CanonicalFormat, string Sha256);
public sealed record OwnedRegionMemberInspectionReport(bool Requested, bool OwnedMemberInspectionSucceeded,
    bool ObservationPassComplete, string Status, string SuccessDefinition, int MapId, int WorldField08Operand,
    bool DescriptorAvailable, bool LayoutBoundaryAvailable, bool UpstreamMapInspectionSucceeded,
    bool UpstreamMapInspectionComplete, string UpstreamMapStatus, New_OwnedRegionMemberLimits Limits,
    long TotalDecodedByteBudget, long DecodedCandidateBytes, int CandidateCount, int AttemptedCandidates,
    int MemberPrefixSetCountAt6dac80, int PackageMembersObserved, int UnobservedMembers,
    int ManagedAdaptedReleases, int CancelledNpcBoundaries, int CancelledObjectBoundaries,
    int CancelledUnsupportedBoundaries, int SelectedLooseUnsupported, int ReadOrAdmissionErrors,
    IReadOnlyList<OwnedMemberCandidate> Candidates, LayoutHeldStateSummary? PostMemberHeldState,
    OwnedMemberGridSummary? PostMemberGrids, LayoutObservationFingerprint? HeldPrefixAfter,
    int FinalActiveSessions, long FinalSessionOwnedInputBytes, int FinalActiveLeases, long FinalPoolOwnedBufferBytes,
    bool CleanupComplete, bool SourceLoopCompleted, bool MembersRegistered, bool NpcCreated,
    bool ObjectCreated, bool ScriptExecuted, bool HeartbeatRegistered, bool WorldRegistered, bool ServerReady,
    IReadOnlyList<string> Boundaries);

internal static class Recovered_OwnedMemberInspection
{
    internal static OwnedRegionMemberInspectionReport Inspect(Recovered_GsFileSource source,
        Recovered_MapDescriptor? descriptor, Recovered_RegionArrayLayout? layout, MapInspectionReport map,
        OwnedRegionMemberInspectionRequest request)
    {
        var pool = Recovered_ExclusivePackFilePool.Recovered_ConstructAtF59dc2();
        var owner = new New_OwnedRegionMemberOwner(pool, request.Limits);
        var rows = new List<OwnedMemberCandidate>();
        int prefixSets=0, packages=0, missing=0, releases=0, npc=0, objects=0, unsupported=0, loose=0, errors=0;
        long decodedBytes=0; bool boundary=layout?.Phase==Recovered_RegionLayoutPhase.LayoutBoundaryAt6dac3f;
        OwnedRegionMemberInspectionReport Report(bool complete,string status)
        {
            bool clean=owner.ActiveSessions==0&&owner.SteadyOwnedInputBytes==0&&pool.ActiveLeaseCount==0&&pool.OwnedBufferBytes==0;
            // A cleanup failure is never returned as an ordinary successful report.
            if(!clean)throw new InvalidOperationException("Owned inspection cannot return with live session or pool byte ownership");
            var prefix=layout?.CopyPrefixObservation().CopyStorage();
            return new(true,complete&&errors==0&&unsupported==0&&loose==0,complete,status,
                "NEW bounded candidate classification plus actual managed cleanup; not source loop completion or spawn",
                map.MapId,request.WorldField08Operand,descriptor is not null,boundary,map.MapInspectionSucceeded,map.Complete,map.Status,
                request.Limits,request.TotalDecodedByteBudget,decodedBytes,descriptor?.Rect.Count??0,rows.Count,prefixSets,
                packages,missing,releases,npc,objects,unsupported,loose,errors,rows.AsReadOnly(),
                layout is { IsTerminal:true }?Recovered_LayoutInspection.Summarize(layout):null,
                layout is { IsTerminal:true }?SummarizeGrids(layout):null,
                prefix is null?null:new("actual held context after independently inspected member prefixes",prefix.Length,Sha(prefix)),
                owner.ActiveSessions,owner.SteadyOwnedInputBytes,pool.ActiveLeaseCount,pool.OwnedBufferBytes,clean,
                false,false,false,false,false,false,false,false,Array.AsReadOnly(new[]{
                    "same actual held array/context and byte-derived descriptor; layout report is immutable pre-member snapshot",
                    "NEW independent candidate pass: pending callbacks are explicitly cancelled before inspecting next candidate; not original loop advancement",
                    "source6dac3f formats the same byte-derived map stem; actual prefix setter6dac80 runs before each candidate",
                    "canonical/raw request admitted only after path validation, separator-component equality and filename-ID equality; original FileSource origin retained unchanged",
                    "package-only owned lifetime; selected loose or decode rejection never falls back or becomes observed whole-open failure",
                    "unobserved sources leave constructor knowledge intact; no original whole-open failure is invented",
                    "NPC/object counts are raw pending header operands, not validated/loaded records; callbacks remain unexecuted",
                    "positive managed releases keep OriginalOuterReturn unknown; cleanup receipts never prove original outer/source-loop completion",
                    "one session at a time; all owner/session/pool byte ownership ends before return; no immediate GC/global memory-free claim",
                    "NEW cumulative64MiB decoded admission cap is post bounded FileSource decode32MiB; not total process heap or pre-decode work bound",
                    "no member/world/heartbeat registration, NPC/object/script execution, filesystem/CWD change or server readiness"
                }));
        }
        if(descriptor is null||!boundary)return Report(false,"layout_or_descriptor_unavailable; members_not_inspected");
        var held=layout!;var context=held.GetHeldPathContextAtTerminalBoundary();
        // Second source sprintf at6dac5c uses literal13cfabd and the same original stem buffer.
        var prefixArgument=new Recovered_ObservedPath([.."\\maps\\"u8,..held.CopyMapStemBytes(),0]);
        foreach(var coordinate in descriptor.EnumerateRegions())
        {
            int index=rows.Count;byte[] canonical=descriptor.GetRegionPath(coordinate);byte[]? raw=null;
            bool mapping=false,sourceReadStarted=false;string? fileId=null,error=null,status=null;Recovered_FileRead? read=null;
            OwnedMemberSourceStop? stop=null;OwnedMemberCleanup? cleanup=null;bool halt=false;
            New_OwnedRegionMemberSession? session=null;
            try
            {
                context.Recovered_SetPrefixAtF55fa3(prefixArgument);prefixSets++;
                raw=Recovered_RegionMemberLoading.Recovered_FormatFilenameAt6cdf81(context,coordinate.X,coordinate.Y);
                Recovered_KapkArchive.ValidateAbsolutePath(canonical);Recovered_KapkArchive.ValidateAbsolutePath(raw);
                // Validation rejects traversal/ambiguous components first; this proof changes separators only.
                mapping=Normalize(canonical).AsSpan().SequenceEqual(Normalize(raw))&&
                    Recovered_KapkArchive.FilenameHash(canonical)==Recovered_KapkArchive.FilenameHash(raw);
                if(!mapping)throw new ArgumentException("Canonical-to-raw request component/hash equivalence not established");
                fileId=Recovered_KapkArchive.FilenameHash(raw).ToString("x8");
                sourceReadStarted=true;
                if(!source.TryRead(raw,out read))
                {
                    missing++;status="SuppliedSourceUnobserved";
                    session=owner.NewBeginUnobserved(held.GetHeldRegionAtTerminalBoundary(index),context,
                        request.WorldField08Operand,coordinate.X,coordinate.Y,"explicit-supplied-source-catalog");
                }
                else
                {
                    decodedBytes+=read!.Bytes.Length;
                    if(decodedBytes>request.TotalDecodedByteBudget)
                    {errors++;status="CumulativeDecodedBudgetRejected";halt=true;}
                    else if(read.Origin.Kind!=Recovered_FileOriginKind.Package)
                    {loose++;status="SelectedLooseUnsupported_NoFallback";}
                    else
                    {
                        packages++;
                        session=owner.NewBeginPackage(held.GetHeldRegionAtTerminalBoundary(index),context,
                            request.WorldField08Operand,coordinate.X,coordinate.Y,read);
                    }
                }
                if(session is not null)
                {
                    var q=session.NewRunToSourceBoundary(owner);
                    stop=new(q.State,q.SourcePhase,q.WorldField08Operand,q.OriginalBarrierLoaderReturn,q.OriginalTrapLoaderReturn,
                        q.OriginalNpcLoaderReturn,q.OriginalObjectLoaderReturn,q.OriginalOuterReturn,q.PendingNpcCount,q.PendingObjectCount,
                        q.LastCompletedSourceCheckpoint,q.UnsupportedSourceBoundary,q.NewUnsupportedReason,q.LeaseOwnedBytes,q.ObservationOwnedBytes);
                    status=q.State.ToString();
                    if(q.State==New_OwnedRegionMemberState.PendingManagedRelease)
                    {session.NewCompleteManagedRelease(owner,pool);releases++;}
                    else if(q.State==New_OwnedRegionMemberState.PendingNpcRecord){npc++;}
                    else if(q.State==New_OwnedRegionMemberState.PendingObjectRecord){objects++;}
                    else if(q.State==New_OwnedRegionMemberState.UnsupportedSourceInput){unsupported++;}
                }
            }
            catch(Recovered_KapkException ex)
            {errors++;error=ex.Message;status=sourceReadStarted?"SelectedSourceReadRejected_NoFallback":"CanonicalOrRawPathRejected";halt=true;}
            catch(Exception ex)when(ex is ArgumentException or Recovered_PathContextException or InvalidOperationException)
            {
                // Predictable admission/format errors are reported; cleanup runs below. A concrete
                // release failure is rethrown because it cannot be represented as clean completion.
                if(session is not null)throw;
                errors++;error=ex.Message;status="InputOrOwnedAdmissionRejected";halt=true;
            }
            finally
            {
                if(session is not null)
                {
                    bool cancelled=session.Snapshot.RetainsLoader;
                    if(cancelled)session.NewCancel(owner,pool);
                    var ended=session.Snapshot;
                    cleanup=new(ended.State,cancelled?"ExplicitNEWCancellation":ended.State==New_OwnedRegionMemberState.ManagedAdaptedCompletion?
                        "ExplicitNEWManagedRelease":"NoPositiveResourceOwnership",ended.LeaseOwnedBytes,ended.ObservationOwnedBytes,
                        ended.RetainsLoader,ended.ManagedReleaseReceipt);
                }
            }
            rows.Add(new(index,coordinate.X,coordinate.Y,Convert.ToHexString(canonical),raw is null?null:Convert.ToHexString(raw),
                mapping,fileId,status??"Unclassified",read?.Origin,read?.Bytes.Length,read is null?null:Sha(read.Bytes),stop,cleanup,error));
            // No member bytes, read, loader or lease are retained in report rows.
            if(halt)return Report(false,"read_mapping_or_budget_stop; all_acquired_resources_cleaned");
        }
        return Report(true,errors==0&&loose==0&&unsupported==0?
            "bounded_classification_and_cleanup_complete; source_loop_not_completed":"classification_contains_unsupported_sources; resources_cleaned");
    }
    private static byte[] Normalize(byte[] path)
    {var b=(byte[])path.Clone();for(int i=0;i<b.Length;i++)if(b[i]==92)b[i]=47;return b;}
    private static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static OwnedMemberGridSummary SummarizeGrids(Recovered_RegionArrayLayout layout)
    {
        using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);digest.AppendData("GS-OWNED-GRID-v1\0"u8);
        byte[] size=new byte[4];BinaryPrimitives.WriteInt32LittleEndian(size,layout.ConstructedCount);digest.AppendData(size);
        byte[] plane=new byte[512*5];int bk=0,bu=0,tk=0,tu=0;
        for(int i=0;i<layout.ConstructedCount;i++)
        {
            var region=layout.GetHeldRegionAtTerminalBoundary(i);
            foreach(int start in new[]{0x170,0x970})
            {
                for(int cell=0;cell<512;cell++)
                {
                    bool known=region.TryReadUInt32(start+cell*4,out uint value);plane[cell*5]=known?(byte)1:(byte)0;
                    BinaryPrimitives.WriteUInt32LittleEndian(plane.AsSpan(cell*5+1),known?value:0);
                    if(start==0x170){if(known)bk++;else bu++;}else{if(known)tk++;else tu++;}
                }
                digest.AppendData(plane);
            }
        }
        return new(layout.ConstructedCount,bk,bu,tk,tu,"GS-OWNED-GRID-v1",Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant());
    }
}
