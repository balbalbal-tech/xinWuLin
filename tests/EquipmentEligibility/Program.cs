using System.Collections.Immutable;
using Jianxia2.BusinessHost.SourceItems;
if(args.Length!=2)throw new ArgumentException("item-directory lua-file");
string Id(int n)=>n.ToString("x64");
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(name);}
var positions=OriginalEquipmentPositions.Read(File.ReadAllBytes(args[1]));
byte[] Bytes(OriginalEquipmentFamily family)=>File.ReadAllBytes(Path.Combine(args[0],family.ToString().ToLowerInvariant()+".txt"));
foreach(var (family,line,detail,particular,slot,level) in new[]{(OriginalEquipmentFamily.Weapon,26,0,2,2,6),(OriginalEquipmentFamily.Ring,22,102,101,4,1)})
{
 var bytes=Bytes(family);
 var denied=OriginalEquipmentEligibility.Evaluate(family,bytes,line,detail,particular,positions,0);
 Check(!denied.Allowed&&denied.Rejection=="actor_level_invalid","invalid_level");
 for(int actorLevel=1;actorLevel<=70;actorLevel++)
 {var r=OriginalEquipmentEligibility.Evaluate(family,bytes,line,detail,particular,positions,actorLevel);Check(r.Allowed==(actorLevel>=level)&&r.NativePosition==slot,"real_source_level_boundary");}
 var state=new EquipmentPlanState("owner",1,1,ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(Id(1),new(Id(1),1,slot)).Add(Id(2),new(Id(2),1,slot)),ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(Id(1),new EquipmentPlanBag(0)).Add(Id(2),new EquipmentPlanWorn(slot)));
 EquipmentLocationPlan Plan(string owner,long revision,int generation,int actorLevel)=>OriginalEquipmentEligibility.EquipCandidate(state,owner,revision,Id(1),generation,0,Id(2),family,bytes,line,detail,particular,positions,actorLevel);
 var plan=Plan("owner",1,1,level);Check(ReferenceEquals(plan.After.Instances,state.Instances)&&plan.After.Locations[Id(2)]==new EquipmentPlanBag(0),"qualified_full_bag_swap");
 Reject(()=>Plan("other",1,1,level),"owner_stale");Reject(()=>Plan("owner",0,1,level),"revision_stale");Reject(()=>Plan("owner",1,2,level),"generation_stale");Reject(()=>Plan("owner",1,1,0),"qualification_refusal");
 Check(state.Revision==1&&state.Locations[Id(1)]==new EquipmentPlanBag(0)&&state.Locations[Id(2)]==new EquipmentPlanWorn(slot),"rejections_leave_original_unchanged");
}
foreach(var (family,line,detail,particular) in new[]{(OriginalEquipmentFamily.Cloth,14,100,13),(OriginalEquipmentFamily.Shoe,196,101,2219),(OriginalEquipmentFamily.Cap,196,103,2219),(OriginalEquipmentFamily.Weapon,379,0,4219)})
{
 var r=OriginalEquipmentEligibility.Evaluate(family,Bytes(family),line,detail,particular,positions,99);
 Check(!r.Allowed&&r.Rejection=="gender_rule_unsupported","nonempty_restriction_not_guessed_at_high_level");
}
Console.WriteLine($"EQUIPMENT_ELIGIBILITY PASS {checks}");
