using Jianxia2.Client.Business;using Jianxia2.Client.Business.FieldAi;using Jianxia2.Shared.ConfiguredWorld;
static class Checks {
 static void Need(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);}
 static void Main(){
  Need(NewConfiguredTargetHudProjection.DescribeConfirmedMotion("NEW-Chase",true)=="最近确认：移动中","moving not chasing");
  Need(NewConfiguredTargetHudProjection.DescribeConfirmedMotion("NEW-Chase",false)=="最近确认：未移动","nonmoving not idle intent");
  Need(NewConfiguredTargetHudProjection.DescribeConfirmedMotion("Static",false)=="最近确认：固定位置"&&NewConfiguredTargetHudProjection.DescribeConfirmedMotion("Static",true)==null&&NewConfiguredTargetHudProjection.DescribeConfirmedMotion("Returning",false)==null,"unknown and invalid classifications hidden");
  var p=new NewMapScopedFieldPolicySet{DynamicActors=1};p.Actors.Add(1,new(new(1),new(1,1183,11971,0,0,true,"NEW-Chase","SourceBoundOriginal",new(1,1,"act","attack"))));
  var s=new NewFieldMapScopedScope(1,3,3,1,new('a',32),p.Identity);var a=new NewFieldMapScopedSnapshotAssembler();a.Bind(1,s,p);a.ObserveHealth(1,s,new[]{new NewFieldMapScopedLife(1,1,1,true)});var poll=a.BeginPoll(1,s,1,0)!;
  var pose=new NewFieldMapScopedPose(1,1183,11971,1,1,1,0,0,true,"NEW-Chase","SourceBoundOriginal");var part=new NewFieldMapScopedFramePart(4,NewConfiguredMapScopedFieldPresentation.Mode,poll.RequestId,s,1,1,0,1,1,new[]{pose},[]);
  Need(a.Accept(1,s,1,NewConfiguredMapScopedFieldPresentation.Encode(part),0)!=null&&a.TryMotion(1,s,1,1,1,0,out var k,out bool m)&&k=="NEW-Chase"&&m,"only complete admitted frame exposes facts");
  Need(!a.TryMotion(2,s,1,1,1,0,out _,out _)&&!a.TryMotion(1,s with{MapEpoch=2},1,1,1,0,out _,out _)&&!a.TryMotion(1,s,1,2,1,0,out _,out _)&&!a.TryMotion(1,s,1,1,2,0,out _,out _),"foreign owner epoch life revision hidden");
  Need(a.TryMotion(1,s,1,1,1,500,out _,out _)&&!a.TryMotion(1,s,1,1,1,501,out _,out _),"same existing 500ms boundary");a.Clear();Need(!a.TryMotion(1,s,1,1,1,502,out _,out _),"clear hides motion");
 }
}
