using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly OrdinaryQuest293CreationAttempt _quest293Creation=new();
    private sealed record Quest293CreateWire(string Account,string Id,long Connection,long Authentication,long Epoch,long Started);
    private Quest293CreateWire? _quest293CreateWire;
    private Task? _quest293CreateSend;
    private string _quest293CreateNotice="";
    private void CreateQuest293Character(string name,uint appearance,string gender)
    {
        if(_headgearFocusCreation.Blocked||_restCreationAttempt.Blocked||_ui.OrdinaryRestCreationSelected)
        {_ui.SetStatus("293与休息是两种独立NEW新角色政策，请明确只选择一种。",true);return;}
        if(gender!="male"){_ui.SetStatus("293当前有限源链需男性角色完成283前置；不会自动更换角色性别。",true);return;}
        if(!CanSendAdventureCreation(AdventureOp.Create)||_adventureCatalog?.Quest293Offer is not { } identity||
            gender!="male"||name.Trim().Length is <2 or >16||
            !_adventureCatalog.Choices.Any(c=>c.AppearanceId==appearance&&c.Gender==gender))return;
        var choice=_adventureCatalog.Choices.Single(c=>c.AppearanceId==appearance&&c.Gender==gender);
        var policy=AdventureEnvelope.ChoicePolicy(_adventureCatalog,choice);
        var request=new OrdinaryQuest293CreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name.Trim(),AppearanceId=appearance,
            Gender=gender,PolicyId=policy.Id,PolicyVersion=policy.Version,Identity=identity,RequestId=Guid.NewGuid().ToString("N")};
        if(_quest293Creation.Prepare(_adventureAccount,request))SendQuest293Creation(request);
    }
    private void RetryQuest293Creation()
    {
        if(_headgearFocusCreation.Blocked||_restCreationAttempt.Blocked||_headgearFocusCreation.Blocked)return;
        var request=_quest293Creation.Retry(_adventureAccount,Guid.NewGuid().ToString("N"));
        if(request is not null)SendQuest293Creation(request);
    }
    private void SendQuest293Creation(OrdinaryQuest293CreateRequest request)
    {
        if(!LegacyGameplayEnabled||!_connection.Connected||!_authenticated||_leaving||_selected!=0||
            _pendingAdventureCreate is not null||_pendingAdventureCatalog is not null||_pending.Count>=32||_restCreationAttempt.Blocked||_headgearFocusCreation.Blocked)return;
        var w=new Quest293CreateWire(_adventureAccount,request.RequestId,_connectionGeneration,_authenticationGeneration,_adventureCreationEpoch,Environment.TickCount64);
        if(!_quest293Creation.Track(w.Account,request,w.Connection,w.Authentication,w.Epoch))return;
        if(_quest293CreateWire is { } old)_pending.Remove(old.Id);
        _quest293CreateWire=w;_pending.Add(w.Id,new(OrdinaryQuest293Op.Create,w.Connection,w.Authentication,0));
        _quest293CreateNotice="293新角色创建已尝试发送，关闭不会取消；等待持久回执。";
        _quest293CreateSend=null;
        try
        {
            _quest293CreateSend=_connection.SendAsync(OrdinaryQuest293Op.Create,request);
            _=_quest293CreateSend.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);
        }
        catch(Exception){_quest293Creation.MarkUnknown(w.Account,w.Id,w.Connection,w.Authentication,w.Epoch);}
        RefreshQuest293CreationUi();
    }
    private void RetireQuest293Creation()
    {
        if(_quest293CreateWire is { } old)_pending.Remove(old.Id);
        if(_quest293CreateSend?.IsFaulted==true)_=_quest293CreateSend.Exception;
        _quest293CreateWire=null;_quest293CreateSend=null;_quest293Creation.Retire();
    }
    private void ProcessQuest293Creation()
    {
        if(_quest293CreateWire is not { } w)return;
        if(w.Account!=_adventureAccount||w.Connection!=_connectionGeneration||w.Authentication!=_authenticationGeneration||w.Epoch!=_adventureCreationEpoch)
        {RetireQuest293Creation();return;}
        if(_quest293CreateSend?.IsFaulted==true||_quest293CreateSend?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
            _quest293Creation.MarkUnknown(w.Account,w.Id,w.Connection,w.Authentication,w.Epoch);
    }
    private void RefreshQuest293CreationUi()=>_ui?.SetQuest293CreationState(_quest293Creation.Blocked,
        _authenticated&&!_leaving&&_selected==0&&_quest293Creation.CanRetry(_adventureAccount),
        _quest293Creation.Unknown?"上次293角色创建结果未确认；只能同账户核对原请求，不会更换创建标识。":_quest293CreateNotice);
    private void HandleQuest293CreateResult(Packet packet)
    {
        if(_quest293CreateWire is not { } w||!_authenticated||_selected!=0||_leaving)return;
        OrdinaryQuest293CreateResult reply;
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload);
            if(!AdventureEnvelope.Object(doc.RootElement,"version","requestId","creationId","accepted","saved","code","characterId","createdIdentity","characters"))return;
            var root=doc.RootElement;
            if(root.GetProperty("createdIdentity").ValueKind!=JsonValueKind.Null&&!AdventureEnvelope.Object(root.GetProperty("createdIdentity"),"policy","version","sourceSha256"))return;
            if(root.GetProperty("characters").ValueKind!=JsonValueKind.Array)return;
            foreach(var c in root.GetProperty("characters").EnumerateArray())
                if(!AdventureEnvelope.Object(c,"id","name","level","appearanceId","mapId","archetype","gender","archived"))return;
            reply=packet.Json<OrdinaryQuest293CreateResult>();
            if(reply.Version!=1||reply.Code is null||reply.Characters is null||reply.Characters.Count>4||reply.Characters.Any(c=>c is null||c.Id==0||c.Name is null||c.Gender is null||c.Archetype is null||c.Level<=0||c.Archived)||reply.Characters.Select(c=>c.Id).Distinct().Count()!=reply.Characters.Count)return;
        }
        catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or OverflowException){return;}
        int result=_quest293Creation.Settle(reply,_adventureAccount,_connectionGeneration,_authenticationGeneration,_adventureCreationEpoch);
        if(result==0){RefreshQuest293CreationUi();return;}
        _pending.Remove(w.Id);_quest293CreateWire=null;_quest293CreateSend=null;
        _quest293CreateNotice=result>0?"293新角色已持久创建。":"创建未执行："+reply.Code;
        if(result>0){_ui.ShowCharacters(reply.Characters,_adventureAccount);_ui.SelectAdventureCreatedCharacter(reply.CharacterId);}
        RequestAdventureCatalog();RefreshQuest293CreationUi();
    }
}
