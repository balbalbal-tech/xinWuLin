using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Native source-map/model construction with an intentionally delayed first World.
// Separate processes exercise valid source packaging and a manifest-only omission.
public partial class FactionTravelSceneReadyProbe : Node
{
    public override async void _Ready()
    {
        var view=new AdventureView();AddChild(view);int count=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);count++;GD.Print("PASS FACTION_TRAVEL_SCENE_READY "+name);}
        try
        {
            bool missing=OS.GetEnvironment("FACTION_TRAVEL_MISSING_GUIDE_MANIFEST")=="1";
            string session=new('a',32);var map=AdventureMapProfiles.Quanzhou;
            var player=new AdventurePlayerSummary{CharacterId=1,CharacterGeneration=1,Revision=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100};
            var actor=new BusinessActorState{CharacterId=1,Generation=1,Revision=1,GsMap=100,Name="就绪边界测试",Level=1,Adventure=player};
            var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,PositionRevision=1,Session=session,PolicyId=map.Policy,PolicyVersion=map.Version,NavigationSha256=map.NavigationHash,GsMap=100,ClientMap=10025,XQ16=1607*65536L,YQ16=2970*65536L,Position=new(125.556f,0,52.4006f),Destination=new(125.556f,0,52.4006f),Saved=true,Speed=4};
            var guide=new AdventureVisibleNpc(FactionTravelAssets.GuideKey,"门派接引人","npc_10041",new(77.80000305175781f,0,53.099998474121094f),180,false,true);
            var world=new AdventureWorldState{CharacterId=1,CharacterGeneration=1,Sequence=1,PolicyId=map.Policy,PolicyVersion=map.Version,NavigationSha256=map.NavigationHash,GsMap=100,ClientMap=10025,MapName="泉州",Saved=true,Self=player,Movement=movement,Npcs=[guide]};
            view.Apply(actor,movement,7,"initial");var deadline=DateTime.UtcNow.AddSeconds(120);
            while(view.Phase=="loading"){if(DateTime.UtcNow>deadline)throw new TimeoutException("actual_map_build");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
            Check(view.IsReady&&view.Map?.MapId==10025&&view.Player?.SourceMeshCount>0,"actual_geometry_and_native_player_loaded");
            Check(view.StaticTransferObjectCount==3,"three_original_static_transfers_mounted_separately");
            Check(!view.ReadyFor(movement,7,"initial"),"delayed_world_cannot_ready");
            view.ApplyWorld(world with{Movement=movement with{Session=new('b',32)}});
            Check(!view.ReadyFor(movement,7,"initial"),"wrong_world_session_cannot_ready");
            view.ApplyWorld(world with{Npcs=[]});
            Check(!view.ReadyFor(movement,7,"initial"),"world_without_required_guide_cannot_ready");
            view.ApplyWorld(world);
            if(missing)
                Check(view.Phase=="failed"&&!view.IsReady&&!view.ReadyFor(movement,7,"initial"),"native_manifest_failure_never_passes_ready");
            else
            {
                Check(view.ReadyFor(movement,7,"initial"),"required_native_guide_constructed_before_ready");
                Check(!view.ReadyFor(movement,8,"initial")&&!view.ReadyFor(movement,7,new('c',64)),"authentication_and_receipt_epoch_fenced");
            }
            view.Clear(false);Check(!view.ReadyFor(movement,7,"initial")&&view.StaticTransferObjectCount==0,"retired_view_cannot_ready_and_static_layer_cleared");
            GD.Print($"FACTION_TRAVEL_SCENE_READY_PASS checks={count} missingManifest={missing} native=true visual=false server=false");GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("FACTION_TRAVEL_SCENE_READY_FAILED "+e);GetTree().Quit(1);}
    }
}
