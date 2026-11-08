using Jianxia2.BusinessHost.SourceItems;
if(args.Length!=2)throw new ArgumentException("original item directory and original equip_shop module");
var lua=File.ReadAllBytes(args[1]);
var positions=OriginalEquipmentPositions.Read(lua);
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;}
void Reject(Action action,string n){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(n);}
var cases=new[]{(OriginalEquipmentFamily.Weapon,379,0,4219,"护法罗汉之斗气手"),(OriginalEquipmentFamily.Cloth,14,100,13,"蓝鲸皮甲"),(OriginalEquipmentFamily.Shoe,196,101,2219,"伏魔金刚之战意装"),(OriginalEquipmentFamily.Cap,196,103,2219,"伏魔金刚之战意头盔"),(OriginalEquipmentFamily.Ring,11,102,10,"墨玉玉佩")};
foreach(var (family,line,detail,particular,name) in cases)
{
 var bytes=File.ReadAllBytes(Path.Combine(args[0],family.ToString().ToLowerInvariant()+".txt"));
 OriginalEquipmentRow Read(int l,int d,int p)=>OriginalEquipmentSource.Read(family,bytes,l,d,p);
 var row=Read(line,detail,particular);
 Check(positions.Find(row.Detail)==(family switch{OriginalEquipmentFamily.Weapon=>2,OriginalEquipmentFamily.Cloth=>1,OriginalEquipmentFamily.Shoe=>3,OriginalEquipmentFamily.Ring=>4,_=>0}),"actual_source_row_position");
 Check(row.Name==name&&row.Detail==detail&&row.Particular==particular&&row.Genre==0,"exact_identity");
 Check(row.Line==line&&row.Family==family&&row.SourceSha256==OriginalEquipmentSource.Sha256(family),"provenance");
 Check(row.Cells.Length==30&&row.RequiredGender==row.Cells[15]&&row.RequiredBody==row.Cells[16]&&row.RequiredFaction==row.Cells[17]&&row.RequiredSchool==row.Cells[27],"requirements_preserved");
 Check(row.TradeRule==row.Cells[25]&&row.DiscardRule==row.Cells[26]&&row.RepairRule==row.Cells[28],"no_permission_inferred");
 if(family==OriginalEquipmentFamily.Weapon)Check(row.PhysicalDamage==new OriginalAttackRange(245,490)&&row.MagicalDamage==new OriginalAttackRange(210,420)&&row.Defense is null,"weapon_attack");
 else Check(row.PhysicalDamage is null&&row.MagicalDamage is null,"armor_not_attack");
 if(family==OriginalEquipmentFamily.Cloth)Check(row.Defense==new OriginalDefense(35,10)&&row.Weight==120&&row.RequiredLevel==52,"cloth_defense");
 if(family==OriginalEquipmentFamily.Shoe)Check(row.Defense==new OriginalDefense(24,12),"shoe_defense");
 if(family==OriginalEquipmentFamily.Cap)Check(row.Defense==new OriginalDefense(20,12),"cap_defense");
 if(family==OriginalEquipmentFamily.Ring)Check(row.Defense is null,"missing_not_zero");
 Reject(()=>Read(1,detail,particular),"header");Reject(()=>Read(999999,detail,particular),"missing_line");Reject(()=>Read(line,detail+1,particular),"wrong_detail");Reject(()=>Read(line,detail,particular+1),"wrong_particular");
 var corrupt=(byte[])bytes.Clone();corrupt[0]^=1;Reject(()=>OriginalEquipmentSource.Read(family,corrupt,line,detail,particular),"corrupted_source");
 Reject(()=>OriginalEquipmentSource.Read(family,bytes.AsSpan(0,bytes.Length-1),line,detail,particular),"truncated_source");
 bytes[0]^=1;Check(row.Name==name&&row.Cells[0]==name,"detached_immutable_row");
}
Check(positions.Find(null) is null,"absent_argument");
for(int d=0;d<=15;d++)Check(positions.Find(d)==2,"all_original_weapon_subtypes");
foreach(var (d,p) in new[]{(100,1),(101,3),(102,4),(103,0),(105,10),(107,11),(108,6),(109,7),(110,8),(112,9),(152,17),(153,18),(154,19),(155,20)})Check(positions.Find(d)==p,"all_active_source_table_positions");
foreach(int d in new[]{int.MinValue,-1,16,99,104,106,111,113,114,115,116,117,118,119,120,121,151,156,int.MaxValue})Check(positions.Find(d) is null,"missing_and_commented_are_not_positions");
Check(positions.Find(103)==0&&positions.Find(104) is null,"hat_zero_is_not_missing");
var badLua=(byte[])lua.Clone();badLua[0]^=1;Reject(()=>OriginalEquipmentPositions.Read(badLua),"changed_slot_source_rejected");
Reject(()=>OriginalEquipmentPositions.Read(lua.AsSpan(1)),"truncated_slot_source_rejected");
Console.WriteLine($"ORIGINAL_EQUIPMENT_READER PASS {checks}");
