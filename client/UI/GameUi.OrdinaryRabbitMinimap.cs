using Godot;
using System.Globalization;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private NoviceHuntingState? _rabbitMinimapSnapshot;
    private AdventureMovementState? _rabbitMinimapMovement;
    private Vector2 _rabbitMinimapOrigin;
    private Control? _rabbitMinimapLayer;
    private long _rabbitMinimapEpoch,_rabbitMinimapSelectionEpoch;
    private (uint Character,int CharacterGeneration,int Round,int Target,string MovementSession)? _rabbitMinimapSelection;
    // Read-only projection of existing explicit basic selection, never an authority.
    public void ObserveOrdinaryRabbitMinimapSelection((uint Character,int CharacterGeneration,int Round,int Target,string MovementSession)? selection)
    {
        if(_rabbitMinimapSelection==selection)return;
        _rabbitMinimapSelection=selection;long epoch=++_rabbitMinimapSelectionEpoch;
        Callable.From(()=>
        {
            if(epoch!=_rabbitMinimapSelectionEpoch||!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion())return;
            if(_rabbitMinimapMovement is{} movement)RenderOrdinaryRabbitMinimap(movement,_rabbitMinimapOrigin);
        }).CallDeferred(); // Do not introduce synchronous tree callbacks into input/request handling.
    }
    private readonly Dictionary<(int Id,int Generation),Label> _rabbitMinimapDots=new();
    // The same authored projection is used for the self marker and this read-only overlay.
    private static (double U,double V) OrdinaryMinimapRatios(double x,double z)=>
        ((x-.25587499141693115)/(153.86099243164062-.25587499141693115),
         (z-.7290459871292114)/(92.9281997680664-.7290459871292114));
    public void ObserveOrdinaryRabbitMinimap(NoviceHuntingState? state)
    {
        // Temporary invalidation keeps the last validated HUD frame for a later matching reply.
        // Session/owner retirement must use ResetOrdinaryRabbitMinimap instead.
        if(state is null)
        {
            _rabbitMinimapSnapshot=null;
            QueueReadonlyMapEntitiesRefresh();
            HideOrdinaryRabbitMinimap(); // Retires any old render before hiding; never shows stale points.
            return;
        }
        _rabbitMinimapSnapshot=state;
        QueueReadonlyMapEntitiesRefresh();
        if(_rabbitMinimapMovement is{} movement)RenderOrdinaryRabbitMinimap(movement,_rabbitMinimapOrigin);
    }
    public void ResetOrdinaryRabbitMinimap()
    {
        ++_rabbitMinimapEpoch;++_rabbitMinimapSelectionEpoch;_rabbitMinimapSelection=null;
        var old=_rabbitMinimapLayer;
        _rabbitMinimapSnapshot=null;_rabbitMinimapMovement=null;
        _rabbitMinimapLayer=null;_rabbitMinimapDots.Clear();
        QueueReadonlyMapEntitiesRefresh();
        // Retire fields first; synchronous visibility callbacks can establish a new owner.
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())
        {old.Visible=false;if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();}
    }
    private void HideOrdinaryRabbitMinimap()
    {
        ++_rabbitMinimapEpoch;
        var old=_rabbitMinimapLayer;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.Visible=false;
    }
    private void ObserveOrdinaryRabbitMinimapFrame(AdventureMovementState movement,Vector2 origin)
    {
        _rabbitMinimapMovement=movement;_rabbitMinimapOrigin=origin;
        RenderOrdinaryRabbitMinimap(movement,origin);
    }
    private void RenderOrdinaryRabbitMinimap(AdventureMovementState movement,Vector2 origin)
    {
        long epoch=++_rabbitMinimapEpoch;long selectionEpoch=_rabbitMinimapSelectionEpoch;
        var oldLayer=_rabbitMinimapLayer;
        if(oldLayer is not null&&GodotObject.IsInstanceValid(oldLayer)&&!oldLayer.IsQueuedForDeletion())oldLayer.Visible=false;
        if(epoch!=_rabbitMinimapEpoch)return;
        if(Page!="adventure"||movement.GsMap!=100||movement.ClientMap!=10025||
            movement.CharacterId!=_hudActor||movement.CharacterGeneration!=_hudGeneration||
            !movement.Position.IsFinite||
            _hudMinimapTexture is not{} texture||!GodotObject.IsInstanceValid(texture)||texture.IsQueuedForDeletion()||
            !texture.IsInsideTree()||!texture.IsVisibleInTree()||texture.GetParent() is not Control holder)
        {ResetOrdinaryRabbitMinimap();return;}
        if(_rabbitMinimapSnapshot is not{} state)return;
        // Independently admitted streams may arrive in either order. Keep each latest
        // observation while hidden; only explicit invalidation/retirement clears the snapshot.
        if(state.CharacterId!=movement.CharacterId||state.CharacterGeneration!=movement.CharacterGeneration||
            state.MovementSession!=movement.Session||state.PositionRevision!=movement.PositionRevision||
            state.Targets.Count is <1 or >10)return;
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree();
        bool CurrentOwner()=>epoch==_rabbitMinimapEpoch&&selectionEpoch==_rabbitMinimapSelectionEpoch&&ReferenceEquals(state,_rabbitMinimapSnapshot)&&
            ReferenceEquals(movement,_rabbitMinimapMovement)&&origin==_rabbitMinimapOrigin&&
            Page=="adventure"&&state.CharacterId==_hudActor&&state.CharacterGeneration==_hudGeneration&&
            ReferenceEquals(texture,_hudMinimapTexture)&&Live(texture)&&texture.IsVisibleInTree()&&
            Live(holder)&&ReferenceEquals(texture.GetParent(),holder);
        if(!CurrentOwner())return;
        var layer=_rabbitMinimapLayer;
        bool CurrentLayer()=>CurrentOwner()&&layer is not null&&ReferenceEquals(layer,_rabbitMinimapLayer)&&
            Live(layer)&&ReferenceEquals(layer.GetParent(),holder);
        if(layer is null)
        {
            layer=new Control{Name="OrdinaryRabbitMinimap",MouseFilter=MouseFilterEnum.Ignore,Size=MinimapSize,Visible=false};
            var legend=Ui.Label("NEW兔点：最近接收，非实时",10,Colors.Green);
            legend.Name="OrdinaryRabbitMinimapLegend";
            legend.MouseFilter=MouseFilterEnum.Ignore;legend.Position=new(0,MinimapSize.Y-16);
            layer.AddChild(legend); // Complete detached content before a tree callback can take over.
            _rabbitMinimapLayer=layer;
            holder.AddChild(layer);
            if(!CurrentLayer())return;
        }
        if(!CurrentLayer())return;
        bool Selected(NoviceHuntingTarget target)=>_rabbitMinimapSelection is{} choice&&choice.Character==state.CharacterId&&
            choice.CharacterGeneration==state.CharacterGeneration&&choice.MovementSession==state.MovementSession&&
            choice.Round>1&&choice.Round==state.Practice?.Generation&&choice.Round==target.Generation&&choice.Target==target.TargetId;
        if(layer.GetNodeOrNull<Label>("OrdinaryRabbitMinimapLegend") is{} currentLegend&&Live(currentLegend))
        {
            var selectedTarget=state.Targets.FirstOrDefault(t=>Selected(t)&&t.GsMap==100&&t.ClientMap==10025&&t.Hp>0&&t.Position.IsFinite);
            string text="NEW兔点：最近接收，非实时";
            if(selectedTarget is not null)
            {
                double dx=(double)selectedTarget.Position.X-movement.Position.X,dz=(double)selectedTarget.Position.Z-movement.Position.Z;
                double distance=Math.Sqrt(dx*dx+dz*dz);
                if(double.IsFinite(distance))text="已选"+selectedTarget.TargetId+" 上次确认X/Z距 "+distance.ToString("F1",CultureInfo.InvariantCulture)+"（非实时）";
            }
            currentLegend.Text=text;
            if(!CurrentLayer()||!Live(currentLegend)||!ReferenceEquals(currentLegend.GetParent(),layer))return;
        }
        var visible=new HashSet<(int,int)>();
        foreach(var target in state.Targets)
        {
            if(target.GsMap!=100||target.ClientMap!=10025||target.Generation<=0||target.Hp<=0||!target.Position.IsFinite)continue;
            var (u,v)=OrdinaryMinimapRatios(target.Position.X,target.Position.Z);
            if(u is <0 or >1||v is <0 or >1)continue;
            var at=new Vector2((float)u*MinimapNativeTextureSize.X,(float)(1-v)*MinimapNativeTextureSize.Y)-origin;
            if(at.X<0||at.Y<0||at.X>MinimapSize.X||at.Y>MinimapSize.Y)continue;
            var key=(target.TargetId,target.Generation);visible.Add(key);
            if(!_rabbitMinimapDots.TryGetValue(key,out var dot))
            {
                dot=Ui.Label("▪"+target.TargetId,10,Colors.Green);dot.MouseFilter=MouseFilterEnum.Ignore;
                // Publish identity before AddChild can synchronously re-enter this renderer.
                _rabbitMinimapDots.Add(key,dot);layer.AddChild(dot);
                if(!CurrentLayer())return;
            }
            bool CurrentDot()=>CurrentLayer()&&Live(dot)&&ReferenceEquals(dot.GetParent(),layer)&&
                _rabbitMinimapDots.TryGetValue(key,out var now)&&ReferenceEquals(now,dot);
            if(!CurrentDot())return;
            bool selected=Selected(target);
            dot.Text=(selected?"◆":"▪")+target.TargetId+(selected?" 已选（普攻）":"");if(!CurrentDot())return;
            dot.AddThemeColorOverride("font_color",selected?Colors.Gold:Colors.Green);if(!CurrentDot())return;
            dot.Position=at;if(!CurrentDot())return;
            dot.Visible=true;if(!CurrentDot())return;
        }
        foreach(var key in _rabbitMinimapDots.Keys.Where(k=>!visible.Contains(k)).ToArray())
        {
            if(!CurrentLayer())return;
            var old=_rabbitMinimapDots[key];_rabbitMinimapDots.Remove(key);
            if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())
            {old.Visible=false;if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();}
            if(!CurrentLayer())return;
        }
        if(CurrentLayer())layer.Visible=true;
    }
}
