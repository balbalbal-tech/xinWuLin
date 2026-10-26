extern alias baseline;
using System.Text.Json;
using Jianxia2.BusinessHost.OrdinaryCrafting;
static void Must(bool ok,string reason){if(!ok)throw new Exception(reason);}
if(args.Length!=1)throw new ArgumentException("Usage: <expected-baseline-host-sha256>");
var baselinePath=typeof(baseline::Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingCatalog).Assembly.Location;
var baselineHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(baselinePath))).ToLowerInvariant();
Must(baselineHash==args[0],"baseline Host identity");
Must(OrdinaryCraftingPolicy.InitialStamina==100&&OrdinaryCraftingPolicy.Cost==2&&OrdinaryCraftingPolicy.DurationMs==3000,"frozen V1 constants");
var oldRecipe=baseline::Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingCatalog.Recipe(1);
var recipe=OrdinaryCraftingCatalog.Recipe(1);
Must(JsonSerializer.Serialize(oldRecipe)==JsonSerializer.Serialize(recipe),"complete recipe JSON parity");
var oldState=new StoredOrdinaryCrafting();var newState=new StoredOrdinaryCrafting{Stamina=OrdinaryCraftingPolicy.InitialStamina};
Must(JsonSerializer.Serialize(oldState)==JsonSerializer.Serialize(newState),"complete new-owner default JSON parity");
foreach(int n in new[]{0,1,49,50,51,128})Must(100-2*n==OrdinaryCraftingPolicy.InitialStamina-OrdinaryCraftingPolicy.Cost*n,"history formula parity");
foreach(int stamina in new[]{0,1,2,98,100})
{
 Must((stamina<2)==(stamina<OrdinaryCraftingPolicy.Cost),"eligibility boundary");
 Must(stamina-2==stamina-OrdinaryCraftingPolicy.Cost&&stamina+2==stamina+OrdinaryCraftingPolicy.Cost,"frozen reservation/refund parity");
}
long max=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds();
foreach(long now in new[]{0L,max-3000,max-2999,max})Must((now>max-3000)==(now>max-OrdinaryCraftingPolicy.DurationMs),"clock admission boundary");
var oldReceipt=new StoredCraftReceipt{RequestId="synthetic",StartedUnixMs=123456,DueUnixMs=126456};
var newReceipt=new StoredCraftReceipt{RequestId="synthetic",StartedUnixMs=123456,DueUnixMs=123456+OrdinaryCraftingPolicy.DurationMs};
string json=JsonSerializer.Serialize(oldReceipt);Must(json==JsonSerializer.Serialize(newReceipt),"complete receipt JSON parity");
Must(JsonSerializer.Serialize(JsonSerializer.Deserialize<StoredCraftReceipt>(json))==json,"synthetic receipt roundtrip");
Console.WriteLine("PASS frozenV1=100/2/3000;recipeDefaultOwnerReceiptJsonIdentical=true;historyCountCases=6;staminaBoundaryCases=5;clockBoundaryCases=4;refundStillFrozenV1Cost=true;noStartTickCancelSaveOrGameplay=true;scope=policy-slice-and-catalog-component");
