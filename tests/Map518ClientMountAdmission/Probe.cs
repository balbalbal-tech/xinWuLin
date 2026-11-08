using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 public override async void _Ready()
 {
  NewConfiguredWorldMain? main=null;
  try
  {
   int checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
   var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(System.IO.File.ReadAllBytes(ProjectSettings.GlobalizePath("res://maps.json")),NewConfiguredWorldContract.Json)!;
   string selection=ProjectSettings.GlobalizePath("res://selection.json");_=NewConfiguredMapSourceContracts.Load(selection);
   var options=new NewConfiguredWorldClientOptions(ProjectSettings.GlobalizePath("res://maps.json"),"/unused/population","/unused/token",9007){SourceContracts=selection};
   main=new NewConfiguredWorldMain(); // Deliberately not added to the tree: _Ready/connect/UI never execute.
   Check(!main.IsInsideTree(),"Main remains outside tree and Ready path");
   var type=typeof(NewConfiguredWorldMain);Check(type.Assembly==GetType().Assembly&&typeof(NewConfiguredWorldClientOptions).Assembly==GetType().Assembly,"actual new Main/options assembly");
   void Set(string name,object value)=>type.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(main,value);
   void Reject(string code)
   {
    bool rejected=false;try{type.GetMethod("Mount",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(main,null);}
    catch(TargetInvocationException e)when(e.InnerException is System.IO.InvalidDataException){rejected=e.InnerException.Message==code;}
    Check(rejected,"exact real Mount rejection "+code);
   }
   Set("configuration",config);Set("options",options);Set("position",new NewConfiguredWorldPosition(518,1000518,1,1,26.525400161743164,35.26380157470703));Set("playable",new HashSet<uint>{1});
   Reject("configured_world_assets_not_admitted");Check(main.GetChildCount()==0,"unadvertised518 creates no candidate");
   Set("playable",new HashSet<uint>{1,518});Reject("configured_world_navigation_runtime_unavailable");Check(main.GetChildCount()==0,"false server advertisement cannot open518");
   var map1=config.Maps.Single(m=>m.ClientMapId==1);Set("position",new NewConfiguredWorldPosition(1,1000001,1,1,map1.EntryX!.Value,map1.EntryZ!.Value));Set("navigationIdentities",new Dictionary<uint,string>());
   Reject("configured_world_navigation_identity_missing");
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(main.GetChildCount()==0,"failed optional mount candidate cleaned");Check(type.GetField("world",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(main) is null,"no world installed");Check(!(bool)type.GetField("ready",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(main)!,"not ready after rejection");
   main.Free();main=null;GD.Print(JsonSerializer.Serialize(new{status="PASS_ACTUAL_MAIN_MOUNT_ADMISSION_NOT_OPEN",checks,map518Opened=false,positiveMapMounted=false,mainReadyInvoked=false,visualAcceptance=false}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);main?.Free();GetTree().Quit(1);}
 }
}
