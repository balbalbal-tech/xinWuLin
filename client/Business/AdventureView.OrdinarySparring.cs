using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private OrdinarySparringState? _sparringVisualState;
    private long _sparringVisualAuthentication, _sparringVisualEpoch;
    private CanvasLayer? _sparringVisualLayer;
    private Label? _sparringVisualLabel;
    // Consumes an already admitted snapshot, never creates target/action authority.
    internal void ObserveOrdinarySparring(OrdinarySparringState? state)
    {
        if(state is null){ClearOrdinarySparring();return;}
        _sparringVisualState=state;_sparringVisualAuthentication=_binding?.Authentication??0;
        RenderOrdinarySparringVisual();
    }
    internal void ClearOrdinarySparring()
    {
        ++_sparringVisualEpoch;_sparringVisualState=null;_sparringVisualAuthentication=0;
        var old=_sparringVisualLayer;_sparringVisualLayer=null;_sparringVisualLabel=null;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())
        {
            old.GetParent()?.RemoveChild(old);
            if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();
        }
    }
    private void RenderOrdinarySparringVisual()
    {
        long epoch=++_sparringVisualEpoch;
        var state=_sparringVisualState;var binding=_binding;var movement=_latest;
        var oldLabel=_sparringVisualLabel;
        if(oldLabel is not null&&GodotObject.IsInstanceValid(oldLabel)&&!oldLabel.IsQueuedForDeletion())oldLabel.Visible=false;
        if(epoch!=_sparringVisualEpoch)return;
        if(_mobileMode||!IsReady||state is not {Saved:true,Enrolled:true,Target:{} target}||binding is null||movement is null||
            binding.Authentication!=_sparringVisualAuthentication||binding.Character!=state.CharacterId||binding.Generation!=state.Generation||
            binding.Session!=state.MovementSession||binding.GsMap!=100||binding.ClientMap!=10025||
            movement.CharacterId!=state.CharacterId||movement.CharacterGeneration!=state.Generation||movement.Session!=state.MovementSession||
            movement.GsMap!=100||movement.ClientMap!=10025||movement.PositionRevision<state.PositionRevision||
            target.Generation!=1||string.IsNullOrWhiteSpace(target.EncounterId)||target.MaxHp<=0||target.Hp<0||target.Hp>target.MaxHp||
            !double.IsFinite(target.Position.X)||!double.IsFinite(target.Position.Y)||!double.IsFinite(target.Position.Z))return;
        bool Current()=>epoch==_sparringVisualEpoch&&ReferenceEquals(state,_sparringVisualState)&&ReferenceEquals(binding,_binding)&&
            ReferenceEquals(movement,_latest)&&IsReady&&!_mobileMode&&binding.Authentication==_sparringVisualAuthentication;
        if(ScreenPoint(target.Position) is not{} point||!float.IsFinite(point.X)||!float.IsFinite(point.Y)||!Current())return;
        var layer=_sparringVisualLayer;var label=_sparringVisualLabel;
        if(layer is null||label is null)
        {
            layer=new CanvasLayer{Name="NewOrdinarySparringReadOnly",Layer=0};
            label=new Label{Name="NewOrdinarySparringMarker",MouseFilter=Control.MouseFilterEnum.Ignore,
                HorizontalAlignment=HorizontalAlignment.Center,Size=new Vector2(260,64),Visible=false};
            layer.AddChild(label);
            if(!Current()){layer.QueueFree();return;}
            _sparringVisualLayer=layer;_sparringVisualLabel=label;AddChild(layer);
        }
        bool CurrentLabel()=>Current()&&ReferenceEquals(layer,_sparringVisualLayer)&&ReferenceEquals(label,_sparringVisualLabel)&&
            GodotObject.IsInstanceValid(layer)&&!layer.IsQueuedForDeletion()&&layer.IsInsideTree()&&
            GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion()&&ReferenceEquals(label.GetParent(),layer);
        if(!CurrentLabel())return;
        label.Text=$"◇ NEW训练对手\n上次确认（非实时）HP {target.Hp}/{target.MaxHp}";
        if(!CurrentLabel())return;
        label.Position=point-new Vector2(130,64);
        if(!CurrentLabel())return;
        label.Visible=true; // No writes after a potentially reentrant visibility signal.
    }
}
