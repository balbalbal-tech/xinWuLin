using Recovered.GS.Configuration;
namespace Jianxia2.BusinessScripts;

// NEW explicit startup owner. Executes the fixed original initialization once;
// it never starts the calendar or writes a synthetic today_date/history value.
internal sealed class OriginalNpcDialogueRuntime : IDisposable
{
    private sealed class ActualClock(Func<long> seconds) : TimeProvider
    {public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeSeconds(seconds());}
    private readonly Stack<IDisposable> _owned=new();
    private bool _disposed;
    internal New_FreshTaskGlobalValues Globals {get;private set;}=null!;
    internal IsolatePreExportScope Scope {get;private set;}=null!;
    internal VerifiedNpcScriptIdentity Script {get;private set;}=null!;
    private T Own<T>(T value) where T:IDisposable {_owned.Push(value);return value;}
    internal static OriginalNpcDialogueRuntime Create(string playerEventsDirectory,string runtimeDirectory,
        string realmPath,Func<long> utcSeconds,TimeZoneInfo zone,Action<string> log)
    {
        ArgumentNullException.ThrowIfNull(utcSeconds);ArgumentNullException.ThrowIfNull(zone);ArgumentNullException.ThrowIfNull(log);
        string data=Path.GetFullPath(playerEventsDirectory);
        if(!Directory.Exists(data))throw new DirectoryNotFoundException("original_npc_player_events_missing:"+data);
        var realm=New_ServerRealmConfiguration.Load(realmPath);
        if(!realm.FileLoaded)throw new InvalidDataException("original_npc_realm_not_loaded:"+realm.SourcePath);
        var owner=new OriginalNpcDialogueRuntime();
        try
        {
var autoexec=new VerifiedAutoexecRootEntries(Path.Combine(data,"autoexec-root"));
var ypPlayer=new VerifiedYpPlayerEntries(Path.Combine(data,"yp-player"));
var login=new VerifiedPlayerLoginEntries(Path.Combine(data,"playerlogin-root"));
var logout=new VerifiedPlayerLogoutEntries(Path.Combine(data,"playerlogout-root"));
var kf=new VerifiedKuafuNvnEntries(Path.Combine(data,"kuafu-nvn"));
var offline=new VerifiedOfflineLiveEntries(Path.Combine(data,"offlinelive"));
var yp=new VerifiedYpServerStartEntries(Path.Combine(data,"yp-server-start"));
var qht=new VerifiedQhtConstructionEntries(Path.Combine(data,"qht"));
var death=new VerifiedPlayerDeathEntries(Path.Combine(data,"death-root"));
var common=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
byte[] Read(string path)
{
 if(ypPlayer.Contains(path))return ypPlayer.Read(path);
 if(login.Contains(path))return login.Read(path);
 if(logout.Contains(path))return logout.Read(path);
 if(kf.Contains(path))return kf.Read(path);
 if(offline.Contains(path))return offline.Read(path);
 if(yp.Contains(path))return yp.Read(path);
 if(qht.Contains(path))return qht.Read(path);
 try{return death.Read(path);}catch(NotSupportedException){}
 try{return VerifiedTongFeastDependencyEntries.Read(Path.Combine(data,"tong-feast-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedLogoutDependencyEntries.Read(Path.Combine(data,"logout-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedEquipShopEntries.Read(Path.Combine(data,"equip-shop"),path);}catch(NotSupportedException){}
 return common.Read(path);
}

var globals=owner.Own(new New_FreshTaskGlobalValues());owner.Globals=globals;
var ini=owner.Own(new New_VnChangeIniCache(Path.Combine(data,"ini")));
var tabs=owner.Own(new New_GTaskTabFileCache(Path.Combine(data,"gtask"),Path.Combine(data,"killer")));
var context=owner.Own(new New_InitializationWithoutPlayerContext());
var startupLibraries=owner.Own(new New_OriginalStartupFunctionLibraries());
var eventConfiguration=New_FixedEventConfiguration.LoadFixed(Path.Combine(data,"event-manager","online_activites.txt"));
New_FixedLuaModuleLoader Create()
{
 var vm=New_FixedLuaModuleLoader.CreateFixedByteCatalog(path=>{
  if(autoexec.Contains(path))return autoexec.Read(path);
  if(path.Any(b=>b>127||b==0))throw new NotSupportedException("external_root_non_ascii_unlisted");
  return Read(System.Text.Encoding.ASCII.GetString(path));
 },globals,new ActualClock(utcSeconds),zone);
 try {
 vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);vm.EnableVerifiedMkTime();vm.EnableVerifiedItemPacking();
 vm.EnableRealmConfiguration(realm);vm.EnableEventConfiguration(eventConfiguration);vm.EnableOriginalStartupFunctionLibraries(startupLibraries);
 return vm;
 }catch{vm.Dispose();throw;}
}

(string Path,string[] Functions)[] contracts=
[
 (VerifiedAutoexecRootEntries.ModulePath,["handle_event"]),
 (VerifiedPlayerLoginEntries.ModulePath,["handle_event"]),
 (VerifiedPlayerLogoutEntries.ModulePath,["handle_event"]),
 (VerifiedOfflineLiveEntries.ModulePath,["handle_event"]),
 (VerifiedPlayerDeathEntries.ModulePath,["handle_event"]),
 (VerifiedYpServerStartEntries.ModulePath,["on_server_start"]),
 (VerifiedYpPlayerEntries.ModulePath,["on_player_login","on_player_logout"]),
 (VerifiedEquipShopEntries.ModulePath,["on_weekly_clear"])
];


var targets=owner.Own(new New_IsolateExternalVmTargets(Create));
foreach(var contract in contracts)targets.Prepare(contract.Path);
var phase=owner.Own(new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),runtimeDirectory,
    log,(category,message,flag)=>log($"original_npc_gslog:{category}:{flag}:{message}"),utcSeconds,zone));
var scope=owner.Own(IsolatePreExportScope.CreateOriginalInitialization(data,utcSeconds,phase,targets,log));
owner.Scope=scope;
scope.PrepareOriginalNpcTalk(data);
owner.Script=owner.Own(VerifiedNpcScriptIdentity.Load(Path.Combine(data,"npc-lifengshou"),globals));
return owner;
        }
        catch {owner.Dispose();throw;}
    }
    public void Dispose()
    {
        if(_disposed)return;
        // Stop borrowers before their shared providers. Scope also owns its phase
        // and target handles; their Dispose implementations are idempotent.
        while(_owned.TryPeek(out var value)){value.Dispose();_owned.Pop();}
        _disposed=true;
    }
}
