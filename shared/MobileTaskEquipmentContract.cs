namespace Jianxia2.Shared;
// NEW authenticated task-only inventory intent. It carries no item definition, reward or actor identity.
public sealed record MobileTaskEquipmentRequest:Versioned
{
    public int TaskFlowVersion {get;init;}
    public string CatalogIdentity {get;init;}="";
    public string NpcKey {get;init;}="";
    public string MenuSession {get;init;}="";
    public string Session {get;init;}="";
    public long ExpectedRevision {get;init;}
    public long InstanceId {get;init;}
    public int ItemGeneration {get;init;}
}
