using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private AdventureWorldState? _npcMinimapSnapshot;
    private AdventureMovementState? _npcMinimapMovement;
    private Vector2 _npcMinimapOrigin;
    private Control? _npcMinimapLayer;
    private long _npcMinimapEpoch;
    private readonly Dictionary<string,Label> _npcMinimapDots=new();
    public void ObserveOrdinaryNpcMinimap(AdventureWorldState? state)
    {
        // Temporary invalidation keeps the last validated HUD frame for a later matching reply.
        // Session/owner retirement must use ResetOrdinaryNpcMinimap instead.
        if(state is null)
        {
            _npcMinimapSnapshot=null;
            QueueReadonlyMapEntitiesRefresh();
            HideOrdinaryNpcMinimap(); // Retires any old render before hiding; never shows stale points.
            return;
        }
        _npcMinimapSnapshot=state;
        QueueReadonlyMapEntitiesRefresh();
        if(_npcMinimapMovement is{} movement)RenderOrdinaryNpcMinimap(movement,_npcMinimapOrigin);
    }
    public void ResetOrdinaryNpcMinimap()
    {
        ++_npcMinimapEpoch;
        var old=_npcMinimapLayer;
        _npcMinimapSnapshot=null;_npcMinimapMovement=null;
        _npcMinimapLayer=null;_npcMinimapDots.Clear();
        QueueReadonlyMapEntitiesRefresh();
        // Retire fields first; synchronous visibility callbacks can establish a new owner.
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())
        {old.Visible=false;if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();}
    }
    private void HideOrdinaryNpcMinimap()
    {
        ++_npcMinimapEpoch;
        var old=_npcMinimapLayer;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.Visible=false;
    }
    private void ObserveOrdinaryNpcMinimapFrame(AdventureMovementState movement,Vector2 origin)
    {
        _npcMinimapMovement=movement;_npcMinimapOrigin=origin;
        RenderOrdinaryNpcMinimap(movement,origin);
    }
    private void RenderOrdinaryNpcMinimap(AdventureMovementState movement,Vector2 origin)
    {
        long epoch=++_npcMinimapEpoch;
        var oldLayer=_npcMinimapLayer;
        if(oldLayer is not null&&GodotObject.IsInstanceValid(oldLayer)&&!oldLayer.IsQueuedForDeletion())oldLayer.Visible=false;
        if(epoch!=_npcMinimapEpoch)return;
        if(Page!="adventure"||movement.GsMap!=100||movement.ClientMap!=10025||
            movement.CharacterId!=_hudActor||movement.CharacterGeneration!=_hudGeneration||
            !movement.Position.IsFinite||
            _hudMinimapTexture is not{} texture||!GodotObject.IsInstanceValid(texture)||texture.IsQueuedForDeletion()||
            !texture.IsInsideTree()||!texture.IsVisibleInTree()||texture.GetParent() is not Control holder)
        {ResetOrdinaryNpcMinimap();return;}
        if(_npcMinimapSnapshot is not{} state)return;
        // Independently admitted streams may arrive in either order. Keep each latest
        // observation while hidden; only explicit invalidation/retirement clears the snapshot.
        if(state.CharacterId!=movement.CharacterId||state.CharacterGeneration!=movement.CharacterGeneration||
            state.GsMap!=100||state.ClientMap!=10025||state.CombatTestPolicy is not null||
            state.Movement is not{} observed||observed.Session!=movement.Session||
            observed.PositionRevision!=movement.PositionRevision||observed.Position!=movement.Position)return;
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree();
        bool CurrentOwner()=>epoch==_npcMinimapEpoch&&ReferenceEquals(state,_npcMinimapSnapshot)&&
            ReferenceEquals(movement,_npcMinimapMovement)&&origin==_npcMinimapOrigin&&
            Page=="adventure"&&state.CharacterId==_hudActor&&state.CharacterGeneration==_hudGeneration&&
            ReferenceEquals(texture,_hudMinimapTexture)&&Live(texture)&&texture.IsVisibleInTree()&&
            Live(holder)&&ReferenceEquals(texture.GetParent(),holder);
        if(!CurrentOwner())return;
        var layer=_npcMinimapLayer;
        bool CurrentLayer()=>CurrentOwner()&&layer is not null&&ReferenceEquals(layer,_npcMinimapLayer)&&
            Live(layer)&&ReferenceEquals(layer.GetParent(),holder);
        if(layer is null)
        {
            layer=new Control{Name="OrdinaryNpcMinimap",MouseFilter=MouseFilterEnum.Ignore,Size=MinimapSize,Visible=false};
            var legend=Ui.Label("NPC：最近发布，非实时",10,Colors.Cyan);
            legend.MouseFilter=MouseFilterEnum.Ignore;legend.Position=new(0,MinimapSize.Y-30);
            layer.AddChild(legend); // Complete detached content before a tree callback can take over.
            _npcMinimapLayer=layer;
            holder.AddChild(layer);
            if(!CurrentLayer())return;
        }
        if(!CurrentLayer())return;
        var visible=new HashSet<string>();
        foreach(var target in state.Npcs)
        {
            if(string.IsNullOrEmpty(target.Key)||!target.Position.IsFinite)continue;
            var (u,v)=OrdinaryMinimapRatios(target.Position.X,target.Position.Z);
            if(u is <0 or >1||v is <0 or >1)continue;
            var at=new Vector2((float)u*MinimapNativeTextureSize.X,(float)(1-v)*MinimapNativeTextureSize.Y)-origin;
            if(at.X<0||at.Y<0||at.X>MinimapSize.X||at.Y>MinimapSize.Y)continue;
            var key=target.Key;visible.Add(key);
            if(!_npcMinimapDots.TryGetValue(key,out var dot))
            {
                dot=Ui.Label("◆"+target.Name,10,Colors.Cyan);dot.MouseFilter=MouseFilterEnum.Ignore;
                // Publish identity before AddChild can synchronously re-enter this renderer.
                _npcMinimapDots.Add(key,dot);layer.AddChild(dot);
                if(!CurrentLayer())return;
            }
            bool CurrentDot()=>CurrentLayer()&&Live(dot)&&ReferenceEquals(dot.GetParent(),layer)&&
                _npcMinimapDots.TryGetValue(key,out var now)&&ReferenceEquals(now,dot);
            if(!CurrentDot())return;
            dot.Text="◆"+target.Name;if(!CurrentDot())return;
            dot.Position=at;if(!CurrentDot())return;
            dot.Visible=true;if(!CurrentDot())return;
        }
        foreach(var key in _npcMinimapDots.Keys.Where(k=>!visible.Contains(k)).ToArray())
        {
            if(!CurrentLayer())return;
            var old=_npcMinimapDots[key];_npcMinimapDots.Remove(key);
            if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())
            {old.Visible=false;if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();}
            if(!CurrentLayer())return;
        }
        if(CurrentLayer())layer.Visible=true;
    }
}
