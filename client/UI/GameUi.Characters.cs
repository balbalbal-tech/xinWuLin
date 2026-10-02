using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private Button? _lifecycleConfirm;
    private LineEdit? _lifecycleName;
    private string _lifecycleExpectedName="";
    private void ShowCharacterLifecycle(CharacterSummary character,bool restore)
    {
        if(Page!="characters")return;CloseModal();_modal.Visible=true;
        var veil=new ColorRect{Color=new Color(0,0,0,.68f),MouseFilter=MouseFilterEnum.Stop};_modal.AddChild(veil);Ui.Fill(veil);
        var frame=Ui.Panel(_modal,Vector2.Zero,new Vector2(660,424));frame.Name="CharacterLifecycleDialog";Ui.Anchor(frame,LayoutPreset.Center,new Vector2(-330,-212),new Vector2(660,424));var c=Ui.Column(frame,12);
        c.AddChild(Ui.Label(restore?"恢复这位侠客":"封存这位侠客",28,Ui.Gold));
        c.AddChild(Ui.Wrap(restore?"恢复后可以再次选入江湖，原有角色、物品与进度保持完整。恢复需要一个空余活动角色名额":"封存只会将这位侠客移出活动角色列表，不删除任何存档。角色、物品与进度全部保留，之后可恢复；在线角色不能封存",18));
        c.AddChild(Ui.Label(character.Name+"  ·  Lv."+character.Level,24,Ui.Jade));c.AddChild(Ui.Wrap("请输入上方完整角色名，再点击确认",16,Ui.Muted));
        _lifecycleExpectedName=character.Name;_lifecycleName=Ui.Input("准确输入角色名，不会自动填入");_lifecycleName.Name="CharacterLifecycleName";_lifecycleName.MaxLength=32;c.AddChild(_lifecycleName);
        var row=Ui.Row(c);_lifecycleConfirm=Ui.Button(restore?"确认恢复":"确认封存",()=>{
            if(_lifecycleName is null||!string.Equals(_lifecycleName.Text,_lifecycleExpectedName,StringComparison.Ordinal)){SetStatus("输入的角色名不一致，请准确输入完整名称",true);return;}
            if(_lifecycleConfirm is not null)_lifecycleConfirm.Disabled=true;
            Request?.Invoke(restore?Op.CharacterRestore:Op.CharacterArchive,new CharacterLifecycleRequest{CharacterId=character.Id,ConfirmName=_lifecycleName.Text,RequestId=RequestToken()});SetStatus(restore?"正在恢复侠客…":"正在封存侠客…");
        },new Vector2(190,44));_lifecycleConfirm.Name=restore?"ConfirmCharacterRestore":"ConfirmCharacterArchive";_lifecycleConfirm.Disabled=true;row.AddChild(_lifecycleConfirm);
        _lifecycleName.TextChanged+=text=>{if(_lifecycleConfirm is not null)_lifecycleConfirm.Disabled=!string.Equals(text,_lifecycleExpectedName,StringComparison.Ordinal);};
        var cancel=Ui.Button("取消",CloseModal,new Vector2(110,44));cancel.Name="CancelCharacterLifecycle";row.AddChild(cancel);
        _modalStatus=Ui.Wrap("",16,Ui.Gold);c.AddChild(_modalStatus);_lifecycleName.GrabFocus();
    }
    private bool HandleCharacterLifecycleResult(ActionResult result)
    {
        if(result.RequestOpcode is not (Op.CharacterArchive or Op.CharacterRestore))return false;
        if(result.Success){SetStatus("操作成功，正在刷新角色列表…");return true;}
        if(_lifecycleConfirm is not null&&_lifecycleName is not null)_lifecycleConfirm.Disabled=!string.Equals(_lifecycleName.Text,_lifecycleExpectedName,StringComparison.Ordinal);
        SetStatus(result.Error switch{"character_online"=>"这位侠客仍在线，请先退出江湖再操作","character_name_mismatch"=>"角色名不一致，请准确输入完整名称","character_limit"=>"活动角色名额已满，请先封存另一位离线侠客","character_archived"=>"这位侠客已经封存","not_owner"=>"无法操作其他账号的侠客",_=>"角色操作未完成："+result.Error},true);return true;
    }
}
