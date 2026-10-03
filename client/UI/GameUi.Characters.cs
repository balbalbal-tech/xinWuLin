using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private Button? _lifecycleConfirm;
    private LineEdit? _lifecycleName;
    private string _lifecycleExpectedName="";
    private void ShowCharacterLifecycle(CharacterSummary character,bool restore)=>ShowSourceCharacterLifecycle(character,restore);
    private bool HandleCharacterLifecycleResult(ActionResult result)
    {
        if(result.RequestOpcode is not (Op.CharacterArchive or Op.CharacterRestore))return false;
        if(result.Success){SetStatus("操作成功，正在刷新角色列表…");return true;}
        if(_lifecycleConfirm is not null&&_lifecycleName is not null)_lifecycleConfirm.Disabled=!string.Equals(_lifecycleName.Text,_lifecycleExpectedName,StringComparison.Ordinal);
        SetStatus(result.Error switch{"character_online"=>"这位侠客仍在线，请先退出江湖再操作","character_name_mismatch"=>"角色名不一致，请准确输入完整名称","character_limit"=>"活动角色名额已满，请先封存另一位离线侠客","character_archived"=>"这位侠客已经封存","not_owner"=>"无法操作其他账号的侠客",_=>"角色操作未完成："+result.Error},true);return true;
    }
}
