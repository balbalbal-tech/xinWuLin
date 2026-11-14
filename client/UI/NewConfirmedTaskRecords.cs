namespace Jianxia2.Client.UI;

// Readonly facts emitted only after each existing typed validator succeeds.
// RevisionDomain/SourceOwner are local identity fences, never execution authority.
public sealed record NewConfirmedTaskRecord(uint QuestId,string SourceOwner,string RevisionDomain,long Revision,string Hash,string Phase,int Progress,int TargetCount,string Title,string Boundary);
public sealed class NewConfirmedTaskRecords
{
 readonly Dictionary<uint,NewConfirmedTaskRecord> rows=new();
 readonly Dictionary<uint,string> expectedSources=new();
 object? owner;
 public uint? Selected{get;private set;}
 public IReadOnlyList<NewConfirmedTaskRecord> Rows=>rows.Values.OrderBy(x=>x.QuestId).ToArray();
 public NewConfirmedTaskRecord? Current=>Selected is{} id?rows.GetValueOrDefault(id):null;
 public void Observe(object? current)
 {if(!Equals(owner,current)){owner=current;rows.Clear();expectedSources.Clear();Selected=null;}}
 public bool Admit(object expected,NewConfirmedTaskRecord value)
 {
  if(owner is null||!Equals(owner,expected)||!expectedSources.TryGetValue(value.QuestId,out var source)||source!=value.SourceOwner||value.QuestId is not(1201 or 1202 or 1203)||value.Revision<0||
   string.IsNullOrEmpty(value.SourceOwner)||value.Hash.Length!=64||!value.Hash.All(char.IsAsciiHexDigit)||
   value.RevisionDomain!=(value.QuestId==1201?"QuestRevision/Checkpoint":"StoreRevision/Aggregate")||
   value.TargetCount!=(value.QuestId==1202?3:1)||value.Progress<0||value.Progress>value.TargetCount||Rank(value.Phase)<0||
   (value.Phase=="NotAccepted"?value.Progress!=0:value.Phase is "Ready" or "Completed"?value.Progress!=value.TargetCount:false))return false;
  if(rows.TryGetValue(value.QuestId,out var prior)&&
   (prior.RevisionDomain!=value.RevisionDomain||value.Revision<prior.Revision||
    value.Progress<prior.Progress||Rank(value.Phase)<Rank(prior.Phase)||value.Revision==prior.Revision&&value!=prior))return false;
  rows[value.QuestId]=value;Selected??=value.QuestId;return true;
 }
 // Only the Main observer calls this with the typed client's CURRENT owner.
 // An incoming fact cannot change this expectation or evict another owner's row.
 public void ObserveSource(uint quest,string? source)
 {if(expectedSources.GetValueOrDefault(quest)==source)return;Retire(quest);if(source is null)expectedSources.Remove(quest);else expectedSources[quest]=source;}
 public void Retire(uint quest){rows.Remove(quest);if(Selected==quest)Selected=rows.Count==0?null:rows.Keys.Min();}
 public void Select(uint quest){if(rows.ContainsKey(quest))Selected=quest;}
 static int Rank(string phase)=>phase switch{"NotAccepted"=>0,"Active"=>1,"Ready"=>2,"Completed"=>3,_=>-1};
 public static string Describe(NewConfirmedTaskRecord value)=>$"任务 {value.QuestId} · {value.Title}\n上次服务端确认：{value.Phase} · 记录进度 {value.Progress}/{value.TargetCount}\n{value.RevisionDomain}：{value.Revision}\n{value.Boundary}\n仅历史记录，非实时资格或奖励凭证；不会导航、接取、确认对白或提交。各任务版本域独立，不比较大小。";
}
