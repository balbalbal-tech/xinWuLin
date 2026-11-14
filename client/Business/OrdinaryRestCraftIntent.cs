using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// NEW one explicit rest followed by at most one existing craft request.
// There is no client-time completion, resource reservation or automatic retry.
internal sealed class OrdinaryRestCraftIntent
{
    internal bool Active {get;private set;}
    internal bool Ready {get;private set;}
    internal int RecipeId {get;private set;}
    internal long InitialPlayerRevision {get;private set;}
    internal string Status {get;private set;}="";
    private string restId="";private uint character;private int generation;
    private long actorRevision,playerRevision;private ulong started,lastClock;
    internal bool Begin(OrdinaryCraftingState s,OrdinaryRestStartRequest request,ulong now)
    {
        if(Active||!OrdinaryCraftingQueue.Known(s)||s.Rest?.CanStart!=true||s.Pending is not null||
            request.Generation!=s.Generation||request.ExpectedActorRevision!=s.ActorRevision||request.ExpectedPlayerRevision!=s.PlayerRevision||
            request.RequestId is not {Length:32}||s.ActorRevision>long.MaxValue-2||s.PlayerRevision>long.MaxValue-2)return false;
        Active=true;Ready=false;RecipeId=s.Recipe.Id;character=s.CharacterId;generation=s.Generation;
        restId=request.RequestId;actorRevision=s.ActorRevision;InitialPlayerRevision=playerRevision=s.PlayerRevision;
        started=lastClock=now;Status="等待本次休息的已保存完成回执；之后最多制作1件";return true;
    }
    internal void Observe(OrdinaryCraftingState? s,bool fresh,ulong now)
    {
        if(!Active)return;
        if(now<lastClock||now-started>=30000){Stop("等待超时，未发制作已撤销；已发休息不因此取消");return;}lastClock=now;
        if(!fresh||s is null)return;
        if(!OrdinaryCraftingQueue.Known(s)||s.CharacterId!=character||s.Generation!=generation||s.Recipe.Id!=RecipeId)
        {Stop("当前角色或配方已变化，未发制作已撤销");return;}
        if(s.Rest?.LastReceipt is{} last&&last.RequestId==restId)
        {
            if(last.Status!="completed"||last.Code!=""||last.Credit<=0||last.TerminalActorRevision!=actorRevision+2||last.TerminalPlayerRevision!=playerRevision+2)
            {Stop("本次休息未正常完成，未发制作已撤销");return;}
            if(!s.CanStart||s.Code!=""||s.Pending is not null||s.Rest.Pending is not null)
            {Stop("休息已完成，但当前制作条件不足；未发制作已撤销");return;}
            Ready=true;Status="已核本次完成回执，等待现有请求通道制作1件";return;
        }
        if(s.Rest?.Pending is{} pending)
        {if(pending.RequestId!=restId)Stop("休息身份已变化，未发制作已撤销");return;}
        if(s.ActorRevision>actorRevision||s.PlayerRevision>playerRevision)Stop("未找到本次休息结果，未发制作已撤销");
    }
    internal bool Consume()
    {if(!Active||!Ready)return false;Active=Ready=false;Status="已结束本地计划；制作请求仍由现有服务端逐件确认";return true;}
    internal void Stop(string reason){Active=Ready=false;Status=reason;}
}
