namespace XinWuLin.GenericNewQuest;
// Independent source-pinned admission only. Not an extension of the six-task
// live profile: Host binding, root recovery and save schemas remain unchanged.
public static class ReviewedGuide1267Admission
{
 public const string Version="NEW-guide1267-1269-admission-only-v1-20261108";
 public const string RegistryIdentity="d226981f9b5a5912cae6f5bb69bec307efd666b0c6dd5b8fa23ab0c89fec2eb0";
 public static void Require(Deployment deployment)
 {
  if(deployment.PolicyVersion!=Version || !deployment.QuestIds.SequenceEqual(new uint[]{1267,1268,1269}))throw new InvalidDataException("guide1267_exact_source_set");
  foreach(uint id in deployment.QuestIds)RequireDefinition(deployment.Get(id));
 }
 private static void RequireDefinition(QuestDefinition q)
 {
  string source; NpcIdentity publisher,verifier; GuideSourceTarget target;
  switch(q.Id)
  {
   case 1267:
    source="fdfb2c78a846354bbdf861c707a8f31dc6659194207a1c34eb239a7a67765dbc";
    publisher=new NpcIdentity(100013548,13548,1067,1,"67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94"); verifier=new NpcIdentity(100013547,13547,1068,1,"c269a926463ac52f659fdd710625e6402b5d10f189300bb7a543db8df43e8284");
    target=new GuideSourceTarget(8,1,1,"ec2172ca93ddc9c5c0d9174ca304d2c5303996323cc9c4cb1f84460240eb3227",-30.892200469970703,0.0,10.029999732971191);
    break;
   case 1268:
    source="48e363c21265af49ed7c797c48fe83091fe59ab2318b422f3777ecb5354f52a2";
    publisher=new NpcIdentity(100013547,13547,1068,1,"c269a926463ac52f659fdd710625e6402b5d10f189300bb7a543db8df43e8284"); verifier=new NpcIdentity(100013546,13546,1069,1,"a1b0503f9c4f95291e0d58ebb2bfda9ea63dffe9005e0c71d0df035e125d8925");
    target=new GuideSourceTarget(7,1,1,"4235a6eec9f93395bd01517a2574bf1fa8972e998cf4e332fdad298aecefec55",-6.313529968261719,0.0,-2.513279914855957);
    break;
   case 1269:
    source="7801dcc90b69524f26ff89202d8bbba8129b53f266af3ec27e405ea4c5b7fe55";
    publisher=new NpcIdentity(100013546,13546,1069,1,"a1b0503f9c4f95291e0d58ebb2bfda9ea63dffe9005e0c71d0df035e125d8925"); verifier=new NpcIdentity(100013545,13545,1071,1,"b6474f12c88cb27926f1c82ac8a662d9c0e99151a4d33b6d0227f8326cb7ea84");
    target=new GuideSourceTarget(6,1,1,"6c47c10382f1d054e245611ad22d77bbf09306ae55a67af5713a843f1f529e8a",4.619999885559082,0.0,17.3700008392334);
    break;
   default: throw new InvalidDataException("guide1267_unreviewed_id");
  }
  uint[] prerequisites=q.Id==1267?[]:[q.Id-1];
  if(q.SourceSha256!=source || q.Primitive!="Guide" || q.TargetCount!=1 || q.Experience!=650 || q.MinLevel!=3 || q.MaxLevel!=0 || q.CareerMask!=0 || q.Sect!=0 || q.Gender!=0 || q.Camp!=0 || !q.Prerequisites.SequenceEqual(prerequisites) || !q.Publishers.SequenceEqual(new[]{publisher}) || !q.Verifiers.SequenceEqual(new[]{verifier}) || !q.TalkTargets.IsEmpty || !q.KillTargets.IsEmpty || q.Guide!=target)
   throw new InvalidDataException("guide1267_source_authority_mismatch");
 }
}
