using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
static void Must(bool ok,string reason){if(!ok)throw new Exception(reason);}
if(args.Length!=1)throw new ArgumentException("Usage: <expected-built-host-sha256>");
string host=typeof(ConfiguredMedicineSupplyCapacity).Assembly.Location;
string hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(host))).ToLowerInvariant();
Must(hash==args[0],"actual loaded Host identity");
var cases=new[]{
 (Free:1,Current:1000L,Maximum:1000,Weight:0,Expected:true),
 (Free:1,Current:980L,Maximum:1000,Weight:20,Expected:true),
 (Free:1,Current:980L,Maximum:1000,Weight:21,Expected:false),
 (Free:0,Current:0L,Maximum:1000,Weight:0,Expected:false),
 (Free:1,Current:long.MaxValue,Maximum:int.MaxValue,Weight:int.MaxValue,Expected:false),
 (Free:1,Current:-1L,Maximum:1000,Weight:0,Expected:false),
 (Free:1,Current:0L,Maximum:1000,Weight:-1,Expected:false),
 (Free:1,Current:0L,Maximum:int.MaxValue,Weight:int.MaxValue,Expected:true)};
foreach(var c in cases)Must(ConfiguredMedicineSupplyCapacity.HasCapacity(c.Free,c.Current,c.Maximum,c.Weight)==c.Expected,"capacity case "+c);
// Synthetic in-memory fixture only. No Stage, inventory validation, or persistent save is invoked.
var inventory=new StoredAdventureInventory{Width=8,Height=8,MaximumWeight=1000,NextInstanceId=2,BagSlots=[1,0],
 Items=new(){[1]=new(){InstanceId=1,Generation=1,Genre=0,Detail=5,Particular=29,Name="synthetic",Quantity=1,Weight=980,RequiredLevel=1,EquipmentSlot=2,SourceCatalogSha256=new string('a',64)}}};
string before=JsonSerializer.Serialize(inventory);
Must(!ConfiguredMedicineSupplyCapacity.HasCapacity(inventory.FreeCells,inventory.CurrentWeight,inventory.MaximumWeight,21),"synthetic overweight");
Must(JsonSerializer.Serialize(inventory)==before,"no mutation");
var reloaded=JsonSerializer.Deserialize<StoredAdventureInventory>(before)!;
Must(JsonSerializer.Serialize(reloaded)==before&&!ConfiguredMedicineSupplyCapacity.HasCapacity(reloaded.FreeCells,reloaded.CurrentWeight,reloaded.MaximumWeight,21),"roundtrip decision parity");
Console.WriteLine($"PASS actualHostSha256={hash};cases={cases.Length};defaultWeight0=true;exactFit=true;overweightRejected=true;noSlotRejected=true;overflowSafe=true;serializationParity=true;productionSourceShadowing=false;stageInvoked=false");
