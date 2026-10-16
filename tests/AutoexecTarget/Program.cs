using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
string data=Path.GetFullPath(args[0]);int checks=0;
void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var logout=new VerifiedPlayerLogoutEntries(Path.Combine(data,"playerlogout-root"));
var kf=new VerifiedKuafuNvnEntries(Path.Combine(data,"kuafu-nvn"));
var offline=new VerifiedOfflineLiveEntries(Path.Combine(data,"offlinelive"));
var yp=new VerifiedYpServerStartEntries(Path.Combine(data,"yp-server-start"));
var common=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
var autoexec=new VerifiedAutoexecRootEntries(Path.Combine(data,"autoexec-root"));
var qht=new VerifiedQhtConstructionEntries(Path.Combine(data,"qht"));
var death=new VerifiedPlayerDeathEntries(Path.Combine(data,"death-root"));
var reads=new List<string>();
byte[] Read(string path)
{
 Console.WriteLine("READ "+path);reads.Add(path);
 if(logout.Contains(path))return logout.Read(path);
 if(qht.Contains(path))return qht.Read(path);
 try{return death.Read(path);}catch(NotSupportedException){}
 if(kf.Contains(path))return kf.Read(path);
 if(offline.Contains(path))return offline.Read(path);
 if(yp.Contains(path))return yp.Read(path);
 try{return VerifiedTongFeastDependencyEntries.Read(Path.Combine(data,"tong-feast-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedLogoutDependencyEntries.Read(Path.Combine(data,"logout-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedEquipShopEntries.Read(Path.Combine(data,"equip-shop"),path);}catch(NotSupportedException){}
 return common.Read(path);
}
byte[] ReadBytes(byte[] path)
{
 if(autoexec.Contains(path)){Console.WriteLine("AUTO "+Convert.ToHexString(path));return autoexec.Read(path);}
 if(path.Any(b=>b>127||b==0))throw new NotSupportedException("autoexec_non_ascii_unlisted");
 return Read(System.Text.Encoding.ASCII.GetString(path));
}
if(args.Length>1)
{
 int missing=0;
 foreach(string hex in System.Text.Json.JsonSerializer.Deserialize<string[]>(File.ReadAllText(args[1]))!)
 {try{ReadBytes(Convert.FromHexString(hex));}catch(Exception e){Console.WriteLine("READER_GAP "+hex+" "+e.Message);missing++;}}
 Console.WriteLine("READER_GAPS "+missing);if(missing!=0)Environment.ExitCode=2;return;
}
var eventConfiguration=New_FixedEventConfiguration.LoadFixed(Path.Combine(data,"event-manager/online_activites.txt"));
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
using var tabs=new New_GTaskTabFileCache(Path.Combine(data,"gtask"));
using var context=new New_InitializationWithoutPlayerContext();
New_FixedLuaModuleLoader Create()
{
 var vm=New_FixedLuaModuleLoader.CreateFixedByteCatalog(ReadBytes,globals);
 vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);vm.EnableVerifiedMkTime();vm.EnableVerifiedItemPacking();vm.EnableEventConfiguration(eventConfiguration);
 return vm;
}
using var targets=new New_IsolateExternalVmTargets(Create);
var receipt=targets.Prepare(VerifiedAutoexecRootEntries.ModulePath);
Check(receipt.Module>0&&receipt.Functions.SequenceEqual(new[]{"handle_event"}),"complete original autoexec root captured by actual target owner");
Check(targets.Inspect().Single().Vm==receipt.Vm,"stable target VM/function identity");
Check(reads.Contains(@"\script\online\tong_feast\tf_head.lua")&&reads.Contains(@"\script\missions\nvn\3v3\finals.lua"),"actual tong and final dependency branches constructed");
Check(reads.Contains(@"\script\lib\bitlib.lua")&&reads.Contains(@"\script\missions\kuafu_battle\kf_head.lua"),"verified uploaded original dependencies consumed");
try{targets.Bind(Guid.NewGuid());throw new Exception("incomplete set bound");}catch(InvalidOperationException){checks++;}
targets.Dispose();try{targets.Inspect();throw new Exception("retired owner accepted");}catch(ObjectDisposedException){checks++;}
Console.WriteLine($"PASS {checks} complete autoexec target preparation checks; no registration or handler execution");
