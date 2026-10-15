using Jianxia2.Server.GS.WalkStep;
using P=Jianxia2.Server.GS.WalkStep.Recovered_NativeTransferLocationPlan;
int checks=0;void Check(bool value){if(!value)throw new Exception("native_transfer_plan");checks++;}
var id=new P.Identity(0x1000,2,0x2000,7);
var old=new P.Location(100,0,4,27,1,2,3,4);
var target=new P.Location(105,3,9,54,5,6,7,8);
var plan=new P(id,old,target);
Check(plan.RetainedIdentity==id);Check(plan.Before==old);Check(plan.Destination==target);
Check(plan.PositionWrites.Select(x=>x.NpcOffset).SequenceEqual(new[]{0x74,0x70,0x7c,0x78,0x80,0x84,0x88,0x8c,0x90}));
Check(plan.PositionWrites.Select(x=>x.Value).SequenceEqual(new[]{3,105,9,54,5,6,0,7,8}));
Check(plan.PostMembershipHeightReset==new P.Write(0x640dba,0x88,0));
try{_ = new P(id,old,target with{RegionIndex=-1});throw new Exception();}catch(ArgumentException){checks++;}
try{_ = new P(id,old,target with{MapId=100});throw new Exception();}catch(ArgumentException){checks++;}
Check(plan.PositionWrites is System.Collections.ObjectModel.ReadOnlyCollection<P.Write>);
Console.WriteLine($"PASS {checks} native transfer plan checks; no transfer executed");
