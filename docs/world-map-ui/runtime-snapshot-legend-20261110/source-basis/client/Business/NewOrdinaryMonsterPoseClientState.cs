using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Scope and receive owner are independent from the immutable source spawn catalog.
public sealed record NewOrdinaryMonsterPoseOwner(object Transport,int LocalGeneration,int ReceiveGeneration,
 string CharacterId,long ConnectionGeneration,uint MapId,uint RuntimeMapId,long MapEpoch,string InstanceId);
public sealed class NewOrdinaryMonsterPoseClientState
{
 public const double MovingLeaseMilliseconds=1000;
 private sealed record Entry(NewOrdinaryMonsterPoseRow Row,double ReceivedAt);
 private NewOrdinaryMonsterPoseOwner? owner;
 private HashSet<uint> ids=[];
 private Dictionary<uint,NewConfiguredAll31HealthRow> health=[];
 private Dictionary<uint,Entry> poses=[];
 private long healthRevision=-1,poseHealthRevision=-1,worldRevision;
 private string healthCheckpoint="",poseHealthCheckpoint="";
 private double clockHigh=-1;
 private NewOrdinaryMonsterPosePage? first;
 private readonly List<NewOrdinaryMonsterPoseRow> pending=[];
 private int nextPage;
 public long PoseRevision{get;private set;}
 public bool HasPublished{get;private set;}
 public bool WaitingForFull{get;private set;}=true;
 public IReadOnlyList<NewOrdinaryMonsterPoseRow> Published=>poses.Values.Select(e=>e.Row).ToArray();
 public void Bind(NewOrdinaryMonsterPoseOwner next,IEnumerable<uint> expected)
 {
  Clear();ids=expected.ToHashSet();
  if(next.Transport is null||next.LocalGeneration<1||next.ReceiveGeneration<1||next.ConnectionGeneration<1||
   next.MapId is 0 or >65535||next.RuntimeMapId!=1_000_000+next.MapId||next.MapEpoch<1||string.IsNullOrWhiteSpace(next.CharacterId)||next.CharacterId.Length>128||
   !Hex(next.InstanceId,32)||ids.Count>960||ids.Contains(0))throw new InvalidDataException("ordinary_pose_owner");
  owner=next;
 }
 public void Clear()
 {owner=null;ids.Clear();health.Clear();poses.Clear();healthRevision=poseHealthRevision=-1;healthCheckpoint=poseHealthCheckpoint="";worldRevision=PoseRevision=0;HasPublished=false;WaitingForFull=true;clockHigh=-1;RetirePending();}
 private void RetirePending(){first=null;pending.Clear();nextPage=0;}
 public static bool SameOwner(NewOrdinaryMonsterPoseOwner? a,NewOrdinaryMonsterPoseOwner? b)=>a is not null&&b is not null&&
  ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&
  a.CharacterId==b.CharacterId&&a.ConnectionGeneration==b.ConnectionGeneration&&a.MapId==b.MapId&&
  a.RuntimeMapId==b.RuntimeMapId&&a.MapEpoch==b.MapEpoch&&a.InstanceId==b.InstanceId;
 private static bool Hex(string? value,int length)=>value?.Length==length&&value.All(c=>c is >='0' and <='9' or >='a' and <='f');
 private bool Clock(double now){if(!double.IsFinite(now)||now<0||now<clockHigh){WaitingForFull=true;RetirePending();return false;}clockHigh=now;return true;}
 public bool ObserveHealth(NewOrdinaryMonsterPoseOwner current,long world,long revision,string checkpoint,
  IReadOnlyCollection<NewConfiguredAll31HealthRow> rows)
 {
  if(!SameOwner(owner,current)||world<1||world<worldRevision||revision<0||revision<healthRevision||rows.Count!=ids.Count||
   rows.Select(r=>r.EntityId).Distinct().Count()!=ids.Count||rows.Any(r=>r is null||!ids.Contains(r.EntityId)||r.Generation is <1 or >int.MaxValue||
    r.LifeId!=$"{current.InstanceId}:{r.EntityId}:{r.Generation}"||r.TargetRevision<1||r.Hp<0||r.Hp>r.MaxHp||r.MaxHp!=100)||!Hex(checkpoint,64))return false;
  if(revision==healthRevision&&healthCheckpoint.Length>0&&checkpoint!=healthCheckpoint)return false;
  foreach(var row in rows)if(health.TryGetValue(row.EntityId,out var old)&&
   (row.Generation<old.Generation||row.TargetRevision<old.TargetRevision||row.Generation==old.Generation&&
    (row.Hp>old.Hp||row.TargetRevision==old.TargetRevision&&row!=old)||revision==healthRevision&&row!=old))return false;
  bool changed=revision!=healthRevision||checkpoint!=healthCheckpoint;
  health=rows.ToDictionary(r=>r.EntityId);healthRevision=revision;healthCheckpoint=checkpoint;worldRevision=world;
  if(changed){WaitingForFull=true;RetirePending();}
  // Do not discard old visual owner tracking here: a health-first update must still stop old run.
  return true;
 }
 private bool RowMatches(NewOrdinaryMonsterPoseRow row)=>health.TryGetValue(row.EntityId,out var hp)&&
  row.Generation==hp.Generation&&row.LifeId==hp.LifeId&&row.TargetRevision==hp.TargetRevision&&
  double.IsFinite(row.X)&&double.IsFinite(row.Y)&&double.IsFinite(row.Z)&&double.IsFinite(row.Heading)&&
  Math.Abs(row.X)<=1_000_000&&Math.Abs(row.Y)<=1_000_000&&Math.Abs(row.Z)<=1_000_000&&(!row.Moving||hp.Hp>0);
 private static bool SameFrame(NewOrdinaryMonsterPosePage a,NewOrdinaryMonsterPosePage b)=>
  a.Version==b.Version&&a.Mode==b.Mode&&a.CharacterId==b.CharacterId&&a.ConnectionGeneration==b.ConnectionGeneration&&
  a.MapId==b.MapId&&a.RuntimeMapId==b.RuntimeMapId&&a.MapEpoch==b.MapEpoch&&a.WorldRevision==b.WorldRevision&&
  a.InstanceId==b.InstanceId&&a.CombatRevision==b.CombatRevision&&a.Checkpoint==b.Checkpoint&&
  a.PoseRevision==b.PoseRevision&&a.BasePoseRevision==b.BasePoseRevision&&a.Full==b.Full&&a.Pages==b.Pages&&a.Total==b.Total;
 public IReadOnlyList<NewOrdinaryMonsterPoseRow>? Accept(NewOrdinaryMonsterPoseOwner current,long currentWorld,
  NewOrdinaryMonsterPosePage page,double now)
 {
  try{NewConfiguredOrdinaryPoseProtocol.Validate(page);}catch(InvalidDataException){return null;}
  if(!SameOwner(owner,current)||!Clock(now)||page.Version!=1||page.Mode!=NewConfiguredOrdinaryPoseProtocol.Mode||
   page.CharacterId!=current.CharacterId||page.ConnectionGeneration!=current.ConnectionGeneration||page.MapId!=current.MapId||
   page.RuntimeMapId!=current.RuntimeMapId||page.MapEpoch!=current.MapEpoch||page.InstanceId!=current.InstanceId||
   page.WorldRevision<worldRevision||page.WorldRevision>currentWorld||page.CombatRevision!=healthRevision||page.Checkpoint!=healthCheckpoint||
   page.PoseRevision<1||page.PoseRevision<PoseRevision||page.Total!=ids.Count||page.Rows is null||page.Rows.Length>32||
   page.Pages is <1 or >30||page.Page<0||page.Page>=page.Pages||page.Rows.Any(r=>r is null||!RowMatches(r))||
   page.Rows.Select(r=>r.EntityId).Distinct().Count()!=page.Rows.Length)return null;
  if(page.Full)
  {
   if(page.BasePoseRevision!=0||page.Pages!=Math.Max(1,(page.Total+31)/32)||page.Rows.Length!=Math.Min(32,page.Total-page.Page*32))return null;
   if(HasPublished&&page.PoseRevision==PoseRevision&&page.CombatRevision==poseHealthRevision&&page.Checkpoint==poseHealthCheckpoint)return null; // duplicate cannot renew a moving lease
   if(page.Page==0){RetirePending();first=page;WaitingForFull=true;}
   if(first is null||page.Page!=nextPage||!SameFrame(first,page)){RetirePending();WaitingForFull=true;return null;}
   pending.AddRange(page.Rows);nextPage++;
   if(nextPage!=page.Pages)return null;
   if(pending.Count!=ids.Count||pending.Select(r=>r.EntityId).Distinct().Count()!=ids.Count){RetirePending();return null;}
   poses=pending.ToDictionary(r=>r.EntityId,r=>new Entry(r,now));
  }
  else
  {
   if(WaitingForFull||!HasPublished||page.BasePoseRevision!=PoseRevision||page.PoseRevision<=PoseRevision||
    page.Page!=0||page.Pages!=1||page.Rows.Length<1||poseHealthRevision!=healthRevision||poseHealthCheckpoint!=healthCheckpoint)
   {WaitingForFull=true;RetirePending();return null;}
   var updated=new Dictionary<uint,Entry>(poses);foreach(var row in page.Rows)updated[row.EntityId]=new(row,now);poses=updated;
  }
  PoseRevision=page.PoseRevision;poseHealthRevision=healthRevision;poseHealthCheckpoint=healthCheckpoint;worldRevision=page.WorldRevision;
  HasPublished=true;WaitingForFull=false;RetirePending();return page.Full?Published:page.Rows;
 }
 public bool TryPose(NewOrdinaryMonsterPoseOwner current,uint entity,long life,long revision,double now,
  out NewOrdinaryMonsterPoseRow? row,out long poseRevision)
 {
  row=null;poseRevision=0;
  if(!SameOwner(owner,current)||!Clock(now)||!HasPublished||WaitingForFull||first is not null||
   poseHealthRevision!=healthRevision||poseHealthCheckpoint!=healthCheckpoint||!poses.TryGetValue(entity,out var entry)||
   entry.Row.Generation!=life||entry.Row.TargetRevision!=revision||!RowMatches(entry.Row)||
   !health.TryGetValue(entity,out var hp)||hp.Hp<=0||entry.Row.Moving&&now-entry.ReceivedAt>=MovingLeaseMilliseconds)return false;
  row=entry.Row;poseRevision=PoseRevision;return true;
 }
}
