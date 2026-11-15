using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private string _sceneNpcIdentity="";
    private long _sceneNpcEpoch;
    private Button? _sceneNpcEntry;
    private VBoxContainer? _sceneNpcPanel;
    private Func<AdventureWorldState?>? _sceneNpcRead;
    private Func<AdventureWorldState,string,bool>? _sceneNpcGo;
    private static bool SceneNpcLive(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    // Native GUI handles activation/navigation first; these are not list commands.
    // Keep Space/Enter/Tab/Escape untouched, including the existing explicit Stop fallback.
    private static bool SceneNpcGameplayKey(InputEvent input)=>input is InputEventKey key&&
        key.Keycode is Key.Key0 or Key.Key1 or Key.Key2 or Key.Key3 or Key.Key4 or Key.E;
    public void ResetOrdinarySceneNpcList()
    {
        ++_sceneNpcEpoch;_sceneNpcIdentity="";_sceneNpcRead=null;_sceneNpcGo=null;
        var entry=_sceneNpcEntry;var panel=_sceneNpcPanel;_sceneNpcEntry=null;_sceneNpcPanel=null;
        if(SceneNpcLive(entry))entry!.QueueFree();
        if(SceneNpcLive(panel))panel!.QueueFree();
    }
    public void ObserveOrdinarySceneNpcList(string identity,Func<AdventureWorldState?> read,Func<AdventureWorldState,string,bool> go)
    {
        if(Page!="adventure")return;
        if(_sceneNpcIdentity!=identity)ResetOrdinarySceneNpcList();
        _sceneNpcIdentity=identity;_sceneNpcRead=read;_sceneNpcGo=go;
        if(SceneNpcLive(_sceneNpcEntry))return;
        long epoch=++_sceneNpcEpoch;
        var button=new Button{Text="NEW 场景人物",TooltipText="当前已确认可交互人物；明确选择后才前往并交谈。",FocusMode=Control.FocusModeEnum.All};
        Ui.Anchor(button,LayoutPreset.TopRight,new(-270,364),new(246,30));
        _sceneNpcEntry=button;
        button.Pressed+=()=>
        {
            if(epoch!=_sceneNpcEpoch||!ReferenceEquals(button,_sceneNpcEntry)||!SceneNpcLive(button)||!button.IsVisibleInTree()||Page!="adventure"||ModalOpen)return;
            if(_sceneNpcPanel is{} old)
            {_sceneNpcPanel=null;if(SceneNpcLive(old))old.QueueFree();return;}
            ShowOrdinarySceneNpcList(epoch,button);
        };
        button.GuiInput+=input=>
        {
            if(SceneNpcGameplayKey(input)&&epoch==_sceneNpcEpoch&&ReferenceEquals(button,_sceneNpcEntry)&&
                SceneNpcLive(button)&&button.IsVisibleInTree()&&button.HasFocus()&&Page=="adventure")button.AcceptEvent();
        };
        AddChild(button);
    }
    private void ShowOrdinarySceneNpcList(long epoch,Button entry,AdventureWorldState? shown=null,bool nearbyOnly=false,string? selectedKey=null,bool focusRefresh=false,bool staleRefresh=false,Func<bool>? installCurrent=null)
    {
        var snapshot=shown??_sceneNpcRead?.Invoke();if(snapshot is null)return;
        var rows=snapshot.Npcs.Where(n=>n.InteractionImplemented&&(!nearbyOnly||n.CanContact)).OrderBy(n=>n.Name,StringComparer.Ordinal).ThenBy(n=>n.Key,StringComparer.Ordinal).ToArray();
        var panel=new VBoxContainer{MouseFilter=Control.MouseFilterEnum.Stop};
        Ui.Anchor(panel,LayoutPreset.TopRight,new(-270,402),new(246,225));
        var title=Ui.Wrap("已确认场景人物（不是任务资格）",12,Ui.Muted);panel.AddChild(title);
        var filter=new CheckButton{Text="仅看身旁",ButtonPressed=nearbyOnly,FocusMode=Control.FocusModeEnum.All};panel.AddChild(filter);
        var refresh=new Button{Text="刷新已确认列表",TooltipText="只读取当前本地已确认缓存，不向服务器查询。",FocusMode=Control.FocusModeEnum.All};panel.AddChild(refresh);
        var count=Ui.Wrap($"上次确认 · 当前筛选 {rows.Length} 人",12,Ui.Muted);panel.AddChild(count);
        var choice=new OptionButton{CustomMinimumSize=new(246,30),FocusMode=Control.FocusModeEnum.All};
        foreach(var npc in rows)choice.AddItem(npc.Name+(npc.CanContact?" · 身旁":" · 需靠近"));
        if(rows.Length==0)choice.AddItem(nearbyOnly?"上次确认列表中没有身旁人物":"暂无已确认可交互人物");
        int selected=selectedKey is null?(rows.Length>0?0:-1):Array.FindIndex(rows,n=>n.Key==selectedKey);
        choice.Select(rows.Length==0?0:selected);choice.Disabled=rows.Length==0;panel.AddChild(choice);
        var go=new Button{Text="前往并交谈",Disabled=selected<0,FocusMode=Control.FocusModeEnum.All,
            TooltipText="复用现有靠近/交谈；不直接传送、不接取或交付。空格取消行走。"};panel.AddChild(go);
        var hint=Ui.Wrap(staleRefresh?"原选择已过期；已刷新本地确认列表，请重新明确选择。":"仅依据上次确认列表；可显式刷新本地缓存。",12,Ui.Muted);panel.AddChild(hint);
        bool Current()=>epoch==_sceneNpcEpoch&&Page=="adventure"&&ReferenceEquals(entry,_sceneNpcEntry)&&
            ReferenceEquals(panel,_sceneNpcPanel)&&SceneNpcLive(panel)&&panel.IsVisibleInTree()&&SceneNpcLive(choice)&&SceneNpcLive(go)&&SceneNpcLive(filter)&&SceneNpcLive(refresh)&&
            ReferenceEquals(panel.GetParent(),this)&&ReferenceEquals(choice.GetParent(),panel)&&ReferenceEquals(go.GetParent(),panel)&&ReferenceEquals(filter.GetParent(),panel)&&ReferenceEquals(refresh.GetParent(),panel);
        refresh.GuiInput+=input=>{if(SceneNpcGameplayKey(input)&&Current()&&refresh.HasFocus())refresh.AcceptEvent();};
        refresh.Pressed+=()=>
        {
            if(!Current()||ModalOpen)return;
            string key=choice.Selected>=0&&choice.Selected<rows.Length?rows[choice.Selected].Key:"";
            var read=_sceneNpcRead;var next=read?.Invoke();
            if(!Current()||ModalOpen||!ReferenceEquals(read,_sceneNpcRead))return;
            if(next is null){ResetOrdinarySceneNpcList();return;}
            _sceneNpcPanel=null;panel.QueueFree();
            if(epoch!=_sceneNpcEpoch||!ReferenceEquals(entry,_sceneNpcEntry)||!SceneNpcLive(entry)||Page!="adventure"||_sceneNpcPanel is not null)return;
            ShowOrdinarySceneNpcList(epoch,entry,next,nearbyOnly,key,focusRefresh:true);
        };
        filter.GuiInput+=input=>{if(SceneNpcGameplayKey(input)&&Current()&&filter.HasFocus())filter.AcceptEvent();};
        filter.Toggled+=enabled=>
        {
            if(!Current()||ModalOpen)return;
            // Preserve the key, never reinterpret an old option index in a filtered array.
            string key=choice.Selected>=0&&choice.Selected<rows.Length?rows[choice.Selected].Key:"";
            _sceneNpcPanel=null;panel.QueueFree();
            if(epoch!=_sceneNpcEpoch||!ReferenceEquals(entry,_sceneNpcEntry)||!SceneNpcLive(entry)||Page!="adventure")return;
            ShowOrdinarySceneNpcList(epoch,entry,snapshot,enabled,key);
        };
        choice.ItemSelected+=index=>{if(Current())go.Disabled=index<0||index>=rows.Length;};
        choice.GuiInput+=input=>{if(SceneNpcGameplayKey(input)&&Current()&&choice.HasFocus())choice.AcceptEvent();};
        go.GuiInput+=input=>{if(SceneNpcGameplayKey(input)&&Current()&&go.HasFocus())go.AcceptEvent();};
        var popup=choice.GetPopup();
        popup.WindowInput+=input=>
        {
            if(SceneNpcGameplayKey(input)&&Current()&&GodotObject.IsInstanceValid(popup)&&
                !popup.IsQueuedForDeletion()&&popup.Visible&&ReferenceEquals(choice.GetPopup(),popup))popup.SetInputAsHandled();
        };
        go.Pressed+=()=>
        {
            if(!Current()||go.Disabled||ModalOpen||choice.Selected<0||choice.Selected>=rows.Length)return;
            var action=_sceneNpcGo;if(action is null)return;
            string key=rows[choice.Selected].Key;var read=_sceneNpcRead;
            // Close only this local presentation before the existing movement/contact workflow.
            _sceneNpcPanel=null;panel.QueueFree();
            if(epoch!=_sceneNpcEpoch||!ReferenceEquals(entry,_sceneNpcEntry)||!SceneNpcLive(entry)||Page!="adventure")return;
            if(action(snapshot,key))return;
            // A false result only means the old projection was not handed to Approach.
            // Never retry that action. Refresh local presentation if this exact UI owner survived.
            bool Recoverable()=>epoch==_sceneNpcEpoch&&ReferenceEquals(entry,_sceneNpcEntry)&&SceneNpcLive(entry)&&entry.IsVisibleInTree()&&
                Page=="adventure"&&!ModalOpen&&_sceneNpcPanel is null&&ReferenceEquals(action,_sceneNpcGo)&&ReferenceEquals(read,_sceneNpcRead);
            if(!Recoverable())return;
            var next=read?.Invoke();
            if(!Recoverable())return;
            if(next is null){ResetOrdinarySceneNpcList();return;}
            ShowOrdinarySceneNpcList(epoch,entry,next,nearbyOnly,key,focusRefresh:true,staleRefresh:true,installCurrent:Recoverable);
        };
        if(epoch!=_sceneNpcEpoch||!ReferenceEquals(entry,_sceneNpcEntry)||!SceneNpcLive(entry)||Page!="adventure"||installCurrent?.Invoke()==false)
        {panel.QueueFree();return;}
        _sceneNpcPanel=panel;AddChild(panel);
        if(shown is not null&&Current()){if(focusRefresh)refresh.GrabFocus();else filter.GrabFocus();}
    }
}
