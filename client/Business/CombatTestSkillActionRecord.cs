namespace Jianxia2.Client.Business;

// Display-only single action. It owns no request, cast permission, retry or cancel authority.
internal sealed class CombatTestSkillActionRecord
{
 internal sealed record Entry(long Token,string Owner,int SkillId,int Level,string Name,long TargetId,int TargetLife,string Phase,string Detail,string RequestId="",string OperationId="");
 private long next;private string? owner;
 internal Entry? Current {get;private set;}
 internal void ObserveOwner(string? value){if(owner==value)return;owner=value;Current=null;}
 internal long Begin(string? value,int skill,int level,string name,long target,int life)
 {
  ObserveOwner(value);if(value is null||skill<1||level<1||next==long.MaxValue)return 0;
  long token=++next;Current=new(token,value,skill,level,name,target,life,"local","正在核对本次技能条件，尚未发出施放");return token;
 }
 internal bool Local(string? value,long token,string phase,string detail)
 {
  if(!Owns(value,token)||Current!.RequestId.Length!=0||phase is not("local" or "approaching" or "not-sent"))return false;
  Current=Current with{Phase=phase,Detail=detail};return true;
 }
 internal bool Queue(string? value,long token,string request,string operation,int skill,int level,long target,int life)
 {
  if(!Owns(value,token)||Current!.RequestId.Length!=0||Current.Phase=="not-sent"||request.Length==0||operation.Length==0||
   Current.SkillId!=skill||Current.Level!=level||Current.TargetId!=target||Current.TargetLife!=life)return false;
  Current=Current with{RequestId=request,OperationId=operation,Phase="waiting",Detail="已交给现有发送队列；写入及服务器结果尚未确认，不自动重试"};return true;
 }
 internal bool Confirm(string? value,string request,string operation,bool accepted,bool saved,string detail)
 {
  if(Current is not{} e||value!=owner||e.Owner!=value||e.Phase!="waiting"||e.RequestId!=request||e.OperationId!=operation)return false;
  Current=e with{Phase=accepted&&saved?"confirmed":accepted?"unconfirmed":"rejected",Detail=accepted&&saved?"服务器已确认并保存；不代表命中或伤害":accepted?"结果未确认；不自动重试":"服务器拒绝："+detail};return true;
 }
 internal bool Unknown(string? value,string request)
 {
  if(Current is not{} e||value!=owner||e.Owner!=value||e.Phase!="waiting"||e.RequestId!=request)return false;
  Current=e with{Phase="unconfirmed",Detail="写入或服务器结果未确认；不宣称取消，不自动重试"};return true;
 }
 private bool Owns(string? value,long token)=>token>0&&value is not null&&value==owner&&Current is{} e&&e.Token==token&&e.Owner==value;
 internal string? Text=>Current is{} e?$"本次技能：{e.Name} {e.Level}级 · "+(e.TargetId>0?$"目标#{e.TargetId}/生命{e.TargetLife} · ":"")+e.Detail:null;
}
