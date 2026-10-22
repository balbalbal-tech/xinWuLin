using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root original-maps readonly-generated-test-save");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),fixture=Path.GetFullPath(args[2]);byte[] fixtureBytes=File.ReadAllBytes(fixture);int checks=0;
void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
byte[] Hash(string f)=>SHA256.HashData(File.ReadAllBytes(f));
for(int domain=1;domain<=2;domain++)
{
 var initial=JsonSerializer.Deserialize<OnlineState>(fixtureBytes,BusinessStore.Json)!;
 if(domain==2){initial.MobileTumoWorld=initial.MobileTumoWorld! with{Version=53,Sha256=MobileBladeRootCombatPolicy.V2EnduranceHash};foreach(uint k in initial.MobileTumoCasts!.Keys.ToArray())initial.MobileTumoCasts[k]=initial.MobileTumoCasts[k] with{Version=53};foreach(uint k in initial.MobileBladeRootCombats!.Keys.ToArray())initial.MobileBladeRootCombats[k]=initial.MobileBladeRootCombats[k] with{Version=53};}
 string save=Path.Combine(Path.GetTempPath(),"skill-mana-auth-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(save);string file=Path.Combine(save,"business-world.json");File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(initial,BusinessStore.Json));
 string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,"server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz");
 var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",maps,"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])!;
 await using(var host=new BusinessServer(new(business,save,maps,0,AdventureNavigationPath:east,MobileBootstrap:options)))
 {
  await host.StartAsync();int replacements=0;var store=(BusinessStore)typeof(BusinessServer).GetField("_store",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;store.BeforeReplace=()=>Interlocked.Increment(ref replacements);
  async Task<AuthResult> Request(ushort op,Versioned request,bool expected,string label,bool mustNotSave)
  {
   byte[] before=Hash(file);int prior=Volatile.Read(ref replacements);using var connection=new GameConnection();Check(await connection.ConnectAsync("127.0.0.1",host.Port),label+" TCP connected");await connection.SendAsync(op,(object)request);
   AuthResult? result=null;var opcodes=new List<ushort>();long deadline=Environment.TickCount64+15000;
   while(result is null&&Environment.TickCount64<deadline){while(connection.Incoming.TryDequeue(out var packet)){opcodes.Add(packet.Opcode);if(packet.Opcode==Op.AuthResult)result=WireJson.Decode<AuthResult>(packet.Payload);}await Task.Delay(2);}
   Check(result is not null,label+" actual AuthResult received");Check(result!.Success==expected,label+" admission outcome");
   if(expected)Check(result.PlayerRootCatalogVersion==(domain==1?44:45),label+" explicit actual world catalog");else Check(result.Error==MobilePlayerRootExtensionContract.UpgradeError,label+" controlled upgrade rejection");
   await Task.Delay(40);while(connection.Incoming.TryDequeue(out var trailing))opcodes.Add(trailing.Opcode);
   Check(opcodes.All(x=>x==Op.AuthResult),label+" no world/new-domain payload before selection");
   if(mustNotSave)Check(before.SequenceEqual(Hash(file))&&prior==Volatile.Read(ref replacements),label+" no durable replacement or file mutation");
   return result;
  }
  string username="mana"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
  AuthRequest Auth(int catalog)=>new(){RequestId=Guid.NewGuid().ToString("N"),Username=username,Password=password,BladeRootEndurance=true,MultiCornerPath=true,PlayerRootCatalogVersion=catalog};
  await Request(Op.AuthRegister,Auth(45),true,"domain"+domain+" register45",false);
  foreach(int catalog in new[]{44,45,0,43,46})
  {
   bool allowed=domain==1?catalog is 44 or 45:catalog==45;string label="world"+(domain==1?44:45)+"/client"+catalog;
   await Request(Op.AuthLogin,Auth(catalog),allowed,label+" login",true);
   var ticket=await Request(Op.AuthLogin,Auth(45),true,label+" resume seed",true);
   await Request(Op.AuthResume,new ResumeRequest{RequestId=Guid.NewGuid().ToString("N"),Token=ticket.Token!,BladeRootEndurance=true,MultiCornerPath=true,PlayerRootCatalogVersion=catalog},allowed,label+" resume",true);
   if(!allowed)await Request(Op.AuthRegister,Auth(catalog) with{Username="deny"+Guid.NewGuid().ToString("N")[..12]},false,label+" registration",true);
  }
  store.BeforeReplace=null;
 }
 Directory.Delete(save,true);
}
Check(fixtureBytes.SequenceEqual(File.ReadAllBytes(fixture)),"original test fixture unchanged");Console.WriteLine($"PASS {checks} real TCP auth/resume version pairing checks");
