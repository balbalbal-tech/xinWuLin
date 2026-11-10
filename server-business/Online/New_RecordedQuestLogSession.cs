using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Input comes only from the already recovered ordinary Store. This observer never
// binds/restores a quest engine, credits deaths, observes a guide visit or writes.
public static class NewRecordedQuestLogProjection
{
 public static NewRecordedQuestLogRow[] Read(CombatQuestSnapshot snapshot,G.Deployment deployment)
 {
  if(!deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}))throw Bad();
  var state=snapshot.GenericRoot?.Transaction.After;
  if(state is null||state.World is null||state.CharacterId!=snapshot.CharacterId||state.World.CharacterId!=snapshot.CharacterId||state.DeploymentSha256!=deployment.Sha256||state.Quests.IsDefault||state.Deaths.IsDefault||state.Rewards.IsDefault||state.GuideVisits.IsDefault||state.Quests.Length>6||state.Rewards.Length>6||state.GuideVisits.Length>2||state.Quests.Any(q=>q is null)||state.Rewards.Any(r=>r is null)||state.GuideVisits.Any(v=>v is null))throw Bad();
  if(state.Quests.Select(q=>q.QuestId).Distinct().Count()!=state.Quests.Length||state.Quests.Select(q=>q.InstanceId).Distinct().Count()!=state.Quests.Length||state.Quests.Any(q=>!deployment.QuestIds.Contains(q.QuestId)))throw Bad();
  // A receipt or visit without its actual recorded quest is not an empty log.
  if(state.Rewards.Any(r=>!state.Quests.Any(q=>q.QuestId==r.QuestId&&q.InstanceId==r.InstanceId))||state.GuideVisits.Any(v=>v.QuestId is not(1206 or 1209)||!state.Quests.Any(q=>q.QuestId==v.QuestId&&q.InstanceId==v.InstanceId)))throw Bad();
  var rows=new List<NewRecordedQuestLogRow>();
  foreach(var q in state.Quests.OrderBy(q=>q.QuestId))
  {
   var d=deployment.Get(q.QuestId);string primitive=q.QuestId switch{1204 or 1207=>"Talk",1205 or 1208=>"Kill",1206 or 1209=>"Guide",_=>throw Bad()};int target=primitive=="Kill"?3:1;
   if(d.Primitive!=primitive||d.TargetCount!=target||d.Experience<0||q.SourceSha256!=d.SourceSha256||q.InstanceId is not{Length:32}||!q.InstanceId.All(char.IsAsciiHexDigit)||q.AcceptedDeathFloor<0)throw Bad();
   var rewards=state.Rewards.Where(r=>r.QuestId==q.QuestId||r.InstanceId==q.InstanceId).ToArray();
   if(q.QuestId is 1206 or 1209)
   {
    if(d.Guide is null||d.Experience!=650)throw Bad();
    var visits=state.GuideVisits.Where(v=>v.QuestId==q.QuestId||v.InstanceId==q.InstanceId).ToArray();
    if(q.Phase==G.QuestPhase.Active){if(visits.Length!=0)throw Bad();}
    else
    {
     if(visits.Length!=1)throw Bad();var v=visits[0];var at=v.Observation;
     if(v.QuestId!=q.QuestId||v.InstanceId!=q.InstanceId||v.QuestSourceIdentity!=d.SourceSha256||v.Target!=d.Guide||at is null||at.World is null||at.World.CharacterId!=state.CharacterId||at.World.MapId!=d.Guide.MapId||at.StoreRevision<0||!NewRecordedQuestLogProtocol.Hex(at.AggregateSha256)||!double.IsFinite(at.X)||!double.IsFinite(at.Y)||!double.IsFinite(at.Z))throw Bad();
     if(v.ReceiptId!=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=state.DeploymentSha256,Completion=v with{ReceiptId=""}}))throw Bad();
    }
   }
   string category;bool receipt=false;string reason="NEW已记录任务事实；不表示当前NPC可操作，不授予接取、执行或提交权限。";
   if(q.Phase==G.QuestPhase.Active&&q.Progress>=0&&q.Progress<target&&rewards.Length==0)category="Accepted";
   else if(q.Phase==G.QuestPhase.Ready&&q.Progress==target&&rewards.Length==0)category="AwaitingSubmit";
   else if(q.Phase==G.QuestPhase.Completed&&q.Progress==target&&rewards.Length==1)
   {
    var r=rewards[0];string expected=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",state.CharacterId,d.Id,q.InstanceId,d.SourceSha256,d.Experience,Deployment=state.DeploymentSha256});
    if(r.QuestId!=q.QuestId||r.InstanceId!=q.InstanceId||r.SourceSha256!=d.SourceSha256||r.Experience!=d.Experience||r.ReceiptId!=expected)throw Bad();category="Completed";receipt=true;reason+=$" 本次已核奖励经验：{r.Experience}。";
   }
   else throw Bad();
   rows.Add(new(q.QuestId,primitive,category,q.Progress,target,d.SourceSha256,receipt,reason));
  }
  if(rows.Any(r=>!NewRecordedQuestLogProtocol.RowShape(r)))throw Bad();return rows.ToArray();
 }
 private static InvalidDataException Bad()=>new("recorded_quest_log_unsupported_or_unknown");
}
public sealed class NewRecordedQuestLogSession
{
 private readonly object gate;private readonly ICombatQuestAggregate store;private readonly G.Deployment deployment;
 private readonly string character;private readonly long connection;private readonly Func<NewConfiguredWorldPosition> position;private readonly Func<bool> active;private long sequence;
 public NewRecordedQuestLogSession(object gate,ICombatQuestAggregate store,G.Deployment deployment,string character,long connection,Func<NewConfiguredWorldPosition> position,Func<bool> active)
 {(this.gate,this.store,this.deployment,this.character,this.connection,this.position,this.active)=(gate,store,deployment,character,connection,position,active);}
 public NewRecordedQuestLogReply Read(NewRecordedQuestLogRequest request)
 {
  lock(gate)
  {
   if(!NewRecordedQuestLogProtocol.RequestShape(request)||request.RequestId<=sequence)throw new InvalidDataException("recorded_quest_log_shape_or_replay");
   var p=position();var s=store.Read();var life=s.PlayerLife;var o=request.Owner;
   // Wrong owner does not advance this owner's sequence watermark.
   if(!active()||store.IsFaulted||life is null||life.Hp<=0||s.CharacterId!=character||s.ConnectionGeneration!=connection||o.CharacterId!=character||o.ConnectionGeneration!=connection||o.MapId!=p.ClientMapId||o.MapEpoch!=p.MapEpoch||o.WorldRevision>p.Revision||o.LifeSequence!=life.LifeSequence||s.Position.MapId!=p.ClientMapId||s.Position.MapEpoch!=p.MapEpoch)throw new InvalidDataException("recorded_quest_log_scope");
   sequence=request.RequestId;
   NewRecordedQuestLogRow[] rows;
   try{rows=NewRecordedQuestLogProjection.Read(s,deployment);}catch(InvalidDataException){return new(1,NewRecordedQuestLogProtocol.Mode,request.RequestId,request.ViewGeneration,false,"unsupported_or_unknown",null,[]);}
   if(!active()||position()!=p||store.Read().AggregateSha256!=s.AggregateSha256)throw new InvalidDataException("recorded_quest_log_changed_during_read");
   var owner=new NewRecordedQuestLogOwner(character,connection,p.ClientMapId,p.MapEpoch,p.Revision,life.LifeSequence);
   return new(1,NewRecordedQuestLogProtocol.Mode,request.RequestId,request.ViewGeneration,true,"observed-recorded-quests",new(owner,s.StoreRevision,s.AggregateSha256,deployment.Sha256),rows);
  }
 }
}
