using Godot;
using Environment = System.Environment;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.Shared;

// Independent read-only observer of the real production Business scene.
// Authentication is triggered through its existing UI event; no production facade is constructed here.
public partial class NormalLaunchProbe : Node
{
    const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
    BusinessMain? _business;
    MobileBootstrapClient? _first;
    int _frames;
    bool _started,_done;
    long _deadline;
    static bool Yes(string name)=>Environment.GetEnvironmentVariable(name)=="true";
    static string Text(string name)=>Environment.GetEnvironmentVariable(name)??"";
    readonly bool _combat=Yes("LAUNCH_EXPECT_ENABLED"),_registered=Yes("LAUNCH_EXPECT_REGISTERED"),_reconnect=Yes("LAUNCH_RECONNECT");
    readonly int _task=int.TryParse(Text("LAUNCH_EXPECT_TASK"),out int v)?v:0;
    readonly string _rejection=Text("LAUNCH_EXPECT_REJECT");
    static object? Read(object o,string n)=>o.GetType().GetField(n,F)?.GetValue(o);
    static string Sha(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    static string AssemblyFile(Assembly a)=>ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+a.GetName().Name+".dll");
    static object VerifiedIdentity(Assembly a)
    {
        string f=AssemblyFile(a),pdb=Path.ChangeExtension(f,".pdb");using var pe=new PEReader(File.OpenRead(f));var md=pe.GetMetadataReader();
        if(md.GetGuid(md.GetModuleDefinition().Mvid)!=a.ManifestModule.ModuleVersionId)throw new Exception("loaded_disk_MVID_mismatch");
        var entry=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);
        using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));var id=new BlobContentId(provider.GetMetadataReader().DebugMetadataHeader!.Id);
        if(cv.Guid!=id.Guid||entry.Stamp!=id.Stamp)throw new Exception("DLL_PDB_IDENTITY_MISMATCH");
        return new {Name=a.GetName().Name,Sha256=Sha(f),PdbSha256=Sha(pdb),Mvid=a.ManifestModule.ModuleVersionId,PdbGuid=id.Guid,PdbStamp=id.Stamp};
    }
    static IEnumerable<string> Labels(Node n){if(n is Label l)yield return l.Text;if(n is RichTextLabel r)yield return r.Text;foreach(var c in n.GetChildren())foreach(string s in Labels(c))yield return s;}
    public override void _Ready()
    {
        _deadline=Environment.TickCount64+35000;
        try{
            GD.Print("PRODUCTION_IDENTITY "+JsonSerializer.Serialize(new[]{VerifiedIdentity(typeof(BusinessMain).Assembly),VerifiedIdentity(typeof(AuthResult).Assembly)}));
            var bridge=typeof(Node).Assembly.GetType("Godot.Bridge.ScriptManagerBridge")!;
            bridge.GetMethod("LookupScriptsInAssembly",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!.Invoke(null,new object[]{typeof(BusinessMain).Assembly});
            _business=GD.Load<PackedScene>(Yes("LAUNCH_EXPORT")?"res://BusinessExport.tscn":"res://Business/Business.tscn").Instantiate<BusinessMain>();AddChild(_business);
        }catch(Exception e){Fail("scene_"+e.GetType().Name+":"+e.Message);}
    }
    public override void _Process(double delta)
    {
        if(_done||_business is null)return;
        try{
            if(++_frames<3)return;
            bool rejected=(bool)Read(_business,"_worldProfileRejected")!;
            if(_rejection.Length>0){
                if(!rejected||Read(_business,"_mobile") is not null||Read(_business,"_connection") is not null||Read(_business,"_adventure") is not null||Read(_business,"_station") is not null||Read(_business,"_mobileShownMap") is not null)throw new Exception("rejected_profile_created_connection");
                if(!Labels(_business).Any(x=>x.Contains(_rejection,StringComparison.Ordinal)))throw new Exception("rejection_not_visible:"+string.Join("|",Labels(_business)).Substring(0,Math.Min(200,string.Join("|",Labels(_business)).Length)));
                if(_business.IsPhysicsProcessing())throw new Exception("rejected_physics_enabled");
                if(_frames<20||Environment.TickCount64<_deadline-34000)return;
                Pass(new{Rejected=true,Rejection=_rejection,NetworkingCreated=false,PresentationCreated=false,PhysicsProcessing=false,Frames=_frames});return;
            }
            if(rejected)throw new Exception("unexpected_rejected_profile:"+string.Join("|",Labels(_business)));
            if(!_started){
                _started=true;
                if((bool)Read(_business,"_configuredEquipmentCombatLaunchEnabled")! != _combat)throw new Exception("parsed_combat_flag_mismatch");
                if((int)Read(_business,"_mobileTaskFlowVersion")! != _task)throw new Exception("parsed_task_version_mismatch");
                if(_task==3&&((bool)Read(_business,"_mobileBladeRootEnduranceEnabled")!||MobileSkillRuntimeConfiguration.IsInitialized))throw new Exception("task_mode_promoted_into_root_or_cost_configuration");
                var ui=(GameUi)Read(_business,"_ui")!;var login=typeof(GameUi).GetField("Authenticate",F)!.GetValue(ui) as Action<string,string,bool>??throw new Exception("ui_auth_handler_missing");
                string user="entry"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");bool register=Yes("LAUNCH_REGISTER");
                if(Text("LAUNCH_PRIVATE_LOGIN").Length>0){using var p=JsonDocument.Parse(File.ReadAllBytes(Text("LAUNCH_PRIVATE_LOGIN")));user=p.RootElement.GetProperty("Username").GetString()!;password=p.RootElement.GetProperty("Password").GetString()!;}
                login(user,password,register);GD.Print("ACTUAL_UI_AUTH_TRIGGER "+JsonSerializer.Serialize(new{Via="existing_GameUi_Authenticate_event",TaskVersion=_task,ConfiguredCombat=_combat,Register=register}));
            }
            var mobile=Read(_business,"_mobile") as MobileBootstrapClient;
            if(mobile is not null){
                if(mobile.EnableConfiguredWeaponCombat!=_combat||mobile.TaskFlowVersion!=_task)throw new Exception("actual_factory_options_mismatch");
                var registeredProperty=mobile.GetType().GetProperty("EnableRegisteredSkillTargets");
                bool actualRegistered=registeredProperty?.GetValue(mobile) as bool? ?? false;
                if(actualRegistered!=_registered)throw new Exception("actual_factory_registered_mismatch");
                if(Yes("LAUNCH_REQUIRE_AUTH")){
                    if(mobile.Phase==MobileBootstrapPhase.Authenticated&&(bool)Read(_business,"_authenticated")!){
                        if((bool)Read(mobile,"_configuredCombatAccepted")! != _combat)throw new Exception("accepted_combat_mismatch");
                        if(mobile.AcceptedTaskFlowVersion!=_task)throw new Exception("accepted_task_version_mismatch");
                        if(_task==3){
                            if(mobile.TaskFlowNpcRoles.Count!=2||mobile.TaskFlowNpcRoles[0]!=new MobileTaskNpcRole("yesou","野叟",24849,1116,4075,25)||mobile.TaskFlowNpcRoles[1]!=new MobileTaskNpcRole("weapons","武器店老板",24834,1438,4115,25))throw new Exception("shipping_npc_roles_mismatch");
                            var items=mobile.TaskItemCapabilities;
                            if(items.Count!=1||items[0] is not{Genre:0,Detail:0,Particular:10015,Name:"侠少护腕",Weight:35,GrantOnly:true,CanEquip:false,CanUse:false,CombatStatsAvailable:false})throw new Exception("shipping_task_item_capability_mismatch");
                            if(mobile.TryChooseTaskFlow(263,false))throw new Exception("unavailable263_accepted");
                        }
                        if(_reconnect&&_first is null){_first=mobile;GD.Print("INITIAL_AUTH_READY "+JsonSerializer.Serialize(new{TaskVersion=_task,Registered=actualRegistered}));return;}
                        if(_reconnect&&ReferenceEquals(_first,mobile))return;
                        Pass(new{ActualNetworkingType=mobile.GetType().FullName,TaskVersion=mobile.TaskFlowVersion,AcceptedTaskVersion=mobile.AcceptedTaskFlowVersion,ActualPhase=mobile.Phase.ToString(),BusinessAuthenticated=true,ConfiguredCombat=_combat,Registered=actualRegistered,Reconnected=_reconnect,NpcRoleCount=mobile.TaskFlowNpcRoles.Count,TaskItemCapabilityCount=mobile.TaskItemCapabilities.Count});return;
                    }
                }else if(_frames>=20&&Environment.TickCount64>=_deadline-34000&&mobile.Connection.Connected){Pass(new{TaskVersion=mobile.TaskFlowVersion,ConfiguredCombat=mobile.EnableConfiguredWeaponCombat,Registered=actualRegistered,Connected=true});return;}
            }
            if(Yes("LAUNCH_EXPECT_AUTH_FAILURE")&&Environment.TickCount64>=_deadline-32000){if((bool)Read(_business,"_authenticated")!)throw new Exception("unexpected_auth_success");Pass(new{AuthenticationRejected=true});return;}
            if(Environment.TickCount64>_deadline)throw new Exception("observer_timeout");
        }catch(Exception e){Fail(e.Message);}
    }
    void Pass(object result){_done=true;GD.Print("NORMAL_GODOT_ENTRY_PASS "+JsonSerializer.Serialize(result));Finish(0);}
    void Fail(string reason){_done=true;GD.Print("NORMAL_GODOT_ENTRY_FAIL "+reason);Finish(1);}
    async void Finish(int code){if(_business is not null&&GodotObject.IsInstanceValid(_business))_business.QueueFree();_business=null;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);GetTree().Quit(code);}
}
