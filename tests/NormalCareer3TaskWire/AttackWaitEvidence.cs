using Jianxia2.Shared.ConfiguredWorld;

// Test-only evidence gate. Committed records a resolved attack, including a miss.
// This never changes authoritative HP or advances a quest locally.
internal static class AttackWaitEvidence
{
 internal static bool Complete(NewConfiguredAll31Attack request,NewConfiguredAll31HealthRow before,
  NewConfiguredAll31AttackResult result,IReadOnlyList<NewConfiguredAll31HealthPage> health,
  IReadOnlyList<NewOrdinaryMonsterPosePage> poses)
 {
  if(request.Version!=1||request.RuntimePoseRevision is not >0||before.Hp<=0||request.EntityId!=before.EntityId||request.Generation!=before.Generation||request.TargetRevision!=before.TargetRevision||
   result.Version!=1||result.Code!="Committed"||result.RequestSequence!=request.RequestSequence||result.MapId!=request.MapId||result.MapEpoch!=request.MapEpoch||result.WorldRevision!=request.WorldRevision||result.SourceDamageOutcome is not("hit" or "miss"))return false;
  if(health.Count==0||poses.Count==0)return false;
  var h=health[0];var p=poses[0];
  if(h.Version!=1||h.Page!=0||h.Pages!=health.Count||h.Pages<1||h.Pages>NewConfiguredAll31CombatProtocol.MaximumPages||h.TotalRows<0||
   h.RuntimeMapId!=1_000_000+h.MapId||h.MapId!=result.MapId||h.MapEpoch!=result.MapEpoch||h.WorldRevision!=result.WorldRevision||h.CombatInstanceId!=result.CombatInstanceId||h.CombatRevision!=result.CombatRevision||h.Checkpoint!=result.Checkpoint)return false;
  for(int i=0;i<health.Count;i++)
  {
   var page=health[i];
   if(page.Page!=i||page.Pages!=h.Pages||page.Version!=h.Version||page.MapId!=h.MapId||page.RuntimeMapId!=h.RuntimeMapId||page.MapEpoch!=h.MapEpoch||page.WorldRevision!=h.WorldRevision||page.CombatInstanceId!=h.CombatInstanceId||page.CombatRevision!=h.CombatRevision||page.Checkpoint!=h.Checkpoint||page.RegistrySha256!=h.RegistrySha256||page.MapSubsetSha256!=h.MapSubsetSha256||page.SnapshotSha256!=h.SnapshotSha256||page.TotalRows!=h.TotalRows||page.Rows is null||page.Rows.Length!=Math.Min(NewConfiguredAll31CombatProtocol.RowsPerPage,h.TotalRows-i*NewConfiguredAll31CombatProtocol.RowsPerPage))return false;
  }
  var rows=health.SelectMany(x=>x.Rows).ToArray();
  if(rows.Length!=h.TotalRows||rows.Select(x=>x.EntityId).Distinct().Count()!=rows.Length||h.Pages!=Math.Max(1,(h.TotalRows+31)/32))return false;
  var snapshot=new NewConfiguredAll31HealthSnapshot(h.Version,h.MapId,h.RuntimeMapId,h.MapEpoch,h.WorldRevision,h.CombatInstanceId,h.CombatRevision,h.RegistrySha256,h.MapSubsetSha256,h.Checkpoint,rows);
  if(NewConfiguredAll31CombatProtocol.Hash(snapshot)!=h.SnapshotSha256)return false;
  if(p.PoseRevision<request.RuntimePoseRevision||!p.Full||p.Page!=0||p.Pages!=poses.Count||p.MapId!=result.MapId||p.MapEpoch!=result.MapEpoch||p.WorldRevision!=result.WorldRevision||p.InstanceId!=result.CombatInstanceId||p.CombatRevision!=result.CombatRevision||p.Checkpoint!=result.Checkpoint)return false;
  for(int i=0;i<poses.Count;i++)
  {
   var page=poses[i];
   try{NewConfiguredOrdinaryPoseProtocol.Validate(page);}catch(InvalidDataException){return false;}
   if(!page.Full||page.Page!=i||page.Pages!=p.Pages||page.MapId!=p.MapId||page.RuntimeMapId!=p.RuntimeMapId||page.MapEpoch!=p.MapEpoch||page.WorldRevision!=p.WorldRevision||page.InstanceId!=p.InstanceId||page.CombatRevision!=p.CombatRevision||page.Checkpoint!=p.Checkpoint||page.PoseRevision!=p.PoseRevision||page.Total!=p.Total||page.CharacterId!=p.CharacterId||page.ConnectionGeneration!=p.ConnectionGeneration)return false;
  }
  var poseRows=poses.SelectMany(x=>x.Rows).ToArray();
  if(poseRows.Length!=p.Total||poseRows.Select(x=>x.EntityId).Distinct().Count()!=poseRows.Length)return false;
  var after=rows.SingleOrDefault(x=>x.EntityId==before.EntityId);var pose=poseRows.SingleOrDefault(x=>x.EntityId==before.EntityId);
  if(after is null||pose is null||after.Generation!=before.Generation||after.LifeId!=before.LifeId||after.TargetRevision!=before.TargetRevision+1||after.MaxHp!=before.MaxHp||after.Hp<0||after.Hp>after.MaxHp||pose.Generation!=after.Generation||pose.LifeId!=after.LifeId||pose.TargetRevision!=after.TargetRevision)return false;
  return result.SourceDamageOutcome=="miss"?after.Hp==before.Hp:after.Hp<before.Hp;
 }
}
