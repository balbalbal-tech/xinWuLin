using Godot;
using System.Globalization;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private sealed record OrdinaryPositionCopyFrame(uint Character,int Generation,string Session,int GsMap,int ClientMap,double X,double Z);
    private OrdinaryPositionCopyFrame? _ordinaryPositionCopyFrame;
    private Button? _ordinaryPositionCopyButton;
    private long _ordinaryPositionCopyEpoch;
    private static bool PositionCopyLive(Node? node)=>node is not null&&GodotObject.IsInstanceValid(node)&&!node.IsQueuedForDeletion()&&node.IsInsideTree();
    private void ResetOrdinaryPositionCopy()
    {
        ++_ordinaryPositionCopyEpoch;_ordinaryPositionCopyFrame=null;
        var old=_ordinaryPositionCopyButton;_ordinaryPositionCopyButton=null;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();
    }
    // Only the accepted ordinary HUD movement stream supplies this value snapshot.
    // No map preview, predicted render position or Configured-world coordinates.
    private void ObserveOrdinaryPositionCopy(BusinessActorState actor,AdventureMovementState movement,long locationEpoch)
    {
        if(locationEpoch!=_hudLocationRenderEpoch)return;
        if(Page!="adventure"||actor.CharacterId!=_hudActor||actor.Generation!=_hudGeneration||
            movement.CharacterId!=actor.CharacterId||movement.CharacterGeneration!=actor.Generation||
            string.IsNullOrEmpty(movement.Session)||!movement.Position.IsFinite||
            !((movement.GsMap==100&&movement.ClientMap==10025)||(movement.GsMap==204&&movement.ClientMap==10007)))
        {ResetOrdinaryPositionCopy();return;}
        if(_ordinaryPositionCopyFrame is{} prior&&(prior.Character!=actor.CharacterId||prior.Generation!=actor.Generation||
            prior.Session!=movement.Session||prior.GsMap!=movement.GsMap||prior.ClientMap!=movement.ClientMap))
        {
            ResetOrdinaryPositionCopy();
            if(locationEpoch!=_hudLocationRenderEpoch||Page!="adventure"||actor.CharacterId!=_hudActor||actor.Generation!=_hudGeneration)return;
        }
        _ordinaryPositionCopyFrame=new(actor.CharacterId,actor.Generation,movement.Session,movement.GsMap,movement.ClientMap,movement.Position.X,movement.Position.Z);
        if(PositionCopyLive(_ordinaryPositionCopyButton))return;
        long epoch=++_ordinaryPositionCopyEpoch;
        var button=new Button{Text="复制位置（上次确认）",TooltipText="仅复制GS地图、客户端地图及X/Z；不发送聊天、不移动，也不表示路径可达。",MouseFilter=MouseFilterEnum.Stop};
        Ui.Anchor(button,LayoutPreset.TopRight,new(-270,326),new(246,30));
        _ordinaryPositionCopyButton=button;
        bool Current()=>epoch==_ordinaryPositionCopyEpoch&&ReferenceEquals(button,_ordinaryPositionCopyButton)&&
            PositionCopyLive(button)&&ReferenceEquals(button.GetParent(),this)&&button.IsVisibleInTree()&&Page=="adventure"&&
            _ordinaryPositionCopyFrame is{} f&&f.Character==_hudActor&&f.Generation==_hudGeneration;
        button.Pressed+=()=>
        {
            if(!Current()||button.Disabled||_ordinaryPositionCopyFrame is not{} frame)return;
            if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
            {if(Current()&&ReferenceEquals(frame,_ordinaryPositionCopyFrame))button.TooltipText="当前平台不支持剪贴板；未复制";return;}
            string text=string.Format(CultureInfo.InvariantCulture,"GS地图 {0} / 客户端地图 {1}，X={2:R}，Z={3:R}（上次确认）",frame.GsMap,frame.ClientMap,frame.X,frame.Z);
            if(!Current()||!ReferenceEquals(frame,_ordinaryPositionCopyFrame))return;
            DisplayServer.ClipboardSet(text);
            if(Current()&&ReferenceEquals(frame,_ordinaryPositionCopyFrame))button.TooltipText="已请求复制上次确认位置；未读取系统剪贴板确认。";
        };
        AddChild(button);
        // No old-frame writes after tree callbacks; retirement owns the captured button.
    }
}
