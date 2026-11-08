using Jianxia2.BusinessHost.SourceItems;
if(args.Length!=1)throw new ArgumentException("original item directory");
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;}
void Reject(Action action,string n){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(n);}
var cases=new[]{(OriginalEquipmentFamily.Weapon,379,0,4219,"护法罗汉之斗气手"),(OriginalEquipmentFamily.Cloth,14,100,13,"蓝鲸皮甲"),(OriginalEquipmentFamily.Shoe,196,101,2219,"伏魔金刚之战意装"),(OriginalEquipmentFamily.Cap,196,103,2219,"伏魔金刚之战意头盔"),(OriginalEquipmentFamily.Ring,11,102,10,"墨玉玉佩")};
foreach(var (family,line,detail,particular,name) in cases)
{
 var bytes=File.ReadAllBytes(Path.Combine(args[0],family.ToString().ToLowerInvariant()+".txt"));
 OriginalEquipmentRow Read(int l,int d,int p)=>OriginalEquipmentSource.Read(family,bytes,l,d,p);
 var row=Read(line,detail,particular);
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
// The existing one-shot entry and the new snapshot entry must agree on real rows.
foreach(var (family,line,detail,particular,name) in cases)
{
 var bytes=File.ReadAllBytes(Path.Combine(args[0],family.ToString().ToLowerInvariant()+".txt"));
 var snapshot=OriginalEquipmentSource.Load(family,bytes);
 var original=OriginalEquipmentSource.Read(family,bytes,line,detail,particular);
 Check(snapshot.Family==family&&snapshot.SourceSha256==original.SourceSha256&&snapshot.PhysicalLineCount>=line,"snapshot_provenance");
 for(int i=0;i<20;i++)
 {
  var row=snapshot.Read(line,detail,particular);
  Check(row with{Cells=original.Cells}==original&&row.Cells.SequenceEqual(original.Cells),"batch_single_parity");
 }
 int alternateLine=family==OriginalEquipmentFamily.Weapon?25:2;
 int alternateDetail=family switch {OriginalEquipmentFamily.Weapon=>0,OriginalEquipmentFamily.Cloth=>100,OriginalEquipmentFamily.Shoe=>101,OriginalEquipmentFamily.Cap=>103,_=>102};
 var alternate=OriginalEquipmentSource.Read(family,bytes,alternateLine,alternateDetail,1);
 foreach(int selectedLine in new[]{alternateLine,line,alternateLine,line})
 {
  var expected=selectedLine==line?original:alternate;
  var actual=snapshot.Read(selectedLine,expected.Detail,expected.Particular);
  Check(actual with{Cells=expected.Cells}==expected&&actual.Cells.SequenceEqual(expected.Cells),"out_of_order_multirow_single_parity");
 }
 // Changing or discarding the source buffer after Load cannot alter the verified snapshot.
 Array.Fill<byte>(bytes,0);
 Check(snapshot.Read(line,detail,particular).Name==name,"snapshot_detached_from_caller_bytes");
 Reject(()=>OriginalEquipmentSource.Load(family,bytes),"modified_bytes_cannot_create_new_snapshot");
 Reject(()=>snapshot.Read(1,detail,particular),"snapshot_header");
 Reject(()=>snapshot.Read(snapshot.PhysicalLineCount+1,detail,particular),"snapshot_missing_line");
 Reject(()=>snapshot.Read(line,detail+1,particular),"snapshot_wrong_detail");
 Reject(()=>snapshot.Read(line,detail,particular+1),"snapshot_wrong_particular");
 Check(snapshot.Read(line,detail,particular).RequiredGender==original.RequiredGender&&
       snapshot.Read(line,detail,particular).RequiredFaction==original.RequiredFaction,"snapshot_keeps_restrictions");
}
// Real source rows with missing scalar values stay rejected; Load is not admission.
foreach(var (family,line) in new[]{(OriginalEquipmentFamily.Cloth,652),(OriginalEquipmentFamily.Cap,1976),(OriginalEquipmentFamily.Shoe,1980),(OriginalEquipmentFamily.Ring,1096)})
{
 var bytes=File.ReadAllBytes(Path.Combine(args[0],family.ToString().ToLowerInvariant()+".txt"));
 var snapshot=OriginalEquipmentSource.Load(family,bytes);
 var cells=System.Text.Encoding.GetEncoding("gb18030").GetString(bytes).Split('\n')[line-1].TrimEnd('\r').Split('\t');
 int detail=int.Parse(cells[2]),particular=int.Parse(cells[3]);
 Reject(()=>OriginalEquipmentSource.Read(family,bytes,line,detail,particular),"single_missing_scalar_not_zero");
 Reject(()=>snapshot.Read(line,detail,particular),"batch_missing_scalar_not_zero");
}
Console.WriteLine($"ORIGINAL_EQUIPMENT_READER PASS {checks}");
