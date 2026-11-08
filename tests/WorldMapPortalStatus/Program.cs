using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception("FAIL "+name);Console.WriteLine($"PASS {++checks}: {name}");}
string unknown=NewConfiguredPortalFeedback.WorldMapAvailability(false,false,"只读资料；当前地图尚未接入此传送点");
Check(unknown.Contains("待核验")&&unknown.Contains("是否可通行仍未知"),"unknown source evidence clearly labelled");
Check(!unknown.Contains("当前不可用")&&!unknown.Contains("导航未通过"),"unknown does not invent a verified rejection");
Check(NewConfiguredPortalFeedback.WorldMapAvailability(true,false,"")==unknown,"inconsistent flags still fail closed in presentation");
foreach(string code in new[]{"target_not_navigable","source_not_navigable","target_map_unknown","source_map_unknown","source_instance_type_unsupported","target_instance_type_unsupported","","custom-code"})
{
 Check(NewConfiguredPortalFeedback.WorldMapAvailability(false,true,code)==NewConfiguredPortalFeedback.Blocked(code),"known rejection retained: "+(code.Length==0?"<empty>":code));
 Check(NewConfiguredPortalFeedback.WorldMapAvailability(true,true,code)=="","available row has no false warning: "+(code.Length==0?"<empty>":code));
 Check(NewConfiguredPortalFeedback.WorldMapActionHint(false,code,true,true,null)==NewConfiguredPortalFeedback.Blocked(code)+"\n诊断码："+code,"legacy five-argument feedback unchanged: "+(code.Length==0?"<empty>":code));
}
string remote=NewConfiguredPortalFeedback.WorldMapActionHint(false,"source-note",true,false,null,false);
Check(remote.StartsWith(unknown)&&remote.Contains("需先到达来源地图核验"),"remote unknown explains next step");
Check(remote.Contains("不能跨图寻路或远程传送")&&!remote.Contains("诊断码"),"source note not misrepresented as server error");
string current=NewConfiguredPortalFeedback.WorldMapActionHint(false,"source-note",true,true,null,false);
Check(current.Contains("请核对本图实际入口")&&current.Contains("不能发起传送"),"current unknown remains unavailable for actions");
string restricted=NewConfiguredPortalFeedback.WorldMapActionHint(false,"",false,false,"实验范围限制",false);
Check(restricted.StartsWith(unknown)&&restricted.Contains("当前范围未开放")&&restricted.Contains("实验范围限制"),"scope restriction retained with unknown status");
Check(!NewConfiguredPortalFeedback.WorldMapActionHint(false,"",false,false,"   ",false).EndsWith("\n"),"empty scope reason not appended");
Check(NewConfiguredPortalFeedback.WorldMapActionHint(true,"",true,true,null).StartsWith("请求步行"),"known current available action hint retained");
Check(NewConfiguredPortalFeedback.WorldMapActionHint(true,"",true,false,null).StartsWith("需先到达此图"),"known remote cannot remotely travel");
Check(NewConfiguredPortalFeedback.WorldMapActionHint(true,"",false,true,"scope").Contains("scope"),"known scope restriction retained");
var first=new WorldMapCatalogPortal("first",1,101,"当前入口",0,0,2);
var future=new WorldMapCatalogPortal("future",2,102,"来源入口",0,0,3,Available:false){AvailabilityKnown=false};
var catalog=new WorldMapCatalog("fixture",[new(1,"当前"),new(2,"来源"),new(3,"目标")],[first,future],[]);
var state=new WorldMapWindowState();state.SetCatalog(catalog);state.SetLocation(1,0,0,9);state.Open();long gen=state.ViewGeneration;
Check(catalog.PreviewPortalRoute(1,3)!.Count==2,"unverified future link remains read-only route-planning evidence");
Check(state.RequestPortal(future.Key,2,102,gen) is null,"unknown remote cannot become portal action");
state.SetLocation(2,0,0,10);state.Open();
Check(state.RequestPortal(future.Key,2,102,state.ViewGeneration) is null,"arriving does not promote unknown catalog row to available");
Check(catalog.PreviewPortalRoute(2,3) is null,"unknown first hop cannot seed route");
Check(!NewConfiguredPortalFeedback.Read(true,false,"source_not_navigable",false,false,false).CanConfirm,"existing unavailable scene feedback cannot confirm");
Console.WriteLine($"PASS TOTAL {checks} WORLD_MAP_PORTAL_STATUS");
