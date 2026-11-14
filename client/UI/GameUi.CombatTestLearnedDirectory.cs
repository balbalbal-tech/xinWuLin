using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public Func<int,int,Action?>? CombatTestPrepareDirectoryCast { get; set; }
    private Button? _combatTestDirectoryCast;
    private Action? _combatTestDirectoryCastAction;
    private SourcePrefabView? _combatTestDirectoryPanel;
    private VBoxContainer? _combatTestDirectoryBody;
    private LineEdit? _combatTestDirectorySearch;
    private OptionButton? _combatTestDirectorySkills,_combatTestDirectorySlot,_combatTestDirectoryFilter;
    private Label? _combatTestDirectoryCount;
    private long _combatTestDirectoryView;
    private SpinBox? _combatTestDirectoryLevel;
    private Label? _combatTestDirectoryText;
    private Button? _combatTestDirectoryBind;
    private Action? _combatTestDirectoryBindAction;
    private long _combatTestDirectoryEpoch=-1;
    private bool _combatTestDirectoryRendering;
    private int _combatTestDirectorySkillId;
    private void AddCombatTestLearnedDirectory(Control parent,SourcePrefabView panel)
    {
        var toggle=new Button{Name="CombatTestConfirmedDirectoryToggle",Text="服务器已确认技能目录",ToggleMode=true};
        var body=new VBoxContainer{Name="CombatTestConfirmedDirectory",Visible=false,CustomMinimumSize=new Vector2(320,0)};
        var search=new LineEdit{Name="CombatTestConfirmedSkillSearch",PlaceholderText="按技能名或GS ID筛选",MaxLength=64};
        var filter=new OptionButton{Name="CombatTestConfirmedBindableFilter"};
        filter.AddItem("全部已确认",0);filter.AddItem("有可绑定已学等级",1);filter.Select(0);
        var count=new Label{Name="CombatTestConfirmedDirectoryCount",AutowrapMode=TextServer.AutowrapMode.WordSmart};
        var skills=new OptionButton{Name="CombatTestConfirmedSkillPicker"};
        var level=new SpinBox{Name="CombatTestConfirmedSkillLevel",MinValue=1,MaxValue=1,Step=1,Prefix="等级 "};
        var slot=new OptionButton{Name="CombatTestConfirmedSkillSlot"};
        for(int i=0;i<CombatTestSkillBook.SlotCount;i++)slot.AddItem("绑定到快捷槽"+(i+1),i);
        var text=new Label{Name="CombatTestConfirmedSkillState",CustomMinimumSize=new Vector2(320,0),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=MouseFilterEnum.Ignore};
        var bind=new Button{Name="CombatTestConfirmedSkillBind",Text="绑定本地快捷槽",Disabled=true};
        var cast=new Button{Name="CombatTestConfirmedDirectCast",Text="对当前目标施放一次",Disabled=true};
        parent.AddChild(toggle);parent.AddChild(body);body.AddChild(search);body.AddChild(filter);body.AddChild(count);body.AddChild(skills);body.AddChild(level);body.AddChild(slot);body.AddChild(text);body.AddChild(bind);body.AddChild(cast);
        _combatTestDirectoryPanel=panel;_combatTestDirectoryBody=body;_combatTestDirectorySearch=search;_combatTestDirectorySkills=skills;
        _combatTestDirectoryLevel=level;_combatTestDirectorySlot=slot;_combatTestDirectoryText=text;_combatTestDirectoryBind=bind;
        _combatTestDirectoryCast=cast;
        AddCombatTestClickPreference(body,panel);
        _combatTestDirectoryFilter=filter;_combatTestDirectoryCount=count;
        _combatTestDirectoryEpoch=-1;_combatTestDirectorySkillId=0;slot.Select(0);
        bool Current()=>ReferenceEquals(_combatTestDirectoryPanel,panel)&&CombatTestPanelCurrent(panel);
        toggle.Toggled+=open=>{if(!Current())return;body.Visible=open;RefreshCombatTestLearnedDirectory();};
        search.TextChanged+=_=>{if(!Current())return;_combatTestDirectoryEpoch=-1;RefreshCombatTestLearnedDirectory();};
        filter.ItemSelected+=_=>{if(!Current()||_combatTestDirectoryRendering)return;_combatTestDirectoryEpoch=-1;RefreshCombatTestLearnedDirectory();};
        skills.ItemSelected+=_=>{if(Current()&&!_combatTestDirectoryRendering)RefreshCombatTestLearnedDirectory();};
        level.ValueChanged+=_=>{if(Current()&&!_combatTestDirectoryRendering)RefreshCombatTestLearnedDirectory();};
        slot.ItemSelected+=_=>{if(Current())RefreshCombatTestLearnedDirectory();};
        panel.TreeExiting+=()=>
        {
            if(!ReferenceEquals(_combatTestDirectoryPanel,panel))return;
            if(_combatTestDirectoryCastAction is{} castAction)cast.Pressed-=castAction;
            _combatTestDirectoryCast=null;_combatTestDirectoryCastAction=null;
            if(_combatTestDirectoryBindAction is{} action)bind.Pressed-=action;
            _combatTestDirectoryPanel=null;_combatTestDirectoryBody=null;_combatTestDirectorySearch=null;_combatTestDirectorySkills=null;
            _combatTestDirectoryLevel=null;_combatTestDirectorySlot=null;_combatTestDirectoryText=null;_combatTestDirectoryBind=null;_combatTestDirectoryBindAction=null;
            _combatTestDirectoryFilter=null;_combatTestDirectoryCount=null;
            _combatTestDirectoryEpoch=-1;_combatTestDirectorySkillId=0;
        };
        RefreshCombatTestLearnedDirectory();
    }
    private void RefreshCombatTestLearnedDirectory()
    {
        if(_combatTestDirectoryRendering||_combatTestDirectoryPanel is not{} panel||!CombatTestPanelCurrent(panel)||
            _combatTestDirectoryBody is not{} body||!GodotObject.IsInstanceValid(body)||
            _combatTestDirectoryFilter is not{} filter||_combatTestDirectoryCount is not{} count||
            _combatTestDirectorySearch is not{} search||_combatTestDirectorySkills is not{} skills||
            _combatTestDirectoryLevel is not{} level||_combatTestDirectorySlot is not{} slot||
            _combatTestDirectoryCast is not{} cast||
            _combatTestDirectoryText is not{} text||_combatTestDirectoryBind is not{} button)return;
        if(_combatTestDirectoryBindAction is{} old)button.Pressed-=old;_combatTestDirectoryBindAction=null;button.Disabled=true;
        if(_combatTestDirectoryCastAction is{} oldCast)cast.Pressed-=oldCast;_combatTestDirectoryCastAction=null;cast.Disabled=true;
        long view=++_combatTestDirectoryView;
        _combatTestDirectoryRendering=true;
        try
        {
            bool available=CombatTestSkillsAvailable;
            if(!available){count.Text="等待已确认技能；无可操作目录。";skills.Clear();_combatTestDirectoryEpoch=-1;_combatTestDirectorySkillId=0;}
            else if(_combatTestDirectoryEpoch!=_combatTestSkillBook.Epoch)
            {
                int previous=_combatTestDirectorySkillId;skills.Clear();
                var matching=CombatTestLearnedDirectory.Rows(_combatTestSkillBook.Snapshot,search.Text);
                int bindable=matching.Count(CombatTestLearnedDirectory.HasBindableLevel);
                var rows=filter.Selected==1?matching.Where(CombatTestLearnedDirectory.HasBindableLevel).ToArray():matching;
                count.Text="搜索匹配 "+matching.Count+" 项；含可绑定已学等级 "+bindable+" 项；显示 "+rows.Count+" 项。可绑定不等于当前可施放。";
                foreach(var row in rows)
                    skills.AddItem("GS"+row.SkillId+" · "+row.Name+" · 已学"+row.Level+"级",row.SkillId);
                int selected=skills.GetItemIndex(previous);skills.Select(selected>=0?selected:skills.ItemCount>0?0:-1);
                _combatTestDirectoryEpoch=_combatTestSkillBook.Epoch;
            }
            int id=skills.Selected>=0?skills.GetItemId(skills.Selected):0;
            var skill=available?_combatTestSkillBook.Skill(id):null;
            bool changed=id!=_combatTestDirectorySkillId;_combatTestDirectorySkillId=id;
            level.MaxValue=Math.Max(1,skill?.Level??1);
            if(changed)level.Value=Math.Min(skill?.Level??1,skill?.MaximumExecutableLevel??1);
            skills.Disabled=!available||skills.ItemCount==0;level.Editable=available&&skill is not null;slot.Disabled=!available;
            if(skill is null){RefreshCombatTestClickPreference(panel,null,0,_combatTestSkillBook.Epoch,view);text.Text=available?"没有匹配的已确认技能；不会从原版目录补造已学项。":"等待当前角色技能同步；目录不可操作。";return;}
            int selectedLevel=(int)level.Value,selectedSlot=slot.Selected;long epoch=_combatTestSkillBook.Epoch;
            RefreshCombatTestClickPreference(panel,skill,selectedLevel,epoch,view);
            var previousBinding=selectedSlot>=0&&selectedSlot<CombatTestSkillBook.SlotCount?_combatTestSkillBook.Bindings[selectedSlot]:null;
            text.Text="服务器已学："+skill.Name+"（GS"+id+"）\n"+CombatTestExecutionText(skill)+"\n"+CombatTestIconDescription(skill)+
                "\n文字目录不是原版技能槽；绑定仅本会话，不等于当前可施放，不取消已发操作。";
            button.Text=previousBinding is null?"绑定到本地槽"+(selectedSlot+1):"替换本地槽"+(selectedSlot+1)+"（原GS"+previousBinding.SkillId+" / "+previousBinding.Level+"级）";
            button.Disabled=selectedSlot<0||level.Value!=selectedLevel||!CombatTestLearnedDirectory.CanBind(skill,selectedLevel);
            cast.Disabled=CombatTestPrepareDirectoryCast is null||_combatTestSkillBook.Pending||
                level.Value!=selectedLevel||!CombatTestLearnedDirectory.CanCastAtCurrentTarget(skill,selectedLevel);
            if(!cast.Disabled)
            {
                Action direct=()=>
                {
                    if(view!=_combatTestDirectoryView||!ReferenceEquals(_combatTestDirectoryPanel,panel)||
                        !CombatTestPanelEpoch(panel,epoch)||!ReferenceEquals(_combatTestDirectoryCast,cast)||
                        !body.IsVisibleInTree()||!cast.IsVisibleInTree()||cast.Disabled||_combatTestSkillBook.Pending||
                        skills.Selected<0||skills.GetItemId(skills.Selected)!=id||level.Value!=selectedLevel)return;
                    var dispatch=CombatTestPrepareDirectoryCast?.Invoke(id,selectedLevel);
                    if(dispatch is null)return;
                    CloseModal();
                    if(view==_combatTestDirectoryView&&epoch==_combatTestSkillBook.Epoch&&!ModalOpen&&
                        _combatTestSkillBook.Ready&&!_combatTestSkillBook.Pending)dispatch();
                };
                _combatTestDirectoryCastAction=direct;cast.Pressed+=direct;
            }
            if(button.Disabled)return;
            Action bind=()=>
            {
                if(view!=_combatTestDirectoryView||!ReferenceEquals(_combatTestDirectoryPanel,panel)||!CombatTestPanelEpoch(panel,epoch)||
                    !ReferenceEquals(_combatTestDirectoryBind,button)||!body.IsVisibleInTree()||!button.IsVisibleInTree()||button.Disabled||
                    skills.Selected<0||skills.GetItemId(skills.Selected)!=id||level.Value!=selectedLevel||slot.Selected!=selectedSlot||
                    !CombatTestLearnedDirectory.Bind(_combatTestSkillBook,epoch,id,selectedLevel,selectedSlot,previousBinding))return;
                RefreshCombatTestSkillsHud();
            };
            _combatTestDirectoryBindAction=bind;button.Pressed+=bind;
        }
        finally{_combatTestDirectoryRendering=false;}
    }
}
