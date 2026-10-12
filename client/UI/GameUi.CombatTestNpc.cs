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
    private bool _combatTestNpcBusy,_combatTestTravelAvailable;
    private long _combatTestNpcRender;
    public void ResetCombatTestNpcMenu()
    {
        _combatTestNpcRender++;_combatTestNpcState=null;_combatTestNpcPanel=null;_combatTestNpcButtons.Clear();_combatTestNpcBusy=false;
        if(CombatTestNpcOpen)CloseModal();
    }
    public void SetCombatTestNpcBusy(bool busy)
    {
        _combatTestNpcBusy=busy;
        foreach(var (action,buttons) in _combatTestNpcButtons)
        {
            bool enabled=action=="close"||_combatTestNpcState?.Menu.SingleOrDefault(m=>m.Action==action)?.Enabled==true&&(action!="travel-out"||_combatTestTravelAvailable&&CombatTestTrainingPresentation.Ready(_combatTestNpcState!));
            foreach(var button in buttons)if(GodotObject.IsInstanceValid(button))
            {
                button.Disabled=action!="close"&&(busy||!enabled);
                if(action=="travel-out"&&_combatTestNpcState is{} shown)
                    button.TooltipText=CombatTestTrainingPresentation.Ready(shown)?"前往野外测试区":CombatTestTrainingPresentation.Requirements(shown);
            }
        }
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
            _combatTestNpcPanel=panel;long rendered=++_combatTestNpcRender;_combatTestNpcButtons.Clear();panel.Bind("$bgBtn",()=>{});
            var grid=panel.Object("$selectGrid?")??throw new InvalidDataException("combat_test_npc_source_grid");
            var template=panel.GridTemplate(grid)??throw new InvalidDataException("combat_test_npc_source_template");template.Visible=false;
            Rect2? clip=panel.PanelClip(grid);float row=panel.GridCell(grid).Y;
            var options=state.Menu.Select(m=>(m.Action,m.Label)).Append(("close","离开")).ToArray();
            for(int index=0;index<options.Length;index++)
            {
                var option=options[index];var slot=panel.CloneSubtree(template,grid);slot.Position=template.Position+new Vector2(0,index*row);
                TextIn(slot,"$nameLbl",option.Item2);
                var buttons=Tree(slot).OfType<Button>().ToList();
                if(buttons.Count==0)throw new InvalidDataException("combat_test_npc_source_button");
                _combatTestNpcButtons.Add(option.Item1,buttons);
                foreach(var button in buttons)
                {
                    button.Name="CombatTestNpc_"+option.Item1;button.TooltipText=option.Item2;button.MouseFilter=MouseFilterEnum.Stop;
                    button.Pressed+=()=>
                    {
                        if(rendered!=_combatTestNpcRender||!CombatTestNpcOpen||!ReferenceEquals(_sourcePanel,panel)||!ReferenceEquals(_combatTestNpcPanel,panel))return;
                        if(option.Item1=="close"){ResetCombatTestNpcMenu();CombatTestNpcCloseRequested?.Invoke();return;}
                        if(_combatTestNpcBusy||_combatTestNpcState is not{} shown||option.Item1=="travel-out"&&(!_combatTestTravelAvailable||!CombatTestTrainingPresentation.Ready(shown))||shown.Menu.SingleOrDefault(m=>m.Action==option.Item1) is not{Enabled:true})return;
                        SetCombatTestNpcBusy(true);CombatTestNpcActionRequested?.Invoke(shown,option.Item1);
                    };
                }
            }
            if(clip is{} bounds)
            {
                var content=new Control{Name="CombatTestNpcOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(content);
                foreach(var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray())
                {var position=child.Position;child.Reparent(content,false);child.Position=position;}
                var scroll=panel.MakeScroll(grid,bounds,content,"CombatTestNpcOptionsScroll");scroll.ResetVertical(0);
            }
        }
        _combatTestNpcPanel!.SetRichText("$connectLbl",GsText("这是独立测试环境。各选项由服务器分别核对并保存。\n"+CombatTestTrainingPresentation.Status(state)+"\n"+notice),"战斗测试员",actorName);
        SetCombatTestNpcBusy(busy);
    }
}
