namespace XinWuLin.GenericNewQuest;
// Server-core mirror of the independently pinned Shared reviewed-guide contract.
// A task ID alone grants nothing: exact policy, full six-task source set, guide
// source identities and role/prerequisite/source targets must all match.
public static class ReviewedGuideDeployment
{
 static InvalidDataException Bad()=>new("reviewed_guide_deployment_required");
 static readonly uint[] Five=[1204,1205,1206,1207,1208];
 static readonly uint[] Six=[1204,1205,1206,1207,1208,1209];
 public static void Require(Deployment d)
 {
  ArgumentNullException.ThrowIfNull(d);
  if(d.PolicyVersion==Policy.Guide1206Version)
  {
   // Preserve the historical five-task contract, never import1209 under it.
   if(!d.QuestIds.SequenceEqual(Five)||d.Get(1206).Primitive!="Guide"||d.Get(1206).Guide is null||d.Get(1206).Experience!=650)throw Bad();
   return;
  }
  if(d.PolicyVersion!=Policy.Guides1206And1209Version||!d.QuestIds.SequenceEqual(Six))throw Bad();
  foreach(uint id in Six)
  {
   var q=d.Get(id);var expected=id switch
   {
    1204=>("Talk","4e36767a93789c4d8ee8530bb8699b30223c6f67e74d1a50fac28a60e0359f35"),
    1205=>("Kill","0514b7a0a9155f6bfdf1f2b5e4a128556bc6e1c265d7a27e702e78cb00d333df"),
    1206=>("Guide","7188589c3923643a31c4b1eedae0aca9ee1d7b95a29c613fda63dd17b8568df2"),
    1207=>("Talk","2ea719e5a755cc1f1c5e858fd5b70cbab9cd94c6e0b11c892d9b8a522a98064c"),
    1208=>("Kill","b729a7cbdf28aa741a34073428ca08cc6b429dedd8b8bee99c138c52188412d4"),
    1209=>("Guide","d52ceef62f08534ed9461e85b65efb075a338b2b6ff79bdc10fe48a9bda3fced"),
    _=>throw Bad()
   };
   if(q.Primitive!=expected.Item1||q.SourceSha256!=expected.Item2)throw Bad();
  }
  RequireGuideDefinition(d.Get(1206));RequireGuideDefinition(d.Get(1209));
 }
 public static QuestDefinition RequireGuide(Deployment d,uint quest)
 {
  Require(d);if(quest!=1206&&(quest!=1209||d.PolicyVersion!=Policy.Guides1206And1209Version))throw Bad();
  var q=d.Get(quest);if(q.Primitive!="Guide"||q.Guide is null)throw Bad();return q;
 }
 static void RequireGuideDefinition(QuestDefinition q)
 {
  bool old=q.Id==1206;if(!old&&q.Id!=1209)throw Bad();
  var publisher=old?new NpcIdentity(100013421,13421,1003,1,"5b0f13baf1c6ff6fd3c7534e6d85d0a3616033a5b3e2a76fde0ed018deb5d762"):new NpcIdentity(100013422,13422,1004,1,"dca16f42426c2d869d30af10d40f00f0456e2fb669eda83ba31ed2915cb09b65");
  var verifier=new NpcIdentity(100013548,13548,1067,1,"67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94");
  var target=new GuideSourceTarget(2,1,1,"c52250e0d77e64e74697ffdba4dd3cf8b9cb7d013f15931875027d0d5c158199",-34.79999923706055,0,-10.699999809265137);
  if(q.TargetCount!=1||q.Experience!=650||q.CareerMask!=(old?4:8)||!q.Prerequisites.SequenceEqual(new uint[]{old?1205u:1208u})||!q.Publishers.SequenceEqual(new[]{publisher})||!q.Verifiers.SequenceEqual(new[]{verifier})||!q.TalkTargets.IsEmpty||!q.KillTargets.IsEmpty||q.Guide!=target)throw Bad();
 }
}
