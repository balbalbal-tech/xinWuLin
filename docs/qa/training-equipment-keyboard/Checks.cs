using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Checks {
 static void Need(bool b,string name){if(!b)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static StarterStoryItemState Item(long id=7,int generation=1,int cell=-1,int slot=2)=>new(id,generation,0,0,10015,"训练武器",1,cell,slot,1,1,StarterEquipmentFocus.Catalog);
 static StarterStoryReply Reply(ushort op=StarterStoryOp.Equip,StarterStoryItemState? item=null)=>new(){RequestId="req",RequestOpcode=op,Enabled=true,Accepted=true,Saved=true,
 State=new(3,1,11,1,0,0,63,1,100,0,0,[],[item??Item()],0,"source","policy"),InventoryContext=new("ctx",3,1,11,2000)};
 static long Focus(StarterStoryReply r,ushort op=StarterStoryOp.Equip)=>StarterEquipmentFocus.From(r,"req",op,7,1,3,1,10,1000);
 static void Main(){
 var r=Reply();Need(Focus(r)==7,"exact saved equip");
 Need(Focus(Reply(StarterStoryOp.Unequip,Item(cell:37,slot:0)),StarterStoryOp.Unequip)==7,"exact unequip keeps real cell");
 Need(Focus(r with{Saved=false})==0&&Focus(r with{Accepted=false})==0&&Focus(r with{RequestId="other"})==0,"unknown rejected foreign reply");
 Need(Focus(r with{InventoryContext=r.InventoryContext! with{ExpiresUnixMs=1000}})==0&&Focus(r with{State=r.State! with{Generation=2}})==0,"expired or different owner");
 Need(Focus(Reply(item:Item(generation:2)))==0&&Focus(Reply(item:Item(id:8)))==0,"no generation or template substitution");
 Need(Focus(Reply(item:Item() with{SourceCatalogSha256="other"}))==0&&Focus(Reply(item:Item(slot:3)))==0,"source and actual slot");
 Need(Focus(r with{State=r.State! with{Items=[Item(),Item()]}})==0&&Focus(r with{State=r.State! with{Revision=10}})==0,"unique instance and new revision");
 Need(Focus(Reply(StarterStoryOp.Unequip,Item(cell:64,slot:0)),StarterStoryOp.Unequip)==0,"invalid actual bag cell");
 }
}
