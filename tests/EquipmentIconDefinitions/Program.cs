using System.Text.Json;
using Jianxia2.Client.Business;
int checks=0;
void Check(bool b,string name){checks++;if(!b)throw new Exception(name);}
var expected=JsonSerializer.Deserialize<Dictionary<uint,JsonElement[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"expected-icons.json")))!;
bool probe=args.Contains("--config-probe");
if(args.Contains("--reject-blade")){Check(CombatTestItemIconCatalog.FindMobile(1001)==null,"unproven config rejected");Console.WriteLine("PASS unproven config rejected");return;}
foreach(var (id,a) in expected){
uint lookup=probe&&id==1001?900001u:id;
var x=CombatTestItemIconCatalog.FindMobile(lookup);
var frozen=new CombatTestItemIconIdentity(a[0].GetInt32(),a[1].GetInt32(),a[2].GetInt32(),a[3].GetString()!,a[4].GetInt32(),a[5].GetString()!,a[6].GetInt32(),a[7].GetString()!,a[8].GetString()!,a[9].GetInt32(),a[10].GetInt32(),a[11].GetInt32(),a[12].GetInt32(),a[13].GetInt32(),a[14].GetInt32(),a[15].GetInt32(),a[16].GetInt32());
Check(x==frozen,$"exact old icon witness {lookup}");
Check(CombatTestItemIconCatalog.Items.Contains(x!),"existing immutable witness");
}
foreach(uint id in new uint[]{0,1,1000,1003,10003,999999,uint.MaxValue})Check(CombatTestItemIconCatalog.FindMobile(id)==null,"unknown rejected");
Check(CombatTestItemIconCatalog.Find(null)==null,"null snapshot");
if(probe)Check(CombatTestItemIconCatalog.FindMobile(1001)==null,"old mapping removed by config");
ConsumableIconCases.Run();
Console.WriteLine($"PASS equipment icons {checks}; configProbe={probe}");
