using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT: "+name);checks++;}
void Disposed(Action read,string name){bool rejected=false;try{read();}catch(ObjectDisposedException){rejected=true;}Check(rejected,name);}
using(var owner=New_FixedPlayerTaskConfiguration.Load())
{
 var configuration=owner.Configuration;
 Check(configuration.New_LoadPhase==New_TaskConfigurationLoadPhase.CompletedWithTable,"normal original table load completed");
 Check(configuration.GetConfiguration7e6cd4()==Recovered_PlayerTaskConfiguration.NativeSingletonAddress,"actual configuration address mapping");
 Check(ReferenceEquals(configuration,owner.Configuration),"one held instance");
 Check(configuration.Recovered_GetAccessAt7ed03c(640)==21,"real nonzero access survives loader");
 Check(configuration.Recovered_GetAccessAt7ed03c(825)==0&&configuration.Recovered_GetAccessAt7ed03c(826)==0&&configuration.Recovered_GetAccessAt7ed03c(2597)==0&&configuration.Recovered_GetAccessAt7ed03c(2598)==0,"actual prechecker key access values");
 Check(Enumerable.Range(0,5900).Count(k=>configuration.Recovered_GetAccessAt7ed03c(k)!=0)==248,"actual 248 nonzero entries, not fabricated zero config");
 Check(configuration.Recovered_GetAccessAt7ed03c(5899)==0&&configuration.Recovered_GetAccessAt7ed03c(5900)==-1&&configuration.Recovered_GetAccessAt7ed03c(65535)==-1,"listed boundary and FF reset tail");
 Check(configuration.Recovered_GetAccessAt7ed03c(-1)==-1&&configuration.Recovered_GetAccessAt7ed03c(65536)==-1,"source invalid key result");
 Check(Enumerable.Range(640*8+4,4).All(i=>configuration.ObserveRelativeByte(i)==0),"blank ClearFlag default preserves original packing");
 owner.Dispose();owner.Dispose();
 Disposed(()=>_=owner.Configuration,"retired owner rejects access");
 Disposed(()=>configuration.Recovered_GetAccessAt7ed03c(640),"same borrowed config is retired");
}
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,
 AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission)));
var actual=host.MobileTaskConfiguration;
try
{
 Check(actual is not null&&actual.New_LoadPhase==New_TaskConfigurationLoadPhase.CompletedWithTable,"real Host owns loaded configuration before listener start");
 Check(host.Port==0&&ReferenceEquals(actual,host.MobileTaskConfiguration),"no half-start and same Host instance");
 Check(actual!.Recovered_GetAccessAt7ed03c(640)==21,"Host reads original row");
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
host.DisposeAsync().AsTask().GetAwaiter().GetResult();
Disposed(()=>actual!.GetConfiguration7e6cd4(),"Host shutdown retires borrowed config exactly once");
Console.WriteLine($"PASS {checks} fixed task table and actual Host ownership checks");
