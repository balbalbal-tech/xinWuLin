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

// Independent observer. Production assemblies and BusinessMain state are not patched.
public partial class NormalLaunchProbe : Node
{
    const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic;
    BusinessMain? _business;
    int _frames;
    bool _started, _done;
    long _deadline;
    readonly bool _expected = Environment.GetEnvironmentVariable("LAUNCH_EXPECT_ENABLED") == "true";
    readonly string _rejection = Environment.GetEnvironmentVariable("LAUNCH_EXPECT_REJECT") ?? "";
    static object? Read(object o,string n) => o.GetType().GetField(n,F)!.GetValue(o);
    static string Sha(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
    static string AssemblyFile(Assembly a) => ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+a.GetName().Name+".dll");
    static string VerifiedIdentity(Assembly a) { string f=AssemblyFile(a); using var pe=new PEReader(File.OpenRead(f)); var md=pe.GetMetadataReader(); if(md.GetGuid(md.GetModuleDefinition().Mvid)!=a.ManifestModule.ModuleVersionId)throw new Exception("loaded_disk_MVID_mismatch"); return Sha(f); }
    static IEnumerable<string> Labels(Node n) { if(n is Label l) yield return l.Text; if(n is RichTextLabel r) yield return r.Text; foreach(var c in n.GetChildren()) foreach(string s in Labels(c)) yield return s; }
    public override void _Ready()
    {
        _deadline = Environment.TickCount64 + 25000;
        try {
            GD.Print("PRODUCTION_IDENTITY "+JsonSerializer.Serialize(new { ClientSha256=VerifiedIdentity(typeof(BusinessMain).Assembly), ClientPdbSha256=Sha(Path.ChangeExtension(AssemblyFile(typeof(BusinessMain).Assembly),".pdb")), SharedSha256=VerifiedIdentity(typeof(Jianxia2.Shared.AuthResult).Assembly) }));
            // Godot normally registers only the selected main assembly. Register the separately
            // referenced, unmodified production assembly so its actual res:// scripts can instantiate.
            var bridge=typeof(Node).Assembly.GetType("Godot.Bridge.ScriptManagerBridge")!;
            var lookup=bridge.GetMethod("LookupScriptsInAssembly",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!;
            lookup.Invoke(null,new object[]{typeof(BusinessMain).Assembly});
            string scene = Environment.GetEnvironmentVariable("LAUNCH_EXPORT") == "true" ? "res://BusinessExport.tscn" : "res://Business/Business.tscn";
            _business = GD.Load<PackedScene>(scene).Instantiate<BusinessMain>();
            AddChild(_business);
        } catch(Exception e) { Fail("scene_"+e.GetType().Name+":"+e.Message); }
    }
    public override void _Process(double delta)
    {
        if(_done || _business is null) return;
        try {
            if(++_frames < 3) return;
            bool rejected=(bool)Read(_business,"_worldProfileRejected")!;
            if(_rejection.Length>0) {
                if(!rejected || Read(_business,"_mobile") is not null || Read(_business,"_connection") is not null) throw new Exception("rejected_profile_created_connection");
                if(!Labels(_business).Any(x=>x.Contains(_rejection,StringComparison.Ordinal))) throw new Exception("rejection_not_visible");
                if(_frames<15 || Environment.TickCount64<_deadline-24500) return;
                Pass(new { Rejected=true, Rejection=_rejection, NetworkingCreated=false, PhysicsProcessing=_business.IsPhysicsProcessing() }); return;
            }
            if(rejected) throw new Exception("unexpected_rejected_profile");
            if(!_started) {
                _started=true;
                bool parsed=(bool)Read(_business,"_configuredEquipmentCombatLaunchEnabled")!;
                if(parsed!=_expected) throw new Exception("parsed_flag_mismatch");
                var ui=(GameUi)Read(_business,"_ui")!;
                // Invoke the existing UI event delegate, exactly the normal Authenticate subscription.
                // No new BusinessMain or Networking instance is constructed by this observer.
                var login = typeof(GameUi).GetField("Authenticate",F)!.GetValue(ui) as Action<string,string,bool> ?? throw new Exception("ui_auth_handler_missing");
                string loginPath=Environment.GetEnvironmentVariable("LAUNCH_PRIVATE_LOGIN")??"";
                string username="entryprobe01",password="notarealpassword";
                if(loginPath.Length>0) { using var p=JsonDocument.Parse(File.ReadAllBytes(loginPath)); username=p.RootElement.GetProperty("Username").GetString()!; password=p.RootElement.GetProperty("Password").GetString()!; }
                login(username,password,false);
                GD.Print("ACTUAL_UI_AUTH_TRIGGER "+JsonSerializer.Serialize(new { Export=_business.ConfiguredEquipmentCombatEnabled, Parsed=parsed, Via="existing_GameUi_Authenticate_event" }));
            }
            var mobile=Read(_business,"_mobile") as MobileBootstrapClient;
            if(mobile is not null) {
                if(mobile.EnableConfiguredWeaponCombat!=_expected) throw new Exception("actual_factory_flag_mismatch");
                bool expectedAuth=Environment.GetEnvironmentVariable("LAUNCH_REQUIRE_AUTH")=="true";
                if(expectedAuth) {
                    if(mobile.Phase==MobileBootstrapPhase.Authenticated && (bool)Read(_business,"_authenticated")!) {
                        bool accepted=(bool)Read(mobile,"_configuredCombatAccepted")!;
                        if(accepted!=_expected)throw new Exception("accepted_combat_mismatch");
                        object? offer=Read(mobile,"_configuredSourceOffer");
                        if(_expected&&offer is null)throw new Exception("source_offer_missing");
                        Pass(new { ActualNetworkingType=mobile.GetType().FullName, ActualNetworkingFlag=mobile.EnableConfiguredWeaponCombat, ActualPhase=mobile.Phase.ToString(), BusinessAuthenticated=true, CombatAccepted=accepted, SourceOfferPresent=offer is not null }); return;
                    }
                } else if(_frames>=15 && Environment.TickCount64>=_deadline-24500 && mobile.Connection.Connected) {
                    Pass(new { ActualNetworkingType=mobile.GetType().FullName, ActualNetworkingFlag=mobile.EnableConfiguredWeaponCombat, ActualPhase=mobile.Phase.ToString(), Connected=true }); return;
                }
            }
            if(Environment.GetEnvironmentVariable("LAUNCH_EXPECT_AUTH_FAILURE")=="true" && Environment.TickCount64>=_deadline-23000) {
                bool authenticated=(bool)Read(_business,"_authenticated")!;
                if(authenticated)throw new Exception("unexpected_auth_success");
                Pass(new { BusinessAuthenticated=false, AuthenticationRejected=true, NetworkingRetired=Read(_business,"_mobile") is null }); return;
            }
            if(Environment.TickCount64>_deadline) throw new Exception("observer_timeout");
        } catch(Exception e) { Fail(e.Message.Length<100?e.Message:e.GetType().Name); }
    }
    void Pass(object result) { _done=true; GD.Print("NORMAL_GODOT_ENTRY_PASS "+JsonSerializer.Serialize(result)); Finish(0); }
    async void Finish(int code) {
        if(_business is not null && GodotObject.IsInstanceValid(_business)) _business.QueueFree();
        _business=null;
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        GetTree().Quit(code);
    }
    void Fail(string code) { _done=true; GD.Print("NORMAL_GODOT_ENTRY_FAIL "+code); Finish(1); }
}
