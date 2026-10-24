namespace Jianxia2.Shared;
// Independent NEW task capability, not the skill/action or medicine catalog.
public static class MobileTaskFlowContract
{
    public const int Version = 4;
    public const string LaunchOption = "--mobile-task-flow-version";
    // One explicit current schema for both Host and Godot. No old flag/version alias.
    // Pure preflight: does not load resources, create a save or construct networking.
    public static int ParseLaunchArguments(IReadOnlyList<string> args)
    {
        int version=0;bool seen=false;
        for(int i=0;i<args.Count;i++)
        {
            string argument=args[i];
            if(!argument.StartsWith("--mobile-task-flow",StringComparison.Ordinal))continue;
            if(argument!=LaunchOption)throw new InvalidDataException("mobile_task_flow_option_unsupported");
            if(seen)throw new InvalidDataException("mobile_task_flow_duplicate_option");
            seen=true;
            if(i+1>=args.Count||args[i+1].StartsWith("--",StringComparison.Ordinal))throw new InvalidDataException("mobile_task_flow_version_missing");
            version=args[++i] switch {"0"=>0,"4"=>Version,_=>throw new InvalidDataException("mobile_task_flow_version")};
        }
        return version;
    }
    public const string Policy = "new-source-mobile-task-equipment-cash-v4";
    public const int MaximumTasks = 64;
    public const long MaximumExperience = 2_000_000_000;

}

// Server-derived immutable domain, delivered only by successful authentication.
public sealed record MobileTaskFlowExperienceDomain(long Quantum,long Maximum)
{
    public bool ValidShape=>Quantum is >0 and <=MobileTaskFlowContract.MaximumExperience&&Maximum is >=0 and <=MobileTaskFlowContract.MaximumExperience;
    public bool Contains(long value)=>ValidShape&&value>=0&&value<=Maximum&&value%Quantum==0;
}
public sealed record MobileTaskFlowRequest : Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public SourceFixedTaskTarget? Target {get;init;}
    public int TaskFlowVersion {get;init;}
    public string CatalogIdentity {get;init;}="";
    public string NpcKey {get;init;}="";
    public string Session {get;init;}="";
    public int TaskId {get;init;}
    public long ExpectedRevision {get;init;}
}

// Server-authenticated NEW semantic contacts, not native GS template claims.
public sealed record MobileTaskNpcRole(string Key,string Name,uint SourceSpawnId,uint EntryId,uint ModelId,uint MapId)
{
    public bool ValidShape=>Key is {Length:>0 and <=32}&&Key.All(c=>char.IsAsciiLetterOrDigit(c)||c=='-'||c=='_')&&
        Name is {Length:>0 and <=128}&&SourceSpawnId>0&&EntryId>0&&ModelId>0&&MapId>0;
}
