using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

// NEW test-only menu composed from the original NPC window prefab.
public partial class GameUi
{
    public event Action<CombatTestState,string>? CombatTestNpcActionRequested;
    public event Action? CombatTestNpcCloseRequested;
    public long CombatTestNavigationRevision { get; private set; }
    public bool CombatTestNpcOpen=>Page=="adventure"&&_section=="combat-test-npc"&&
        _modal is{} modal&&GodotObject.IsInstanceValid(modal)&&!modal.IsQueuedForDeletion()&&ModalOpen;
    private CombatTestState? _combatTestNpcState;
    private SourcePrefabView? _combatTestNpcPanel;
    private readonly Dictionary<string,List<Button>> _combatTestNpcButtons=[];
    private readonly Dictionary<string,Label> _combatTestNpcLabels=[];
    private bool _combatTestNpcBusy,_combatTestTravelAvailable;
    private long _combatTestNpcRender;
    private string _combatTestNpcNotice="",_combatTestNpcHeader="";
    public void ResetCombatTestNpcMenu()
    {
        ResetEquipmentDirectory();
        _combatTestNpcRender++;_combatTestNpcState=null;_combatTestNpcPanel=null;_combatTestNpcButtons.Clear();_combatTestNpcLabels.Clear();_combatTestNpcBusy=false;_combatTestNpcNotice=_combatTestNpcHeader="";
        if(CombatTestNpcOpen)CloseModal();
    }
    public void SetCombatTestNpcBusy(bool busy)
    {
        _combatTestNpcBusy=busy;
        foreach(var (action,buttons) in _combatTestNpcButtons)
        {
            var option=_combatTestNpcState?.Menu.SingleOrDefault(m=>m.Action==action);
            bool complete=option?.Code is "combat_test_already_level60" or "combat_test_already_learned" or "combat_test_appearance_weapons_already_owned" or "combat_test_configured_equipment_already_owned" or "combat_test_configured_item_already_owned" or "combat_test_configured_consumable_already_owned";
            bool enabled=action=="close"||action=="browse-equipment-directory"&&_combatTestNpcState is{MenuToken.Length:32}||option?.Enabled==true&&(action!="travel-out"||_combatTestTravelAvailable&&CombatTestTrainingPresentation.Ready(_combatTestNpcState!));
            if(option is not null&&_combatTestNpcLabels.TryGetValue(action,out var label)&&GodotObject.IsInstanceValid(label))
            {
                string text=option.Label+(complete?"（已完成）":!enabled?"（暂不可用）":"");
                if(label.Text!=text)SourcePrefabView.SetSourceText(label,text);
                label.Modulate=enabled?Colors.White:new Color(.7f,.7f,.7f);
            }
            foreach(var button in buttons)if(GodotObject.IsInstanceValid(button))
            {
                bool disabled=action!="close"&&(busy||!enabled);
                if(button.Disabled!=disabled)button.Disabled=disabled;
                string tip=complete?"此项已完成，无需重复领取。":!enabled?"此项暂不可用，请核对上方状态。":"";
                if(action=="travel-out"&&_combatTestNpcState is{} shown&&!CombatTestTrainingPresentation.Ready(shown))tip=CombatTestTrainingPresentation.Requirements(shown);
                if(button.TooltipText!=tip)button.TooltipText=tip;
            }
        }
        RefreshCombatTestNpcHeader();
    }
    public void SetCombatTestNpcNotice(string notice)
    {if(_combatTestNpcNotice==notice)return;_combatTestNpcNotice=notice;RefreshCombatTestNpcHeader();}
    private void RefreshCombatTestNpcHeader()
    {
        if(!CombatTestNpcOpen||_combatTestNpcPanel is not{} panel||!GodotObject.IsInstanceValid(panel)||panel.IsQueuedForDeletion()||_combatTestNpcState is not{} state)return;
        string message=_combatTestNpcNotice.Length>0?_combatTestNpcNotice:
            _combatTestNpcBusy?"状态正在同步，请稍候。":CombatTestTrainingPresentation.Ready(state)?"进入条件已完成，可前往野外测试区。":"先提升至60级并学习技能，再前往野外测试区。";
        string text=$"独立测试 · 等级：{state.Level} · 测试技能：{state.LearnedSkillCount} 项\n{message}\n滚轮或右侧滚动条可查看全部选项。";
        if(text==_combatTestNpcHeader)return;_combatTestNpcHeader=text;
        var rich=panel.SetRichText("$connectLbl",GsText(text));
        if(rich!=null){rich.FitContent=false;rich.Size=new(rich.Size.X,102);}
    }
    public void ShowCombatTestNpcMenu(CombatTestState state,string actorName,bool busy=false,string notice="",bool travelAvailable=false)
    {
        if(Page!="adventure"||!state.Enabled||state.Map!=100||state.NpcKey!=CombatTestContract.NpcKey)return;
        bool retain=CombatTestNpcOpen&&_combatTestNpcPanel is{} current&&GodotObject.IsInstanceValid(current)&&ReferenceEquals(current,_sourcePanel)&&
            _combatTestNpcState?.CharacterId==state.CharacterId&&_combatTestNpcState.Generation==state.Generation;
        _combatTestNpcState=state;_combatTestTravelAvailable=travelAvailable;
        if(!retain)
        {
            var panel=OpenRetainedPanel("LegacyNpcMainWindow","combat-test-npc",exclusiveTextureLifetime:true);
            _combatTestNpcPanel=panel;_combatTestNpcNotice=_combatTestNpcHeader="";long rendered=++_combatTestNpcRender;_combatTestNpcButtons.Clear();_combatTestNpcLabels.Clear();panel.Bind("$bgBtn",()=>{});
            var grid=panel.Object("$selectGrid?")??throw new InvalidDataException("combat_test_npc_source_grid");
            var template=panel.GridTemplate(grid)??throw new InvalidDataException("combat_test_npc_source_template");template.Visible=false;
            // Keep the original artwork, row collider and source font. Reserve a
            // fixed, compact header so periodic state changes cannot move a held row.
            var heading=panel.Component<Label>("$connectLbl")!;heading.AddThemeFontSizeOverride("font_size",24);
            Rect2? clip=panel.PanelClip(grid);
            if(clip is{} sourceClip)
            {
                var root=(Control)grid.GetParent();
                float top=SourcePrefabView.BoundsIn(heading,root).Position.Y+102+12-SourcePrefabView.BoundsIn(grid,root).Position.Y;
                clip=new Rect2(sourceClip.Position.X,top,sourceClip.Size.X,sourceClip.End.Y-top);
            }
            // The authored full-window background appears later in tree order.
            // Put this test-only list last for native scrollbar hit testing.
            grid.GetParent().MoveChild(grid,-1);
            float row=panel.GridCell(grid).Y;
            var options=state.Menu.Select(m=>(m.Action,m.Label)).Append(("browse-equipment-directory","查看配置装备目录（只读）")).Append(("close","离开")).ToArray();
            for(int index=0;index<options.Length;index++)
            {
                var option=options[index];var slot=panel.CloneSubtree(template,grid);slot.Position=template.Position+new Vector2(0,index*row);
                TextIn(slot,"$nameLbl",option.Item2);
                if(SourcePrefabView.ChildComponent<Label>(slot,"$nameLbl")is{} label)_combatTestNpcLabels[option.Item1]=label;
                var buttons=Tree(slot).OfType<Button>().ToList();
                if(buttons.Count==0)throw new InvalidDataException("combat_test_npc_source_button");
                _combatTestNpcButtons.Add(option.Item1,buttons);
                foreach(var button in buttons)
                {
                    button.Name="CombatTestNpc_"+option.Item1;button.TooltipText="";button.MouseFilter=MouseFilterEnum.Stop;
                    button.Pressed+=()=>
                    {
                        if(rendered!=_combatTestNpcRender||!CombatTestNpcOpen||!ReferenceEquals(_sourcePanel,panel)||!ReferenceEquals(_combatTestNpcPanel,panel))return;
                        if(option.Item1=="browse-equipment-directory"){if(!_combatTestNpcBusy)EquipmentDirectoryPageRequested?.Invoke(0,"");return;}
                        if(option.Item1=="close"){ResetCombatTestNpcMenu();CombatTestNpcCloseRequested?.Invoke();return;}
                        if(_combatTestNpcBusy||_combatTestNpcState is not{} shown||option.Item1=="travel-out"&&(!_combatTestTravelAvailable||!CombatTestTrainingPresentation.Ready(shown))||shown.Menu.SingleOrDefault(m=>m.Action==option.Item1) is not{Enabled:true})return;
                        SetCombatTestNpcNotice("正在提交“"+option.Item2+"”…");SetCombatTestNpcBusy(true);CombatTestNpcActionRequested?.Invoke(shown,option.Item1);
                    };
                }
            }
            if(clip is{} bounds)
            {
                var content=new Control{Name="CombatTestNpcOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(content);
                foreach(var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray())
                {var position=child.Position;child.Reparent(content,false);child.Position=position;}
                var scroll=panel.MakeScroll(grid,bounds,content,"CombatTestNpcOptionsScroll");scroll.ResetVertical(0);
                var bar=new VScrollBar{Name="CombatTestNpcOptionsBar",Position=new(bounds.End.X+6,bounds.Position.Y),Size=new(22,bounds.Size.Y),
                    MouseFilter=MouseFilterEnum.Stop,FocusMode=FocusModeEnum.None,ZIndex=220,ZAsRelative=false,Step=1};
                grid.AddChild(bar);
                void SyncBar(){bar.MaxValue=scroll.Maximum+scroll.Size.Y;bar.Page=scroll.Size.Y;bar.SetValueNoSignal(scroll.Offset);bar.Visible=scroll.Maximum>0;}
                scroll.Changed+=SyncBar;bar.ValueChanged+=value=>scroll.SetOffset((float)value);SyncBar();
            }
        }
        if(notice.Length>0)_combatTestNpcNotice=notice;
        SetCombatTestNpcBusy(busy);
    }
}
