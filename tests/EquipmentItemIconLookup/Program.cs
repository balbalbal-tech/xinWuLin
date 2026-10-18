using Jianxia2.Shared;
using Jianxia2.Client.Business;

int assertions=0;
void Check(bool success,string label){assertions++;if(!success)throw new Exception(label);}
Check(CombatTestItemIconCatalog.Items.Count==22,"22 source-closed identities");
Check(CombatTestItemIconCatalog.Items.Select(x=>(x.Genre,x.Detail,x.Particular)).Distinct().Count()==22,"unique GS tuples");
Check(CombatTestItemIconCatalog.Find(null) is null,"null item");
foreach(var source in CombatTestItemIconCatalog.Items)
{
    var item=new CombatTestItemSnapshot{Genre=source.Genre,Detail=source.Detail,Particular=source.Particular,
        Name=source.Name,AllowedEquipmentSlot=source.Slot,Quantity=1,SourceCatalogSha256=source.SourceSha256,
        WeaponType=source.Slot==2?source.Detail:-1,BagCell=0};
    Check(CombatTestItemIconCatalog.Find(item)==source,source.Name+" bag");
    Check(CombatTestItemIconCatalog.Find(item with{BagCell=-1,EquipmentSlot=source.Slot})==source,source.Name+" equipped");
    Check(CombatTestItemIconCatalog.Find(item with{CanEquip=false,CanUse=false,CanUnequip=false})==source,"art independent of action gate");
    Check(CombatTestItemIconCatalog.Find(item with{SourceCatalogSha256="wrong"}) is null,"wrong source fails closed");
    Check(CombatTestItemIconCatalog.Find(item with{Name=source.Name+"changed"}) is null,"wrong name fails closed");
    Check(CombatTestItemIconCatalog.Find(item with{AllowedEquipmentSlot=0}) is null,"wrong slot fails closed");
    Check(CombatTestItemIconCatalog.Find(item with{Particular=-1}) is null,"unknown tuple");
    Check(CombatTestItemIconCatalog.Find(item with{Quantity=2}) is null,"equipment quantity");
    Check(source.TexturePath.StartsWith("res://assets/ui/source/",StringComparison.Ordinal),"local original texture only");
    Check(source.X>=0&&source.Y>=0&&source.Width>0&&source.Height>0&&source.X+source.Width<=2048&&source.Y+source.Height<=2048,"original atlas bounds");
    if(source.Slot==2)Check(CombatTestItemIconCatalog.Find(item with{WeaponType=-1}) is null,"weapon type mismatch");
}
foreach(var tuple in new[]{(0,12,9),(0,13,9),(0,14,10011),(0,102,10),(1,0,42),(1,0,45),(1,0,48)})
    Check(CombatTestItemIconCatalog.Find(new(){Genre=tuple.Item1,Detail=tuple.Item2,Particular=tuple.Item3,Quantity=1}) is null,"unclosed identity has no substitute art");
Console.WriteLine($"PASS {assertions} item icon lookup assertions; no Godot/TCP/server mutation.");
