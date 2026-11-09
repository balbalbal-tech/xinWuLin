using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var owner=new MissileRegionMembership(5);
owner.AddRegion(0,true);owner.AddRegion(1,true);owner.AddRegion(2,false);
owner.AddDetachedSlot(1);owner.AddDetachedSlot(2);owner.AttachForSetup(1,0);owner.AttachForSetup(2,0);
Check(owner.Members(0).SequenceEqual(new[]{1,2}));
Check(owner.Move(1,0,0)==MissileMigrationOutcome.Migrated);
Check(owner.Members(0).SequenceEqual(new[]{2,1})); //same region still detach/reappend
Check(owner.Move(1,0,1)==MissileMigrationOutcome.Migrated);
Check(owner.Members(0).SequenceEqual(new[]{2})&&owner.Members(1).SequenceEqual(new[]{1}));
Check(owner.Inspect(1)==new MissileMembershipSnapshot(1,1,1));
foreach(int invalid in new[]{int.MinValue,-1,0,5,int.MaxValue})Check(owner.Move(invalid,0,1)==MissileMigrationOutcome.InvalidIndexNoOp);
Check(owner.Move(3,0,1)==MissileMigrationOutcome.MissingOwnedSlot);
foreach(var pair in new[]{(-1,1),(1,-1),(1,2)})
{
 Check(owner.Move(1,pair.Item1,pair.Item2)==MissileMigrationOutcome.MessageFa1Boundary);
 Check(owner.Inspect(1)==new MissileMembershipSnapshot(1,1,1));
}
Check(owner.Move(1,1,999)==MissileMigrationOutcome.RegionUnavailable);
try{owner.Move(1,0,1);throw new Exception("foreign old region admitted");}catch(InvalidOperationException){checks++;}
Check(owner.Members(1).SequenceEqual(new[]{1}));
for(int i=0;i<1000;i++)
{
 int old=i%2==0?1:0,next=1-old;
 Check(owner.Move(1,old,next)==MissileMigrationOutcome.Migrated);
 Check(owner.Inspect(1)==new MissileMembershipSnapshot(1,1,next));
 Check(owner.Members(next).Contains(1)&&!owner.Members(old).Contains(1));
}
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="actual managed intrusive-node migration, NEW finite owner, not game pool"}));
