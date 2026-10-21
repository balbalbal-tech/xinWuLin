using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
if(args.Length!=1)throw new ArgumentException("read-only-historical-test-fixture");
string path=Path.GetFullPath(args[0]);byte[] original=File.ReadAllBytes(path);var state=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("fixture_null");int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}catch(InvalidOperationException){rejected=true;}Check(rejected,label);}
MobileRootMedicinePolicy.ValidateSource();
for(int hp=1;hp<105;hp++)Check(MobileRootMedicinePolicy.RestoreLife(hp,105)==Math.Min(105,hp+63),"actual-root-hp");
for(int mp=0;mp<110;mp++)Check(MobileRootMedicinePolicy.RestoreMana(mp,110)==Math.Min(110,mp+66),"actual-root-mp");
Reject(()=>MobileRootMedicinePolicy.RestoreLife(0,105),"no-revival");Reject(()=>MobileRootMedicinePolicy.RestoreLife(105,105),"hp-full");Reject(()=>MobileRootMedicinePolicy.RestoreMana(110,110),"mp-full");Reject(()=>MobileRootMedicinePolicy.RestoreLife(1,100),"old-hp-profile");Reject(()=>MobileRootMedicinePolicy.RestoreMana(1,100),"old-mp-profile");
Check(!MobileRootMedicinePolicy.ItemShape(null),"null-item");uint id=state.MobileMetricRecords.Single(x=>x.Value.RootMedicine?.Uses.Count==2).Key;
foreach(long instance in new long[]{4,5,6,7}){var item=state.AdventurePlayers[id].Inventory.Items[instance];Check(MobileRootMedicinePolicy.ItemShape(item),"historical-item-shape");var bad=JsonSerializer.Deserialize<StoredAdventureItem>(JsonSerializer.Serialize(item,BusinessStore.Json),BusinessStore.Json)!;bad.Name+="tamper";Check(!MobileRootMedicinePolicy.ItemShape(bad),"name-tamper");}
int ledgerChecks=RootMedicineReceiptChecks.Run(state,id);Check(SHA256.HashData(original).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))),"fixture-not-written");
Console.WriteLine($"PASS RootMedicineDefinitionIntegration definitions={checks}, historical-ledger-groups={ledgerChecks}; fixture unchanged; no TCP or disk crash test claimed.");
