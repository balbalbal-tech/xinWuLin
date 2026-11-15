using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly OrdinaryHeadgearFocusCreationAttempt _headgearFocusCreation=new();
    private sealed record HeadgearFocusCreateWire(string Account,string Id,long Connection,long Authentication,long Epoch,long Started);
    private HeadgearFocusCreateWire? _headgearFocusCreateWire;
    private Task? _headgearFocusCreateSend;
    private string _headgearFocusCreateNotice="";
    private void CreateHeadgearFocusCharacter(string name,uint appearance,string gender)
    {
        if(_restCreationAttempt.Blocked||_quest293Creation.Blocked||_ui.OrdinaryRestCreationSelected)
        {_ui.SetStatus("头饰组合不能同时选择休息；先核对其他未确认创建。",true);return;}
        if(gender!="male"){_ui.SetStatus("NEW头饰当前仅男性1011新角色；不会自动更换性别。",true);return;}
        if(!CanSendAdventureCreation(AdventureOp.Create)||_adventureCatalog?.HeadgearFocusOffer is not { } identity||
            gender!="male"||name.Trim().Length is <2 or >16||
            !_adventureCatalog.Choices.Any(c=>c.AppearanceId==appearance&&c.Gender==gender))return;
        if(appearance!=1011||(_ui.Quest293CreationSelected&&_adventureCatalog.Quest293Offer is null))return;
        var choice=_adventureCatalog.Choices.Single(c=>c.AppearanceId==appearance&&c.Gender==gender);
        var policy=AdventureEnvelope.ChoicePolicy(_adventureCatalog,choice);
        var request=new OrdinaryHeadgearFocusCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name.Trim(),AppearanceId=appearance,
            Gender=gender,PolicyId=policy.Id,PolicyVersion=policy.Version,Intent=new(identity,_ui.Quest293CreationSelected?_adventureCatalog.Quest293Offer:null),RequestId=Guid.NewGuid().ToString("N")};
        if(_headgearFocusCreation.Prepare(_adventureAccount,request))SendHeadgearFocusCreation(request);
    }
    private void RetryHeadgearFocusCreation()
    {
        if(_restCreationAttempt.Blocked||_quest293Creation.Blocked)return;
        var request=_headgearFocusCreation.Retry(_adventureAccount,Guid.NewGuid().ToString("N"));
        if(request is not null)SendHeadgearFocusCreation(request);
    }
    private void SendHeadgearFocusCreation(OrdinaryHeadgearFocusCreateRequest request)
    {
        if(!LegacyGameplayEnabled||!_connection.Connected||!_authenticated||_leaving||_selected!=0||
            _pendingAdventureCreate is not null||_pendingAdventureCatalog is not null||_pending.Count>=32||_restCreationAttempt.Blocked||_quest293Creation.Blocked)return;
        var w=new HeadgearFocusCreateWire(_adventureAccount,request.RequestId,_connectionGeneration,_authenticationGeneration,_adventureCreationEpoch,Environment.TickCount64);
        if(!_headgearFocusCreation.Track(w.Account,request,w.Connection,w.Authentication,w.Epoch))return;
        if(_headgearFocusCreateWire is { } old)_pending.Remove(old.Id);
        _headgearFocusCreateWire=w;_pending.Add(w.Id,new(OrdinaryHeadgearFocusOp.Create,w.Connection,w.Authentication,0));
        _headgearFocusCreateNotice="头饰新角色创建已尝试发送，关闭不会取消；等待持久回执。";
        _headgearFocusCreateSend=null;
        try
        {
            _headgearFocusCreateSend=_connection.SendAsync(OrdinaryHeadgearFocusOp.Create,request);
            _=_headgearFocusCreateSend.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);
        }
        catch(Exception){_headgearFocusCreation.MarkUnknown(w.Account,w.Id,w.Connection,w.Authentication,w.Epoch);}
        RefreshHeadgearFocusCreationUi();
    }
    private void RetireHeadgearFocusCreation()
    {
        if(_headgearFocusCreateWire is { } old)_pending.Remove(old.Id);
        if(_headgearFocusCreateSend?.IsFaulted==true)_=_headgearFocusCreateSend.Exception;
        _headgearFocusCreateWire=null;_headgearFocusCreateSend=null;_headgearFocusCreation.Retire();
    }
    private void ProcessHeadgearFocusCreation()
    {
        if(_headgearFocusCreateWire is not { } w)return;
        if(w.Account!=_adventureAccount||w.Connection!=_connectionGeneration||w.Authentication!=_authenticationGeneration||w.Epoch!=_adventureCreationEpoch)
        {RetireHeadgearFocusCreation();return;}
        if(_headgearFocusCreateSend?.IsFaulted==true||_headgearFocusCreateSend?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
            _headgearFocusCreation.MarkUnknown(w.Account,w.Id,w.Connection,w.Authentication,w.Epoch);
    }
    private void RefreshHeadgearFocusCreationUi()=>_ui?.SetHeadgearFocusCreationState(_headgearFocusCreation.Blocked,
        _authenticated&&!_leaving&&_selected==0&&_headgearFocusCreation.CanRetry(_adventureAccount),
        _headgearFocusCreation.Unknown?"上次头饰角色创建结果未确认；只能同账户核对原请求，不会更换创建标识。":_headgearFocusCreateNotice);
    private static bool HeadgearFocusIntentShape(JsonElement value)
    {
        if(!AdventureEnvelope.Object(value,"headgear","quest293") ||
           !AdventureEnvelope.Object(value.GetProperty("headgear"),"policy","version","definitionSha256"))return false;
        var quest=value.GetProperty("quest293");
        return quest.ValueKind==JsonValueKind.Null||AdventureEnvelope.Object(quest,"policy","version","sourceSha256");
    }
    private void HandleHeadgearFocusCreateResult(Packet packet)
    {
        if(_headgearFocusCreateWire is not { } w||!_authenticated||_selected!=0||_leaving)return;
        OrdinaryHeadgearFocusCreateResult reply;
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload);
            if(!AdventureEnvelope.Object(doc.RootElement,"version","requestId","creationId","accepted","saved","code","characterId","createdIntent","characters"))return;
            var root=doc.RootElement;
            if(root.GetProperty("createdIntent").ValueKind!=JsonValueKind.Null&&!HeadgearFocusIntentShape(root.GetProperty("createdIntent")))return;
            if(root.GetProperty("characters").ValueKind!=JsonValueKind.Array)return;
            foreach(var c in root.GetProperty("characters").EnumerateArray())
                if(!AdventureEnvelope.Object(c,"id","name","level","appearanceId","mapId","archetype","gender","archived"))return;
            reply=packet.Json<OrdinaryHeadgearFocusCreateResult>();
            if(reply.Version!=1||reply.Code is null||reply.Characters is null||reply.Characters.Count>4||reply.Characters.Any(c=>c is null||c.Id==0||c.Name is null||c.Gender is null||c.Archetype is null||c.Level<=0||c.Archived)||reply.Characters.Select(c=>c.Id).Distinct().Count()!=reply.Characters.Count)return;
        }
        catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or OverflowException){return;}
        int result=_headgearFocusCreation.Settle(reply,_adventureAccount,_connectionGeneration,_authenticationGeneration,_adventureCreationEpoch);
        if(result==0){RefreshHeadgearFocusCreationUi();return;}
        _pending.Remove(w.Id);_headgearFocusCreateWire=null;_headgearFocusCreateSend=null;
        _headgearFocusCreateNotice=result>0?"头饰新角色已持久创建。":"创建未执行："+reply.Code;
        if(result>0){_ui.ShowCharacters(reply.Characters,_adventureAccount);_ui.SelectAdventureCreatedCharacter(reply.CharacterId);}
        RequestAdventureCatalog();RefreshHeadgearFocusCreationUi();
    }
}
