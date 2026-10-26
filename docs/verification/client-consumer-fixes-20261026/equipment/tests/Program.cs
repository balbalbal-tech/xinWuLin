using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

internal static class Program
{
    public static int Main(string[] args)
    {
        if(args.Length!=2)throw new ArgumentException("root baseline|patched");
        // Load an existing shared build read-only. No DLL copies or source stubs.
        AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(Path.GetFullPath(args[0]),"semantic-integration-20261025/src/shared/bin/Release/net8.0/Jianxia2.Shared.dll"));
        return Checks.Run(args);
    }
}
internal static class Checks
{
    private static int count;
    private static void Check(bool value,string name){if(!value)throw new Exception(name);count++;}
    private static CombatTestItemSnapshot Snapshot(int detail,int particular,string name)=>new()
    {Genre=0,Detail=detail,Particular=particular,Name=name,Quantity=1,MaximumStack=1,AllowedEquipmentSlot=2,WeaponType=detail,SourceCatalogSha256=CombatTestEquipmentAppearance.WeaponSourceSha256,InstanceId=1,Generation=1,BagCell=0};
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static int Run(string[] args)
    {
        bool patched=args[1]=="patched";Check(patched||args[1]=="baseline","mode");
        var cases=new[]{(Detail:5,Particular:10003,Name:"水火棍",Donor:29),(Detail:14,Particular:10002,Name:"匕首02",Donor:10016),(Detail:5,Particular:40,Name:"烈焰",Donor:2219)};
        foreach(var c in cases)
        {
            var item=Snapshot(c.Detail,c.Particular,c.Name);var actual=CombatTestItemIconCatalog.Find(item);
            Check((actual is not null)==patched,"new_lookup:"+c.Particular);
            if(patched)
            {
                var donor=CombatTestItemIconCatalog.Items.Single(x=>x.Genre==0&&x.Detail==c.Detail&&x.Particular==c.Donor);
                Check(actual==donor with{Particular=c.Particular,Name=c.Name},"exact_donor_metadata:"+c.Particular);
                Check(CombatTestItemIconCatalog.Find(item with{BagCell=-1,EquipmentSlot=2})==actual,"equipped_lookup:"+c.Particular);
            }
            foreach(var bad in new[]{item with{Name=c.Name+"?"},item with{SourceCatalogSha256=new string('0',64)},item with{Genre=2},item with{Detail=4},item with{Particular=987654},item with{AllowedEquipmentSlot=3},item with{Quantity=2},item with{Quantity=0},item with{WeaponType=-1},item with{WeaponType=4}})
                Check(CombatTestItemIconCatalog.Find(bad) is null,"invalid_identity:"+c.Particular);
            // Icon binding must not turn an unproven original model into a claimed mapping.
            Check(CombatTestEquipmentAppearance.Find(item) is null,"no_new_model_mapping:"+c.Particular);
            Check(CombatTestEquipmentAppearance.FallbackDisplay(item) is not null,"existing_NEW_model_fallback:"+c.Particular);
        }
        foreach(var original in CombatTestItemIconCatalog.Items)
        {
            var item=Snapshot(original.Detail,original.Particular,original.Name) with{AllowedEquipmentSlot=original.Slot,SourceCatalogSha256=original.SourceSha256};
            Check(CombatTestItemIconCatalog.Find(item)==original,"original_lookup_unchanged:"+original.IconKey);
        }
        Check(CombatTestItemIconCatalog.Find(null) is null,"null_lookup");
        Check(CombatTestItemIconCatalog.FindMobile(900005)==CombatTestItemIconCatalog.FindMobile(1001),"configured_alias_unchanged");
        foreach(uint type in new uint[]{1001,1010,2249,2171,2177,1006,1008,1009,1011,1002,1005,1007,1013,1015,1012,1014,1004,7595})
            Check(CombatTestItemIconCatalog.FindMobile(type) is not null,"mobile_original:"+type);
        Check(CombatTestItemIconCatalog.FindMobile(987654) is null,"mobile_unknown");
        Check((CombatTestItemIconCatalog.Find(Snapshot(5,10003,"水火棍")) is not null)==patched,"metadata_only_texture_lookup");
        using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0],"semantic-integration-20261025/src/server-business/Online/CombatTestItems/Resources/configured-equipment.v1.json")));
        int covered=0,total=0;
        foreach(var e in doc.RootElement.GetProperty("entries").EnumerateArray())
        {
            var item=Snapshot(e.GetProperty("detail").GetInt32(),e.GetProperty("particular").GetInt32(),e.GetProperty("sourceCells")[0].GetString()!);
            bool expected=(item.Detail,item.Particular) is (5,29) or (14,10016)||patched&&(item.Detail,item.Particular) is (5,40) or (14,10002) or (5,10003);
            bool found=CombatTestItemIconCatalog.Find(item) is not null;Check(found==expected,"full_grant_plan:"+item.Particular);if(found)covered++;total++;
        }
        Check(total==28&&covered==(patched?5:2),"full_grant_count");
        int otherTotal=0,otherCovered=0;
        foreach(string file in new[]{"catalog.json","appearance-weapons.catalog.json"})
        {
            using var other=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0],"semantic-integration-20261025/src/server-business/Online/CombatTestItems/Resources",file)));
            foreach(var e in other.RootElement.GetProperty("items").EnumerateArray())
            {
                if(e.GetProperty("genre").GetInt32()!=0)continue;
                var item=Snapshot(e.GetProperty("detail").GetInt32(),e.GetProperty("particular").GetInt32(),e.GetProperty("name").GetString()!) with{AllowedEquipmentSlot=e.GetProperty("equipmentSlot").GetInt32(),SourceCatalogSha256=e.GetProperty("sourceSha256").GetString()!};
                bool expected=CombatTestItemIconCatalog.Items.Any(i=>i.Genre==item.Genre&&i.Detail==item.Detail&&i.Particular==item.Particular);
                bool found=CombatTestItemIconCatalog.Find(item) is not null;Check(found==expected,"other_grant:"+file+":"+item.Particular);if(found)otherCovered++;otherTotal++;
            }
        }
        Check(otherTotal==21&&otherCovered==17,"other_grants_unchanged");
        Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",mode=args[1],assertions=count,grantEntries=total,boundIcons=covered,allEquipmentGrantEntries=total+otherTotal,allEquipmentGrantBoundIcons=covered+otherCovered,engineRun=false,networkRun=false,saveMutation=false}));return 0;
    }
}
