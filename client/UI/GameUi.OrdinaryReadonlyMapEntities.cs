using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // Values for display only. These are never returned to a movement, task or attack controller.
    private sealed record ReadonlyMapEntity(string Id, string Text, double X, double Z, bool Npc);
    private LineEdit? _readonlyEntitySearch;
    private VBoxContainer? _readonlyEntityRows;
    private Control? _readonlyEntityLayer;
    private OptionButton? _readonlyEntityChoice;
    private Button? _readonlyEntityLocate;
    private OrdinaryReadonlyMapFrame? _readonlyEntityFrame;
    private AdventureWorldState? _readonlyEntityWorld;
    private NoviceHuntingState? _readonlyEntityRabbits;
    private Vector2 _readonlyEntitySize;
    private string _readonlyEntityFilter = "";
    private long _readonlyEntityGeneration, _readonlyEntityLocateGeneration;
    private bool _readonlyEntityRefreshQueued;
    private static bool ReadonlyEntityPoint(double x, double z)
    {
        if (!double.IsFinite(x) || !double.IsFinite(z)) return false;
        var (u,v) = OrdinaryMinimapRatios(x,z);
        return u is >= 0 and <= 1 && v is >= 0 and <= 1;
    }
    private bool ReadonlyNpcFrame(AdventureWorldState world, OrdinaryReadonlyMapFrame frame) =>
        ReferenceEquals(world, _npcMinimapSnapshot) && world.CharacterId == frame.Actor && world.CharacterGeneration == frame.Generation &&
        world.GsMap == 100 && world.ClientMap == 10025 && world.CombatTestPolicy is null && world.Movement is { } movement &&
        movement.CharacterId == frame.Actor && movement.CharacterGeneration == frame.Generation &&
        movement.GsMap == 100 && movement.ClientMap == 10025 && movement.Session == frame.Session &&
        movement.PositionRevision == frame.Revision && movement.Position.X == frame.X && movement.Position.Z == frame.Z &&
        movement.Position.IsFinite;
    private bool ReadonlyRabbitFrame(NoviceHuntingState rabbits, OrdinaryReadonlyMapFrame frame) =>
        ReferenceEquals(rabbits, _rabbitMinimapSnapshot) && rabbits.CharacterId == frame.Actor && rabbits.CharacterGeneration == frame.Generation &&
        rabbits.MovementSession == frame.Session && rabbits.PositionRevision == frame.Revision && rabbits.Targets.Count is >= 1 and <= 10;
    private ReadonlyMapEntity? ReadonlyNpcPoint(AdventureWorldState world, string key)
    {
        if (!CanOpenOrdinaryReadonlyMap() || _ordinaryReadonlyMapFrame is not { } frame || !ReadonlyNpcFrame(world,frame) || string.IsNullOrEmpty(key)) return null;
        var matching = world.Npcs.Where(n => n.Key == key).Take(2).ToArray();
        if (matching.Length != 1 || !matching[0].Position.IsFinite) return null;
        var npc = matching[0];
        return ReadonlyEntityPoint(npc.Position.X,npc.Position.Z) ? new("npc:"+key, "人物 "+npc.Name+" ["+key+"]", npc.Position.X,npc.Position.Z,true) : null;
    }
    // A caller may check while its own journal is open. Opening still requires that
    // caller to explicitly close its own UI and revalidate its business owner first.
    public bool CanPreviewOrdinaryReadonlyNpc(AdventureWorldState expectedWorld, string key) => ReadonlyNpcPoint(expectedWorld,key) is not null;
    public bool OpenOrdinaryReadonlyNpc(AdventureWorldState expectedWorld, string key)
    {
        if (ModalOpen || ReadonlyNpcPoint(expectedWorld,key) is not { } point) return false;
        var frame = _ordinaryReadonlyMapFrame;
        long expectedEpoch = _ordinaryReadonlyMapEpoch + 1, expectedNavigation = CombatTestNavigationRevision + 1;
        OpenOrdinaryReadonlyMap();
        if (_ordinaryReadonlyMapPanel is not { } panel || _ordinaryReadonlyMapEpoch != expectedEpoch || CombatTestNavigationRevision != expectedNavigation || frame != _ordinaryReadonlyMapFrame ||
            ReadonlyNpcPoint(expectedWorld,key) != point) return false;
        long epoch = _ordinaryReadonlyMapEpoch, intent = ++_readonlyEntityLocateGeneration;
        if (_ordinaryReadonlyMapScroll is not { } scroll || _ordinaryReadonlyMapCanvas is not { } canvas) return false;
        int horizontal = scroll.ScrollHorizontal, vertical = scroll.ScrollVertical;
        // True means one local display intention was queued, not that scrolling completed.
        _ = CompleteReadonlyNpcLocateAfterLayout(panel,epoch,intent,frame!,expectedWorld,key,point,scroll,canvas,horizontal,vertical);
        return true;
    }
    private async System.Threading.Tasks.Task CompleteReadonlyNpcLocateAfterLayout(Control panel,long epoch,long intent,
        OrdinaryReadonlyMapFrame frame,AdventureWorldState world,string key,ReadonlyMapEntity point,
        ScrollContainer scroll,Control canvas,int horizontal,int vertical)
    {
        // A real next process frame, as required for newly inserted scroll content;
        // CallDeferred alone is not a guarantee that container layout has completed.
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        bool Current() => GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion() &&
            intent == _readonlyEntityLocateGeneration && CurrentOrdinaryReadonlyMap(panel,epoch) &&
            frame == _ordinaryReadonlyMapFrame && ReadonlyNpcPoint(world,key) == point &&
            ReferenceEquals(scroll,_ordinaryReadonlyMapScroll) && ReferenceEquals(canvas,_ordinaryReadonlyMapCanvas) &&
            ReadonlyMapLive(scroll) && ReadonlyMapLive(canvas);
        if (!Current() || scroll.ScrollHorizontal != horizontal || scroll.ScrollVertical != vertical) return;
        // After this call begins, the explicit center consumes the intention generation.
        CenterReadonlyMapEntity(panel,epoch,point,()=>GodotObject.IsInstanceValid(this) &&
            frame == _ordinaryReadonlyMapFrame && ReadonlyNpcPoint(world,key) == point);
    }
    private void BuildReadonlyMapEntities(VBoxContainer column, Control canvas, Control panel, long epoch)
    {
        var search = new LineEdit { PlaceholderText = "搜索已确认人物/兔编号（只读）", MaxLength = 48, CustomMinimumSize = new Vector2(500,32) };
        _readonlyEntitySearch = search; column.AddChild(search);
        var rows = new VBoxContainer(); _readonlyEntityRows = rows; column.AddChild(rows);
        var layer = new Control { MouseFilter = MouseFilterEnum.Ignore }; _readonlyEntityLayer = layer; canvas.AddChild(layer);
        bool Current() => CurrentOrdinaryReadonlyMap(panel,epoch) && ReferenceEquals(search,_readonlyEntitySearch) && ReferenceEquals(rows,_readonlyEntityRows);
        search.TextChanged += _ => { if (Current()) { ++_readonlyEntityLocateGeneration; RefreshReadonlyMapEntities(); } };
    }
    private void QueueReadonlyMapEntitiesRefresh()
    {
        // Retire a queued locate immediately when either observation changes, before
        // the deferred renderer runs. This writes only a local counter.
        if (!ReferenceEquals(_readonlyEntityWorld,_npcMinimapSnapshot) || !ReferenceEquals(_readonlyEntityRabbits,_rabbitMinimapSnapshot))
            ++_readonlyEntityLocateGeneration;
        // Do not introduce new synchronous UI callbacks into accepted-world/attack processing.
        if (_readonlyEntityRefreshQueued || _ordinaryReadonlyMapPanel is not { } panel) return;
        long epoch = _ordinaryReadonlyMapEpoch;
        _readonlyEntityRefreshQueued = true;
        Callable.From(() =>
        {
            if (!CurrentOrdinaryReadonlyMap(panel,epoch)) return;
            _readonlyEntityRefreshQueued = false;
            RefreshReadonlyMapEntities();
        }).CallDeferred();
    }
    private void RefreshReadonlyMapEntities()
    {
        if (_ordinaryReadonlyMapPanel is not { } panel || !CurrentOrdinaryReadonlyMap(panel,_ordinaryReadonlyMapEpoch) ||
            _ordinaryReadonlyMapFrame is not { } frame || _ordinaryReadonlyMapCanvas is not { } canvas ||
            _readonlyEntityRows is not { } rows || _readonlyEntitySearch is not { } search || _readonlyEntityLayer is not { } layer) return;
        var world = _npcMinimapSnapshot; var rabbits = _rabbitMinimapSnapshot; string filter = search.Text.Trim(); var size = canvas.Size;
        if (frame == _readonlyEntityFrame && ReferenceEquals(world,_readonlyEntityWorld) && ReferenceEquals(rabbits,_readonlyEntityRabbits) &&
            size == _readonlyEntitySize && filter == _readonlyEntityFilter) return;
        long epoch = _ordinaryReadonlyMapEpoch, generation = ++_readonlyEntityGeneration;
        ++_readonlyEntityLocateGeneration;
        _readonlyEntityFrame = frame; _readonlyEntityWorld = world; _readonlyEntityRabbits = rabbits; _readonlyEntitySize = size; _readonlyEntityFilter = filter;
        _readonlyEntityChoice = null; _readonlyEntityLocate = null; // Retire selection before removing controls.
        bool Current() => generation == _readonlyEntityGeneration && CurrentOrdinaryReadonlyMap(panel,epoch) && frame == _ordinaryReadonlyMapFrame &&
            ReferenceEquals(world,_npcMinimapSnapshot) && ReferenceEquals(rabbits,_rabbitMinimapSnapshot) &&
            ReferenceEquals(rows,_readonlyEntityRows) && ReferenceEquals(search,_readonlyEntitySearch) && ReferenceEquals(layer,_readonlyEntityLayer) &&
            ReadonlyMapLive(rows) && ReadonlyMapLive(search) && ReadonlyMapLive(layer) && filter == search.Text.Trim() && size == canvas.Size;
        Ui.Clear(rows); if (!Current()) return;
        Ui.Clear(layer); if (!Current()) return;
        var entries = new List<ReadonlyMapEntity>();
        if (world is not null && ReadonlyNpcFrame(world,frame))
            foreach (var group in world.Npcs.Where(n=>!string.IsNullOrEmpty(n.Key)).GroupBy(n=>n.Key))
            {
                var unique = group.Take(2).ToArray();
                if (unique.Length != 1 || !unique[0].Position.IsFinite) continue;
                var npc=unique[0]; if (!ReadonlyEntityPoint(npc.Position.X,npc.Position.Z)) continue;
                entries.Add(new("npc:"+npc.Key,"人物 "+npc.Name+" ["+npc.Key+"]",npc.Position.X,npc.Position.Z,true));
            }
        if (rabbits is not null && ReadonlyRabbitFrame(rabbits,frame))
            foreach (var group in rabbits.Targets.GroupBy(t=>(t.TargetId,t.Generation)))
            {
                var unique=group.Take(2).ToArray(); if(unique.Length!=1)continue;var rabbit=unique[0];
                if(rabbit.GsMap!=100||rabbit.ClientMap!=10025||rabbit.Generation<=0||rabbit.Hp<=0||!rabbit.Position.IsFinite||
                    !ReadonlyEntityPoint(rabbit.Position.X,rabbit.Position.Z))continue;
                entries.Add(new("rabbit:"+rabbit.TargetId+":"+rabbit.Generation,"兔 "+rabbit.TargetId+"（代次 "+rabbit.Generation+"）",rabbit.Position.X,rabbit.Position.Z,false));
            }
        var shown = entries.Where(e=>filter.Length==0||e.Text.Contains(filter,StringComparison.OrdinalIgnoreCase)||e.Id.Contains(filter,StringComparison.OrdinalIgnoreCase))
            .OrderBy(e=>e.Npc?0:1).ThenBy(e=>e.Text,StringComparer.Ordinal).ToArray();
        foreach(var entry in shown)
        {
            var (u,v)=OrdinaryMinimapRatios(entry.X,entry.Z);
            var dot=Ui.Label((entry.Npc?"◆":"▪")+entry.Text,12,entry.Npc?Colors.Cyan:Colors.Green);
            dot.MouseFilter=MouseFilterEnum.Ignore;dot.Position=new Vector2((float)u*size.X,(float)(1-v)*size.Y);
            layer.AddChild(dot);if(!Current())return;
        }
        var row=Ui.Row(rows); if(!Current())return;
        var choice=new OptionButton{CustomMinimumSize=new Vector2(590,32)};
        _readonlyEntityChoice=choice;
        choice.AddItem(shown.Length==0?"没有匹配的已确认实体（不发起查询）":"请选择已确认实体 · 只读");
        foreach(var entry in shown)choice.AddItem(entry.Text);
        row.AddChild(choice);if(!Current())return;
        ReadonlyMapEntity? selected=null,pressed=null;
        Button? locate=null;
        locate=Ui.Button("仅定位所选",()=>
        {
            var intent=pressed;pressed=null;
            if(!Current()||!ReferenceEquals(choice,_readonlyEntityChoice)||!ReferenceEquals(locate,_readonlyEntityLocate)||
                intent is null||!ReferenceEquals(intent,selected))return;
            CenterReadonlyMapEntity(panel,epoch,intent,()=>Current()&&ReferenceEquals(intent,selected));
        });
        _readonlyEntityLocate=locate;locate.Disabled=true;row.AddChild(locate);if(!Current())return;
        choice.ItemSelected+=index=>
        {
            if(!Current()||!ReferenceEquals(choice,_readonlyEntityChoice)||!ReferenceEquals(locate,_readonlyEntityLocate))return;
            ++_readonlyEntityLocateGeneration;
            pressed=null;selected=index>0&&index<=shown.Length?shown[(int)index-1]:null;
            locate.Disabled=selected is null;
        };
        locate.ButtonDown+=()=>{pressed=Current()&&ReferenceEquals(locate,_readonlyEntityLocate)?selected:null;};
        locate.FocusExited+=()=>pressed=null;
        rows.AddChild(Ui.Label("最近确认位置，非实时；标记不代表可交谈、任务或攻击资格。",13,Ui.Muted));
    }
    private bool CenterReadonlyMapEntity(Control panel,long epoch,ReadonlyMapEntity point,Func<bool> current)
    {
        if(!CurrentOrdinaryReadonlyMap(panel,epoch)||!current()||_ordinaryReadonlyMapScroll is not{} scroll||_ordinaryReadonlyMapCanvas is not{} canvas)return false;
        long locate = ++_readonlyEntityLocateGeneration;
        var (u,v)=OrdinaryMinimapRatios(point.X,point.Z);
        scroll.ScrollHorizontal=Math.Max(0,(int)(u*canvas.Size.X-scroll.Size.X/2));
        if(locate!=_readonlyEntityLocateGeneration||!CurrentOrdinaryReadonlyMap(panel,epoch)||!current()||!ReferenceEquals(scroll,_ordinaryReadonlyMapScroll))return false;
        scroll.ScrollVertical=Math.Max(0,(int)((1-v)*canvas.Size.Y-scroll.Size.Y/2));
        return locate==_readonlyEntityLocateGeneration&&CurrentOrdinaryReadonlyMap(panel,epoch)&&current();
    }
    private void RetireReadonlyMapEntityFields()
    {
        ++_readonlyEntityGeneration;++_readonlyEntityLocateGeneration;_readonlyEntityRefreshQueued=false;
        _readonlyEntitySearch=null;_readonlyEntityRows=null;_readonlyEntityLayer=null;_readonlyEntityChoice=null;_readonlyEntityLocate=null;
        _readonlyEntityFrame=null;_readonlyEntityWorld=null;_readonlyEntityRabbits=null;_readonlyEntityFilter="";_readonlyEntitySize=Vector2.Zero;
    }
}
