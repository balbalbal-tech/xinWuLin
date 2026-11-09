using System.Collections.Immutable;
using System.Text;
using Jianxia2.BusinessHost.SourceItems;
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;}
void Reject(Action a,string n){try{a();}catch(InvalidDataException){checks++;return;}throw new Exception(n);}
string a="1"+new string('0',63),b="2"+new string('0',63);
var state=new EquipmentPlanState("角色甲",7,1,ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(a,new(a,1,0)).Add(b,new(b,2,0)),ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(a,new EquipmentPlanBag(0)).Add(b,new EquipmentPlanWorn(0)));
var bytes=EquipmentPlanCodec.Encode(state);var text=Encoding.UTF8.GetString(bytes);var read=EquipmentPlanCodec.Decode(bytes);
Check(read.Owner==state.Owner&&read.Revision==7&&read.Capacity==1,"owner_version_capacity");
Check(read.Instances[a]==state.Instances[a]&&read.Instances[b]==state.Instances[b],"complete_opaque_instance_identities");
Check(read.Locations[a]==new EquipmentPlanBag(0)&&read.Locations[b]==new EquipmentPlanWorn(0),"bag_zero_distinct_from_worn_zero");
Check(bytes.SequenceEqual(EquipmentPlanCodec.Encode(read))&&EquipmentPlanCodec.Digest(read)==EquipmentPlanCodec.Digest(state),"canonical_digest_roundtrip");
var reverse=state with{Instances=ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(b,state.Instances[b]).Add(a,state.Instances[a])};
Check(bytes.SequenceEqual(EquipmentPlanCodec.Encode(reverse)),"insertion_order_does_not_change_bytes");
var plan=EquipmentLocationPlanner.Equip(read,read.Owner,7,a,1,0,b);var after=EquipmentPlanCodec.Decode(EquipmentPlanCodec.Encode(plan.After));
Check(after.Revision==8&&after.Locations[a]==new EquipmentPlanWorn(0)&&after.Locations[b]==new EquipmentPlanBag(0)&&after.Instances[a]==read.Instances[a],"decoded_state_atomic_swap_roundtrip");
Check(EquipmentPlanCodec.Digest(after)!=EquipmentPlanCodec.Digest(read),"position_revision_bound_by_digest");
foreach(string bad in new[]{text.Replace("\"version\":1","\"version\":2"),text.Replace("\"format\":", "\"unknown\":"),text.Replace("\"revision\":7","\"revision\":7,\"revision\":7"),text.Replace("\"location\":\"bag\"","\"location\":\"storage\""),text.Replace("\"generation\":1","\"generation\":0"),text.Replace("\"position\":0","\"position\":1"),text.Replace(b,a),text+" ",text[..^1],text.Replace("\"capacity\":1","\"capacity\":1.0")})Reject(()=>EquipmentPlanCodec.Decode(Encoding.UTF8.GetBytes(bad)),"malformed_or_noncanonical");
Reject(()=>EquipmentPlanCodec.Decode(new byte[EquipmentPlanCodec.MaximumBytes+1]),"byte_budget");
Reject(()=>EquipmentPlanCodec.Encode(state with{Owner=new string('a',129)}),"owner_budget");
Reject(()=>EquipmentPlanCodec.Encode(state with{Owner="\ud800"}),"invalid_unicode_owner");
Reject(()=>EquipmentPlanCodec.Encode(state with{Owner="owner\n"}),"control_character_owner");
for(int i=0;i<64;i++)
{
 var value=state with{Revision=i,Capacity=i+1};var decoded=EquipmentPlanCodec.Decode(EquipmentPlanCodec.Encode(value));
 Check(decoded.Revision==i&&decoded.Capacity==i+1&&decoded.Instances.Count==2,"bounded_snapshot_variations");
}
Console.WriteLine($"EQUIPMENT_PLAN_CODEC PASS {checks}");
