using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
int checks=0;
void Check(bool b,string why){if(!b)throw new Exception(why);checks++;}
void Reject(Action a,string why){try{a();}catch(InvalidOperationException){checks++;return;}catch(InvalidDataException){checks++;return;}throw new Exception("accepted:"+why);}
var mp=MobileMedicineSource.Definition;var hp=MobileHpMedicineSource.Definition;
Check(mp==new MobileMedicineDefinition(1,0,45,"无常散",0,1,99,7,1080,198,60,MobileMedicineSource.Sha256),"old full mana definition unchanged");
Check(hp==new MobileHpMedicineDefinition(1,0,42,"续命丹",0,1,99,7,3240,199,60,MobileMedicineSource.Sha256),"old full health definition unchanged");
foreach(bool health in new[]{false,true})foreach(long instance in new long[]{1,2}){
 var item=health?MobileHpMedicinePolicy.CreateGrantedItem(instance):MobileMedicinePolicy.CreateGrantedItem(instance);
 bool Shape(StoredAdventureItem x)=>health?MobileHpMedicinePolicy.ItemShape(x):MobileMedicinePolicy.ItemShape(x);
 Check(item.InstanceId==instance&&item.Generation==1&&item.Quantity==99,"closed grant identity and quantity");
 Check(item.Genre==1&&item.Detail==0&&item.Particular==(health?42:45)&&item.Name==(health?"续命丹":"无常散")&&item.Weight==0,"original item fields");
 Check(item.SourceCatalogSha256==MobileMedicineSource.Sha256&&item.RequiredLevel==0&&item.EquipmentSlot==0,"source and new metadata");
 for(int n=1;n<=99;n++){item.Quantity=n;Check(Shape(item),"all old legal inventory quantities");}
 item.Quantity=100;Check(!Shape(item),"no expanded supply");item.Quantity=0;Check(!Shape(item),"exhausted rejected");item.Quantity=99;
 var bytes=JsonSerializer.SerializeToUtf8Bytes(item,BusinessStore.Json);var cold=JsonSerializer.Deserialize<StoredAdventureItem>(bytes,BusinessStore.Json)!;Check(Shape(cold),"cold item schema roundtrip");
 foreach(Action<StoredAdventureItem> mutate in new Action<StoredAdventureItem>[] {x=>x.Name+="x",x=>x.Particular++,x=>x.Genre++,x=>x.Detail++,x=>x.Weight++,x=>x.SourceCatalogSha256="bad",x=>x.RequiredLevel=7,x=>x.EquipmentSlot=2,x=>x.Generation=2,x=>x.InstanceId=3}){
 var bad=JsonSerializer.Deserialize<StoredAdventureItem>(bytes,BusinessStore.Json)!;mutate(bad);Check(!Shape(bad),"tamper closed");}
}
Reject(()=>MobileMedicinePolicy.CreateGrantedItem(0),"mp instance0");Reject(()=>MobileMedicinePolicy.CreateGrantedItem(3),"mp instance3");Reject(()=>MobileHpMedicinePolicy.CreateGrantedItem(0),"hp instance0");Reject(()=>MobileHpMedicinePolicy.CreateGrantedItem(3),"hp instance3");
// Unit test only: no constructor, save or grant is called. Enablement has no other fields.
var store=(BusinessStore)RuntimeHelpers.GetUninitializedObject(typeof(BusinessStore));
Reject(()=>store.ConfigureMobileMedicine(true,mp),"practice prerequisite");
typeof(BusinessStore).GetProperty("MobilePracticeEnabled",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(store,true);
Reject(()=>store.ConfigureMobileMedicine(true,null),"null definition");
foreach(var d in new[]{mp with{Name="forged"},mp with{MaximumStack=100},mp with{SourceGrade=8},mp with{ManaPercent=61},mp with{SourceSha256="bad"}})Reject(()=>store.ConfigureMobileMedicine(true,d),"forged mana");
store.ConfigureMobileMedicine(true,mp);Check(store.MobileMedicineEnabled,"exact parsed mana accepted");
foreach(var d in new[]{hp with{Name="forged"},hp with{MaximumStack=100},hp with{SourceGrade=8},hp with{LifePercent=61},hp with{SourceSha256="bad"}})Reject(()=>store.ConfigureMobileHpMedicine(true,d),"forged health");
store.ConfigureMobileHpMedicine(true,hp);Check(store.MobileHpMedicineEnabled,"exact parsed health accepted");
store.ConfigureMobileHpMedicine(false);store.ConfigureMobileMedicine(false);Check(!store.MobileMedicineEnabled&&!store.MobileHpMedicineEnabled,"disable remains no source grant");
Console.WriteLine($"PASS LegacyMedicineDefinitions {checks} checks; real factories and enablement; no TCP/grant transaction simulation claimed.");
