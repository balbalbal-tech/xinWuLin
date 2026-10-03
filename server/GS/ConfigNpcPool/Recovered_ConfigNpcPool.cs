using System.Security.Cryptography;
using Jianxia2.GS;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Files;
using Recovered.GS.Configuration;
namespace Jianxia2.Server.GS.ConfigNpcPool;

public enum New_ConfigNpcPoolStatus { ActualOwnedColdPoolReady, NewColdPoolStopped,
    UnobservedFixedConfigPath, NewSelectedDecodeUnsupported, NewSelectedIniUnsupported }
public enum Recovered_KnownIniLoaderNullCause { ExplicitOpenFailure, ExplicitShortReadFailure }
public enum Recovered_NpcMaximumOrigin { NotEstablished, FixedPathIniGetter, SourceColdDefaultAfterExplicitLoaderNull }
public readonly record struct Recovered_NpcMaximumObservation(Recovered_NpcMaximumOrigin MaximumOrigin,
    string FixedRequestedPathHex,Recovered_FileOrigin? OriginalFileOrigin,int? OpenedByteLength,string? OpenedBytesSha256,
    int? IntegerGetterStatus,int? SourceMaximum,int? SignedDivisionStride,int? RequestedFirstBlockRoots,
    int GetterCallsCompleted,int? OriginalGlobalConfigLoaderReturn,
    Recovered_KnownIniLoaderNullCause? CallerObservedLoaderNullCause=null,string? CallerObservationSourceId=null,
    bool CompleteOriginalStartupExecuted=false,bool OriginalGlobalPublicationExecuted=false);
public readonly record struct New_ConfigNpcPoolResult(New_ConfigNpcPoolStatus Status,
    Recovered_NpcMaximumObservation Observation,New_NpcColdInitializationResult? PoolInitialization,
    string? NewFailure,bool ServerReady=false)
{
    /// <summary>The actual factory-owned pool. Caller owns its disposal if returned.</summary>
    public Recovered_ColdNpcPool? OwnedPool=>PoolInitialization?.State;
}

/// <summary>Fixed source game_setting.ini -> actual owned cold NPC pool, on a fresh global-config
/// projection only. No filesystem, arbitrary maximum, warm global import, native execution or
/// whole-startup success. FileSource provenance and NEW capacity rejection stay separate.</summary>
public static class Recovered_ConfigNpcPool
{
    public const int SourceColdNpcMaximum=30000; //89d4dd explicit constructor store, and89d63b getter default.
    public const int NewMaximumIniBytes=8*1024*1024;
    private static ReadOnlySpan<byte> Path=>"\\settings\\game_setting.ini"u8; //4b04db fixed operand.
    private static readonly string PathHex=Convert.ToHexString(Path);
    private static Recovered_NpcMaximumObservation Empty()=>new(Recovered_NpcMaximumOrigin.NotEstablished,
        PathHex,null,null,null,null,null,null,null,0,null);

    public static New_ConfigNpcPoolResult Recovered_InitializeFromFileSource(Recovered_GsFileSource source,
        New_NpcColdPoolLimits? newLimits=null)
        =>InitializeFromFileSource(source,newLimits,false);
    internal static New_ConfigNpcPoolResult InitializeFromFileSource(Recovered_GsFileSource source,
        New_NpcColdPoolLimits? newLimits,bool compactRuntime)
    {
        ArgumentNullException.ThrowIfNull(source);Recovered_FileRead? selected;
        try
        {
            if(!source.TryRead(Path,out selected))
                return new(New_ConfigNpcPoolStatus.UnobservedFixedConfigPath,Empty(),null,
                    "No supplied observation or mounted member establishes this path; not a native open failure");
        }
        catch(Recovered_KapkException)
        {
            // A matched archive's decode error is final; the frozen reader has not yielded an Origin.
            return new(New_ConfigNpcPoolStatus.NewSelectedDecodeUnsupported,Empty(),null,
                "Selected package decode rejected by the existing reader; no fallback/default initialization");
        }
        var bytes=selected!.Bytes;
        var observation=Empty() with{OriginalFileOrigin=selected.Origin,OpenedByteLength=bytes.Length,
            OpenedBytesSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()};
        if(bytes.Length>NewMaximumIniBytes)
            return new(New_ConfigNpcPoolStatus.NewSelectedIniUnsupported,observation,null,"NEW INI byte budget exceeded");
        try
        {
            var ini=new KIniFile(bytes);
            // Preserve all seven source integer-getter calls, including exact Missle spelling.
            // Unrelated values are discarded; neither raw bytes nor their values escape this method.
            _=ini.Recovered_GetInteger("ServerConfig"u8,"MaxSubWorldCount"u8,400);
            observation=observation with{GetterCallsCompleted=1};
            _=ini.Recovered_GetInteger("ServerConfig"u8,"MaxPlayerCount"u8,1200);
            observation=observation with{GetterCallsCompleted=2};
            var npc=ini.Recovered_GetInteger("ServerConfig"u8,"MaxNpcCount"u8,SourceColdNpcMaximum);
            observation=observation with{MaximumOrigin=Recovered_NpcMaximumOrigin.FixedPathIniGetter,
                IntegerGetterStatus=npc.Status,SourceMaximum=npc.Value,SignedDivisionStride=npc.Value/10,
                RequestedFirstBlockRoots=npc.Value/10-1,GetterCallsCompleted=3};
            _=ini.Recovered_GetInteger("ServerConfig"u8,"MaxItemCount"u8,300000);
            observation=observation with{GetterCallsCompleted=4};
            _=ini.Recovered_GetInteger("ServerConfig"u8,"MaxObjCount"u8,20000);
            observation=observation with{GetterCallsCompleted=5};
            _=ini.Recovered_GetInteger("ServerConfig"u8,"MaxMissleCount"u8,50000);
            observation=observation with{GetterCallsCompleted=6};
            _=ini.Recovered_GetInteger("ServerConfig"u8,"MaxWeaponEffectCount"u8,30000);
            observation=observation with{GetterCallsCompleted=7,OriginalGlobalConfigLoaderReturn=1};
        }
        catch(ArgumentException)
        {
            // NEW safe-parser/atoi domain failure is not native f56b28's null return.
            return new(New_ConfigNpcPoolStatus.NewSelectedIniUnsupported,observation,null,
                "Selected bytes exceed the existing safe INI/atoi subset; no fallback or claimed original failure");
        }
        return Compose(observation,newLimits,compactRuntime);
    }

    /// <summary>Explicit external observation, not proved by a missing input catalog or a decode
    /// exception. Source cold ctor30000 survives f56b28's null result; the startup caller ignores0.
    /// The observation label is caller provenance only, not verified filesystem evidence.</summary>
    public static New_ConfigNpcPoolResult Recovered_InitializeAfterExplicitLoaderNull(
        Recovered_KnownIniLoaderNullCause cause,string callerObservationSourceId,New_NpcColdPoolLimits? newLimits=null)
        =>InitializeAfterExplicitLoaderNull(cause,callerObservationSourceId,newLimits,false);
    internal static New_ConfigNpcPoolResult InitializeAfterExplicitLoaderNull(
        Recovered_KnownIniLoaderNullCause cause,string callerObservationSourceId,New_NpcColdPoolLimits? newLimits,bool compactRuntime)
    {
        if(!Enum.IsDefined(cause))throw new ArgumentOutOfRangeException(nameof(cause));
        if(string.IsNullOrWhiteSpace(callerObservationSourceId)||callerObservationSourceId.Length>256||callerObservationSourceId.Contains('\0'))
            throw new ArgumentException("NEW bounded nonempty observation label required",nameof(callerObservationSourceId));
        var observation=new Recovered_NpcMaximumObservation(Recovered_NpcMaximumOrigin.SourceColdDefaultAfterExplicitLoaderNull,
            PathHex,null,null,null,null,SourceColdNpcMaximum,SourceColdNpcMaximum/10,SourceColdNpcMaximum/10-1,
            0,0,cause,callerObservationSourceId);
        return Compose(observation,newLimits,compactRuntime);
    }
    private static New_ConfigNpcPoolResult Compose(Recovered_NpcMaximumObservation observation,New_NpcColdPoolLimits? limits,bool compactRuntime)
    {
        // Actual scalar value flows directly to the actual cold factory, never through report JSON.
        var pool=compactRuntime?
            New_CompactRuntimeColdNpcPool.New_InitializeCompactRuntimeConfiguredAt4b08c7(observation.SourceMaximum!.Value,limits):
            Recovered_ColdNpcPool.Recovered_InitializeConfiguredAt4b08c7(observation.SourceMaximum!.Value,limits);
        // Value result means no diagnostic heap allocation after the actual pool becomes owned.
        return new(pool.State is null?New_ConfigNpcPoolStatus.NewColdPoolStopped:New_ConfigNpcPoolStatus.ActualOwnedColdPoolReady,
            observation,pool,pool.NewFailure);
    }
}

/// <summary>Explicit NEW compact storage selection and resolved resource budgets are separate
/// from the unmodified source maximum and the actual initialization result. The selected profile
/// is a policy choice, never evidence of construction or actor activation.</summary>
public readonly record struct New_CompactRuntimeConfigNpcPoolResult(New_ConfigNpcPoolResult Result,
    New_NpcColdPoolLimits SelectedLimits)
{
    public string SelectedStorageProfile=>"NEW compact runtime";
    public Recovered_ColdNpcPool? OwnedPool=>Result.OwnedPool;
}

/// <summary>Opt-in compact composition. Uses the same fixed-path parser and source maximum as
/// the audit entry, with a fixed actual compact-owner factory and no caller factory callback.</summary>
public static class New_CompactRuntimeConfigNpcPool
{
    private static New_NpcColdPoolLimits Resolve(New_NpcColdPoolLimits? requested)
    {
        var defaults=New_CompactRuntimeColdNpcPool.New_CompactRuntimeDefaultLimits();
        return requested is null?defaults:requested.BlockLimits is null?requested with{BlockLimits=defaults.BlockLimits}:requested;
    }
    public static New_CompactRuntimeConfigNpcPoolResult New_InitializeFromFileSource(
        Recovered_GsFileSource source,New_NpcColdPoolLimits? newLimits=null)
    {
        var limits=Resolve(newLimits);
        return new(Recovered_ConfigNpcPool.InitializeFromFileSource(source,limits,true),limits);
    }
    public static New_CompactRuntimeConfigNpcPoolResult New_InitializeAfterExplicitLoaderNull(
        Recovered_KnownIniLoaderNullCause cause,string callerObservationSourceId,New_NpcColdPoolLimits? newLimits=null)
    {
        var limits=Resolve(newLimits);
        return new(Recovered_ConfigNpcPool.InitializeAfterExplicitLoaderNull(cause,callerObservationSourceId,limits,true),limits);
    }
}
