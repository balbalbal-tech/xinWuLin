namespace Jianxia2.Client.UI;

// Local owner of historical task facts, NOT a player-life counter or an execution capability.
public sealed record NewQuest1202ProgressOwner(long ConnectionGeneration,string Mode,uint MapId,long MapEpoch,string CombatInstanceId);
public sealed record NewQuest1202ProgressRecord(NewQuest1202ProgressOwner Owner,long StoreRevision,string AggregateSha256,NewQuest1202ViewPhase Phase,int Count);
public sealed class NewQuest1202ConfirmedProgress
{
 NewQuest1202ProgressOwner? owner;
 public NewQuest1202ProgressRecord? Current{get;private set;}
 public void Observe(NewQuest1202ProgressOwner? current)
 {if(owner!=current){owner=current;Current=null;}}
 // Call only after the existing exact Project/ValidateProgress admitted this packet.
 // No packet is admitted by rendering, a new Inspect, death or revival.
 public bool RecordAdmitted(NewQuest1202ProgressOwner expected,long revision,string aggregate,NewQuest1202ViewPhase phase,int count)
 {
  if(owner!=expected||expected.ConnectionGeneration<1||expected.MapId!=1||expected.MapEpoch<1||string.IsNullOrEmpty(expected.CombatInstanceId)||
   revision<0||aggregate.Length!=64||!aggregate.All(char.IsAsciiHexDigit)||!Enum.IsDefined(phase)||count is <0 or >3||
   (phase==NewQuest1202ViewPhase.NotAccepted?count!=0:phase==NewQuest1202ViewPhase.Active?count>=3:count!=3))return false;
  var next=new NewQuest1202ProgressRecord(expected,revision,aggregate,phase,count);
  if(Current is{} previous&&(revision<previous.StoreRevision||count<previous.Count||(int)phase<(int)previous.Phase||
   revision==previous.StoreRevision&&next!=previous))return false;
  Current=next;return true;
 }
 public void Clear(){owner=null;Current=null;}
 public static string Describe(NewQuest1202ProgressRecord record)
 {
  string phase=record.Phase switch{NewQuest1202ViewPhase.Active=>"已接取",NewQuest1202ViewPhase.Ready=>"上次确认已就绪",NewQuest1202ViewPhase.Completed=>"已确认完成",_=>"尚未接取"};
  return $"任务1202 · 上次服务端确认累计进度\n{phase} · 累计击杀 {record.Count}/3\n存档版本 {record.StoreRevision}；非实时或本生命击杀数。\n仅记录，不判断当前提交资格或奖励；请向原NPC核验。";
 }
}
