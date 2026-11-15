using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly OrdinaryRestCreationAttempt _restCreationAttempt=new();
    private sealed record RestCreateWire(string Account,string Id,long Connection,long Authentication,long Epoch,long Started);
    private RestCreateWire? _restCreateWire;
    private Task? _restCreateSend;
    private string _restCreateNotice="";
    private void CreateOrdinaryRestCharacter(string name,uint appearance,string gender)
    {
        if(_headgearFocusCreation.Blocked||_restCreationAttempt.Blocked||_adventureCatalog is not{Enabled:true,CanCreate:true} catalog||
            !OrdinaryRestDefinitions.Known(catalog.RestOffer)||!_ui.OrdinaryRestCreationSelected)return;
        var choices=catalog.Choices.Where(x=>x.AppearanceId==appearance&&x.Gender==gender).ToArray();
        if(choices.Length!=1)return;
        var policy=AdventureEnvelope.ChoicePolicy(catalog,choices[0]);
        var request=new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name.Trim(),AppearanceId=appearance,
            Gender=gender,PolicyId=policy.Id,PolicyVersion=policy.Version,RestIntent=catalog.RestOffer};
        if(_restCreationAttempt.Prepare(_adventureAccount,request))SendOrdinaryRestCreation(request);
    }
    private void RetryOrdinaryRestCreation()
    {
        if(_quest293Creation.Blocked||_headgearFocusCreation.Blocked)return;
        if(_restCreationAttempt.Phase!=RestCreationPhase.Unknown||_restCreationAttempt.Account!=_adventureAccount||
            _restCreationAttempt.Intent is not{} intent)return;
        // Explicit exact replay may resolve an existing creation even when a new
        // offer is disabled or character slots are now full. Never downgrade2002.
        SendOrdinaryRestCreation(intent);
    }
    private void SendOrdinaryRestCreation(AdventureCreateRequest intent)
    {
        if(!LegacyGameplayEnabled||!_connection.Connected||!_authenticated||_leaving||_selected!=0||
            _pendingAdventureCreate is not null||_pendingAdventureCatalog is not null||_pending.Count>=32||_headgearFocusCreation.Blocked||_quest293Creation.Blocked)return;
        var request=intent with{RequestId=Guid.NewGuid().ToString("N")};
        var w=new RestCreateWire(_adventureAccount,request.RequestId,_connectionGeneration,_authenticationGeneration,_adventureCreationEpoch,Environment.TickCount64);
        if(!_restCreationAttempt.Track(w.Account,request,w.Connection,w.Authentication,w.Epoch))return;
        if(_restCreateWire is{} old)_pending.Remove(old.Id);
        _restCreateWire=w;
        _pending.Add(w.Id,new(OrdinaryRestOp.CreateCharacter,_connectionGeneration,_authenticationGeneration,0));
        _restCreateNotice="NEW 创建已尝试发送，等待持久结果；关闭不会取消。";
        _restCreateSend=null;
        try{_restCreateSend=_connection.SendAsync(OrdinaryRestOp.CreateCharacter,request);
            _=_restCreateSend.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);}
        catch(Exception){MarkRestCreateUnknown(w,"发送结果未确认；请核对同一创建请求。");}
        RefreshRestCreationUi();
    }
    private void MarkRestCreateUnknown(RestCreateWire w,string message)
    {
        if(_restCreationAttempt.MarkUnknown(w.Account,w.Id,w.Connection,w.Authentication,w.Epoch))
        {_restCreateNotice=message;RefreshRestCreationUi();}
    }
    private void ProcessOrdinaryRestCreation()
    {
        ProcessHeadgearFocus();ProcessHeadgearFocusCreation();ProcessQuest293Creation();ProcessQuest293();
        if(_restCreateWire is{} w&&_restCreationAttempt.Phase==RestCreationPhase.Attempted)
        {
            if(w.Connection!=_connectionGeneration||w.Authentication!=_authenticationGeneration||w.Epoch!=_adventureCreationEpoch||w.Account!=_adventureAccount)
                RetireOrdinaryRestCreation();
            else if(_restCreateSend?.IsFaulted==true||_restCreateSend?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
            {if(_restCreateSend?.IsFaulted==true)_=_restCreateSend.Exception;MarkRestCreateUnknown(w,"上次创建结果未确认；只可显式核对同一请求，不会新建第二个请求。");}
        }
        RefreshRestCreationUi();
        RefreshQuest293CreationUi();RefreshHeadgearFocusCreationUi();
    }
    private void RetireOrdinaryRestCreation()
    {
        if(_restCreateWire is{} w)_pending.Remove(w.Id);
        if(_restCreateSend?.IsFaulted==true)_=_restCreateSend.Exception;
        _restCreateWire=null;_restCreateSend=null;_restCreationAttempt.Retire();
        if(_restCreationAttempt.Blocked)_restCreateNotice="上次创建结果未确认；同一账户可核对原请求，关闭不代表取消。";
    }
    private void RefreshRestCreationUi()
    {
        bool same=_restCreationAttempt.Account==_adventureAccount;
        _ui?.SetOrdinaryRestCreationState(_restCreationAttempt.Blocked,
            same&&_restCreationAttempt.Phase==RestCreationPhase.Unknown&&_authenticated&&!_leaving&&_selected==0&&_connection.Connected&&_pendingAdventureCatalog is null,
            _restCreationAttempt.Blocked&&!same?"另一个账户的创建结果未确认；不能用新请求覆盖。":_restCreateNotice);
    }
    private void HandleOrdinaryRestCreationResult(AdventureCreateResult reply)
    {
        if(!_authenticated||_leaving||_selected!=0||_restCreateWire is not{} w||w.Account!=_adventureAccount||
            w.Connection!=_connectionGeneration||w.Authentication!=_authenticationGeneration||w.Epoch!=_adventureCreationEpoch)return;
        var settled=_restCreationAttempt.TrySettle(reply,w.Account,w.Connection,w.Authentication,w.Epoch);
        if(settled==RestCreationSettlement.Ignored)return;
        if(settled==RestCreationSettlement.Unknown){_restCreateNotice="创建结果未确认；保留原请求，不自动重试。";RefreshRestCreationUi();return;}
        _pending.Remove(w.Id);_restCreateWire=null;_restCreateSend=null;
        if(settled==RestCreationSettlement.Accepted)
        {_restCreateNotice="NEW 休息角色已持久创建。";_ui.ShowCharacters(reply.Characters,_adventureAccount);_ui.SelectAdventureCreatedCharacter(reply.CharacterId);RequestAdventureCatalog();}
        else{_restCreateNotice="创建未执行："+reply.Code;RequestAdventureCatalog();}
        RefreshRestCreationUi();
    }
    private void OrdinaryRestCreationFailure(ActionResult result)
    {
        if(_restCreateWire is{} w&&result.RequestId==w.Id&&w.Connection==_connectionGeneration&&w.Authentication==_authenticationGeneration&&w.Epoch==_adventureCreationEpoch)
            MarkRestCreateUnknown(w,"创建返回通用错误，结果仍未确认；保留同一请求。");
    }
}
