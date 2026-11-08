using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
int checks=0,armor=0,weapons=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
Check(CombatTestSourceItemDescription.Get(null)=="","null_item");
foreach(string file in new[]{"catalog.json","appearance-weapons.catalog.json","basic-source-weapons.catalog.json"})
{
    using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,file)));
    foreach(var row in doc.RootElement.GetProperty("items").EnumerateArray())
    {
        if(row.GetProperty("genre").GetInt32()!=0)continue;
        int slot=row.GetProperty("equipmentSlot").GetInt32(),detail=row.GetProperty("detail").GetInt32();
        var item=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Genre=0,Detail=detail,Particular=row.GetProperty("particular").GetInt32(),Name=row.GetProperty("name").GetString()!,Quantity=1,MaximumStack=1,BagCell=0,AllowedEquipmentSlot=slot,WeaponType=slot==2?detail:-1,SourceCatalogSha256=row.GetProperty("sourceSha256").GetString()!};
        string text=row.GetProperty("sourceCells")[20].GetString()!,prefix=slot==2?"原GS武器说明：":"原GS装备说明：";
        string before=JsonSerializer.Serialize(item);
        Check(CombatTestSourceItemDescription.Get(item)==prefix+text.Replace("\\n","\n")+"\n",$"source_description_{file}_{detail}");
        Check(CombatTestSourceItemDescription.Get(item with{BagCell=-1,EquipmentSlot=slot})==prefix+text.Replace("\\n","\n")+"\n","bag_and_equipped_text_equal");
        Check(JsonSerializer.Serialize(item)==before,"readonly_snapshot");
        if(slot==2){weapons++;continue;}
        armor++;
        foreach(var bad in new[]{item with{Genre=1},item with{Quantity=0},item with{Quantity=2},item with{Name="changed"},item with{AllowedEquipmentSlot=2},item with{AllowedEquipmentSlot=0},item with{AllowedEquipmentSlot=6},item with{SourceCatalogSha256=""},item with{SourceCatalogSha256=item.SourceCatalogSha256.ToUpperInvariant()},item with{WeaponType=0},item with{Particular=99999},item with{Detail=99999}})
            Check(CombatTestSourceItemDescription.Get(bad)=="","reject_mismatched_source_identity");
    }
}
Check(armor==4&&weapons==20,"all_four_armor_and_twenty_existing_weapons");
Console.WriteLine($"COMBAT_TEST_SOURCE_ARMOR_DESCRIPTION PASS {checks}; armor={armor}; weapons={weapons}");
