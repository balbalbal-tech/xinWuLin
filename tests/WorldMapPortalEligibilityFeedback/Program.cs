using Jianxia2.Client.Business.ConfiguredWorld;
int count=0;
void Check(bool value,string label){if(!value)throw new Exception(label);Console.WriteLine($"PASS {++count}: {label}");}
const string code="original_travel_eligibility_unverified";
string blocked=NewConfiguredPortalFeedback.Blocked(code);
Check(blocked.Contains("原版传送资格尚未恢复",StringComparison.Ordinal),"reason identifies missing original eligibility");
Check(blocked.Contains("保持关闭",StringComparison.Ordinal),"reason explicitly retains closure");
Check(blocked.Contains("不能仅凭地图或导航资料通行",StringComparison.Ordinal),"map and navigation do not imply admission");
foreach(bool scope in new[]{false,true})foreach(bool current in new[]{false,true})
{
 string hint=NewConfiguredPortalFeedback.WorldMapActionHint(false,code,scope,current,"fixture scope restriction");
 Check(hint==blocked+"\n诊断码："+code,$"known rejection remains primary for scope={scope}, current={current}");
}
foreach(bool selected in new[]{false,true})foreach(bool multiple in new[]{false,true})
{
 var view=NewConfiguredPortalFeedback.Read(true,false,code,selected,false,multiple);
 Check(view.Text=="[不可通行] 原版传送资格待恢复；入口保持关闭"&&!view.CanConfirm,$"carrier remains disabled for selected={selected}, multiple={multiple}");
}
Check(NewConfiguredPortalFeedback.Read(false,false,code,false,false,false).Text=="","retired scope stays invisible");
Check(NewConfiguredPortalFeedback.Read(true,false,code,true,true,false).Text=="[已请求] 等待服务器切图","in-flight ownership status still takes precedence");
var group=NewConfiguredPortalFeedback.ReadGroup(true,new[]{new NewConfiguredPortalFeedbackOption("p",false,code)},null,false);
Check(!group.CanConfirm&&group.Text.Contains("资格待恢复",StringComparison.Ordinal),"single carrier group explains eligibility without enabling action");
Check(NewConfiguredPortalFeedback.Blocked("target_not_navigable")=="目标地图或到达坐标未通过当前导航检查（不代表原版资源不存在）","existing navigation reason unchanged");
Check(NewConfiguredPortalFeedback.Blocked("future_code")=="当前不可用：future_code","unknown diagnostic fallback unchanged");
Check(NewConfiguredPortalFeedback.Blocked("")=="当前不可用：服务端未提供原因","empty diagnostic unchanged");
Check(NewConfiguredPortalFeedback.Read(true,true,"",false,false,false).CanConfirm,"existing available state unchanged");
Check(NewConfiguredPortalFeedback.RejectedAction(code)=="操作未完成："+code,"availability code not reclassified as an action reply");
Console.WriteLine($"PASS TOTAL {count}; pure production feedback only; no Client, Godot or Host acceptance");
