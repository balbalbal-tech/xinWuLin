namespace Jianxia2.Shared;
// Independent NEW task capability, not the skill/action or medicine catalog.
public static class MobileTaskFlowContract
{
    public const int Version = 2;
    public const string Policy = "new-source-mobile-task-flow-v2";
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
    public int TaskFlowVersion {get;init;}
    public string CatalogIdentity {get;init;}="";
    public string NpcKey {get;init;}="";
    public string Session {get;init;}="";
    public int TaskId {get;init;}
    public long ExpectedRevision {get;init;}
}
