using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public int TaskFlowVersion {get;}
    public int AcceptedTaskFlowVersion=>_starter261Accepted&&_taskFlowIdentity is{Length:64}?TaskFlowVersion:0;
    private string? _taskFlowIdentity;
    private MobileTaskFlowExperienceDomain? _taskFlowDomain;
    public MobileTaskFlowExperienceDomain? TaskFlowDomain=>AcceptedTaskFlowVersion==MobileTaskFlowContract.Version?_taskFlowDomain:null;
    private readonly record struct TaskFlowAuthenticationDecision(string? Identity,MobileTaskFlowExperienceDomain? Domain);
    private TaskFlowAuthenticationDecision PreflightTaskFlowAuthentication(AuthResult auth)
    {
        if(auth.TaskFlowVersionAccepted!=TaskFlowVersion||
            (TaskFlowVersion==0?(auth.TaskFlowCatalogIdentity is not null||auth.TaskFlowExperienceDomain is not null):
             auth.TaskFlowCatalogIdentity is not{Length:64} identity||!identity.All(char.IsAsciiHexDigit)||auth.TaskFlowExperienceDomain is not{ValidShape:true}))
            throw new InvalidDataException("mobile_task_flow_authentication");
        return new(auth.TaskFlowCatalogIdentity,auth.TaskFlowExperienceDomain);
    }
    private void CommitTaskFlowAuthentication(TaskFlowAuthenticationDecision decision)
    { _taskFlowIdentity=decision.Identity;_taskFlowDomain=decision.Domain; }
    private MobileTaskFlowRequest TaskFlowRequest()=>new(){TaskFlowVersion=TaskFlowVersion,CatalogIdentity=_taskFlowIdentity??""};
    private bool ValidTaskFlowTasks(IReadOnlyList<StarterStoryTaskState>? tasks)=>tasks is not null&&
        (TaskFlowVersion==0?tasks.Count==1&&tasks[0].TaskId==261:
            tasks.Count is >0 and <=MobileTaskFlowContract.MaximumTasks&&tasks.All(t=>t.TaskId>0)&&tasks.Select(t=>t.TaskId).Distinct().Count()==tasks.Count);
    private void ValidateTaskFlowReply(StarterStoryReply reply)
    {
        if(reply.TaskFlowVersion!=TaskFlowVersion||(TaskFlowVersion==0?reply.TaskFlowCatalogIdentity is not null:reply.TaskFlowCatalogIdentity!=_taskFlowIdentity))
            throw new InvalidDataException("mobile_task_flow_reply_identity");
    }
    private bool AdmitTaskFlowControl(ushort opcode,Versioned value)=>value is MobileTaskFlowRequest r&&
        r.TaskFlowVersion==TaskFlowVersion&&r.CatalogIdentity==_taskFlowIdentity&&(opcode switch{
            StarterStoryOp.StateRequest=>true,
            StarterStoryOp.Open=>r.NpcKey=="yesou"&&r.ExpectedRevision>0,
            StarterStoryOp.Accept or StarterStoryOp.Finish=>r.TaskId>0&&r.Session.Length>0&&r.ExpectedRevision>0,
            StarterStoryOp.Close=>r.Session.Length>0,_=>false});
    public bool TryChooseTaskFlow(int taskId,bool finish)
    {
        TickStarter261();if(TaskFlowVersion==0||_starter261Reply?.Menu is not{} menu)return false;
        var task=menu.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        if(task is null||(finish?!task.CanFinish:!task.CanAccept))return false;
        return SubmitStarter261(finish?StarterStoryOp.Finish:StarterStoryOp.Accept,
            TaskFlowRequest() with{TaskId=taskId,Session=menu.Session,ExpectedRevision=menu.Revision});
    }
}
