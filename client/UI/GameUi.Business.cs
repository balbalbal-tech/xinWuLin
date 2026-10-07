using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public bool BusinessUiEnabled {get;set;}
    public event Action? BusinessOpenRequested,BusinessCloseRequested,BusinessLeaveRequested,BusinessAuthenticationCancelled;
    public event Action<BusinessDialogue,BusinessOption>? BusinessChoiceRequested;
    private BusinessActorState? _businessState;private BusinessDialogue? _businessDialogue;
    private bool _businessBusy,_businessRendering;private Label? _businessDetails,_businessLog;private Button? _businessOpen;
    private Label? _businessCharacterDetails;private ScrollContainer? _businessEventScroll;
    private readonly List<CanvasItem> _businessBackdrop=[];
    private Label? _businessPresentationStatus;
    public void SetBusinessPresentation(bool ready,string message)
    {
        foreach(var node in _businessBackdrop)if(GodotObject.IsInstanceValid(node))node.Visible=!ready;
        if(_businessPresentationStatus is not null&&GodotObject.IsInstanceValid(_businessPresentationStatus))_businessPresentationStatus.Text=message;
    }
    private readonly List<Button> _businessChoices=[];private readonly Queue<string> _businessMessages=[];
    public bool BusinessBusy=>_businessBusy;public string BusinessStatus=>_status?.Text??"";
    public string BusinessDetails=>_businessDetails?.Text??"";public string BusinessMessages=>_businessLog?.Text??"";public BusinessDialogue? BusinessDialogue=>_businessDialogue;
    public void ShowBusinessLogin(string message="")
    {
        if(WantedEnvelopeProbeOnly){Page="login";return;}
        if(AdventureUiEnabled)
        {
            ShowLogin(message); _sourceLogin!.SetText("$vsLabel","本机开发服务器");
            if(_username is not null)_username.MaxLength=32;
            if(_password is not null){_password.Secret=true;_password.MaxLength=128;}
            return;
        }
        ShowLogin();_sourceLogin!.SetVisible("$Tips",false);_sourceLogin.SetText("$vsLabel","Lua业务联机");
        if(_username is not null)_username.MaxLength=32;if(_password is not null){_password.Secret=true;_password.MaxLength=128;}
        var panel=Ui.Panel(_page,new(24,14),new(1368,72));panel.Name="BusinessLoginNotice";var box=Ui.Column(panel,0);_status=Ui.Wrap(message,18,Ui.Gold);_status.Name="BusinessLoginStatus";box.AddChild(_status);
    }
    public void ClearBusinessPassword(){if(_password is not null)_password.Text="";}
    private void ApplyBusinessCharacterRestrictions()
    {
        if(AdventureUiEnabled){ApplyAdventureCharacterRestrictions();return;}
        if(_sourceCharacterView is not { } p)return;
        p.SetVisible("Info",false);
        var details=Ui.Panel(_page,new(82,180),new(850,190));var detailBox=Ui.Column(details,12);_businessCharacterDetails=Ui.Wrap("",22,Ui.Gold);detailBox.AddChild(_businessCharacterDetails);_status=Ui.Wrap("",18,Ui.Gold);_status.Name="BusinessCharacterStatus";detailBox.AddChild(_status);RefreshBusinessCharacterDetails();
        if(_sourceActiveCharacters.Count==0){p.SetText("$RoleName","暂无角色");p.SetText("$RoleCareer","需可信导入");p.SetText("$RoleLevel","—");p.SetText("$RoleMap","—");}
        foreach(string key in new[]{"$AddNewRole","RenameBtn","DelBtn","$RecoverRole"})if(p.Component<Button>(key)is {} b){b.Disabled=true;b.TooltipText="此业务入口需停服可信导入角色；不猜原新角色初值";}
        var note=Ui.Wrap(_sourceActiveCharacters.Count==0?"账号已验证，但没有角色。请操作员停服导入显式角色档，再重新登录。":"已认证业务角色。等级、银两、地图由服务器的显式档案提供。",18,Ui.Gold);note.Name="BusinessCharacterNotice";note.Position=new(36,824);note.Size=new(1368,60);_page.AddChild(note);
    }
    private void RefreshBusinessCharacterDetails()
    {
        if(!BusinessUiEnabled||_businessCharacterDetails is null||!GodotObject.IsInstanceValid(_businessCharacterDetails))return;
        var selected=_sourceActiveCharacters.FirstOrDefault(c=>c.Id==_sourceSelectedCharacter);
        _businessCharacterDetails.Text=selected is null?"没有业务角色。\n账号已验证，请操作员停服可信导入角色后重新登录。":$"{selected.Name}  ·  等级 {selected.Level}\nGS地图：{BusinessMapName(selected.MapId)} [{selected.MapId}]\n此角色来自显式业务档案，原新角色初值不作猜测。";
    }
    private static string BusinessMapName(uint id)=>id switch{100=>"泉州",713=>"青水村",718=>"盈民村",723=>"岚岳村",_=>"待证地图"};
    public void ShowBusinessState(BusinessActorState state)
    {
        if(!BusinessUiEnabled)throw new InvalidOperationException("not_business_ui");
        if(WantedEnvelopeProbeOnly){_businessState=state;Page="business";return;}
        if(Page!="business")
        {
            ResetBusinessUi();Page="business";Ui.Clear(_page);Background(.55f);_businessBackdrop.AddRange(_page.GetChildren().OfType<CanvasItem>());_sourceLogin=null;_self=null;_snapshot=null;
            var panel=Ui.Panel(_page,new(20,20),new(460,860));var box=Ui.Column(panel,8);
            box.AddChild(Ui.Label("新武林 · 业务联机",24,Ui.Gold));box.AddChild(Ui.Wrap("真实角色与原NPC业务 · 场景仅是NEW站点展示，没有开放移动或GS地形碰撞。",16,Ui.Muted));
            _businessPresentationStatus=Ui.Wrap("当前位置没有已验证的站点展示绑定，保留真实业务状态界面",16,Ui.Gold);_businessPresentationStatus.Name="BusinessPresentationStatus";box.AddChild(_businessPresentationStatus);
            _businessDetails=Ui.Wrap("",18);_businessDetails.Name="BusinessDetails";box.AddChild(_businessDetails);
            var row=new VBoxContainer();box.AddChild(row);_businessOpen=Ui.Button("与李丰收交谈",()=>BusinessOpenRequested?.Invoke(),new(400,36));_businessOpen.Name="BusinessOpenNpc";row.AddChild(_businessOpen);
            var wanted=Ui.Button("原通缉 · 对话规则验收",()=>WantedEnterRequested?.Invoke(),new(400,36));wanted.Name="BusinessWanted";row.AddChild(wanted);
            var wantedItems=new HBoxContainer();row.AddChild(wantedItems);
            var lifecycle=Ui.Button("捕头 · 通缉任务",()=>WantedLifecycleEnterRequested?.Invoke(),new(198,36));lifecycle.Name="BusinessWantedLifecycle";wantedItems.AddChild(lifecycle);
            var warrant=Ui.Button("通缉令 · 实有物品",()=>WantedWarrantEnterRequested?.Invoke(),new(198,36));warrant.Name="BusinessWantedWarrant";wantedItems.AddChild(warrant);
            var combat=Ui.Button("NEW · 当前通缉目标",()=>WantedCombatEnterRequested?.Invoke(),new(400,36));combat.Name="BusinessWantedCombat";row.AddChild(combat);
            var recovery=Ui.Button("NEW · 手动倒地恢复",()=>WantedRecoveryEnterRequested?.Invoke(),new(400,36));recovery.Name="BusinessWantedRecovery";row.AddChild(recovery);
            var growth=Ui.Button("NEW · 手动角色成长",()=>PlayerGrowthEnterRequested?.Invoke(),new(400,36));growth.Name="BusinessPlayerGrowth";row.AddChild(growth);
            var training=Ui.Button("NEW · 双人训练回放",()=>TrainingEnterRequested?.Invoke(),new(400,36));training.Name="BusinessTraining";row.AddChild(training);
            var leave=Ui.Button("返回角色列表",()=>BusinessLeaveRequested?.Invoke(),new(400,36));leave.Name="BusinessLeave";row.AddChild(leave);var logout=Ui.Button("退出登录",()=>Logout?.Invoke(),new(400,36));logout.Name="BusinessLogout";row.AddChild(logout);
            _status=Ui.Wrap("",18,Ui.Gold);_status.Name="BusinessStatus";box.AddChild(_status);box.AddChild(Ui.Label("服务器事件",20,Ui.Jade));_businessEventScroll=new(){Name="BusinessEventScroll",CustomMinimumSize=new(0,160),SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};box.AddChild(_businessEventScroll);_businessLog=Ui.Wrap("",17,Ui.Muted);_businessLog.CustomMinimumSize=new(412,0);_businessLog.Name="BusinessEvents";_businessEventScroll.AddChild(_businessLog);
        }
        _businessState=state;string cash=state.Cash?.ToString()??"未知",counter=state.ForgetTask1941?.ToString()??"未知",recipes=state.Recipes is null?"未知":state.Recipes.Count.ToString();
        string skills=state.Skills.Count==0?"未学习":string.Join("，",state.Skills.Select(s=>$"{(s.Id==3?"桑耕":s.Id.ToString())} {s.Level}/{s.Maximum}"));
        _businessDetails!.Text=$"{state.Name} · 等级 {state.Level} · 角色 {state.CharacterId}\n{state.MapName} [GS {state.GsMap}]  原坐标 ({state.X}, {state.Y})\n银两 {cash} · 遗忘次数 {counter} · 已持有配方 {recipes}\n生活技能：{skills}\n旅行状态：{(state.TravelKnown?state.FightState==0?"和平":"战斗标志1":"未知")} · {(state.Saved?"已保存":"当前状态尚未确认保存")}\n初始化依据：{state.InitializationProvenance}";
        SetBusinessBusy(_businessBusy);if(!state.CanContactLiFengShou&&_businessDialogue is not null)CloseBusinessLocally();
    }
    public void SetBusinessBusy(bool busy)
    {
        _businessBusy=busy;if(_businessOpen is not null&&GodotObject.IsInstanceValid(_businessOpen))_businessOpen.Disabled=busy||_businessState?.CanContactLiFengShou!=true;
        for(int i=0;i<_businessChoices.Count;i++)if(GodotObject.IsInstanceValid(_businessChoices[i]))_businessChoices[i].Disabled=busy||_businessDialogue?.Options[i].Available!=true;
    }
    private static string GsText(string text)=>text.Replace("<color=green>","[00ff00]").Replace("<color=yellow>","[ffff00]").Replace("<color>","[-]");
    public void ShowBusinessDialogue(BusinessDialogue? dialogue)
    {
        if(dialogue is null){CloseBusinessLocally();return;}if(Page!="business")return;_businessRendering=true;
        try
        {
            var p=OpenRetainedPanel("LegacyNpcMainWindow","business-npc");_businessDialogue=dialogue;_businessChoices.Clear();p.Bind("$bgBtn",()=>{});
            var grid=p.Object("$selectGrid?")??throw new InvalidDataException("source_npc_grid_missing");var template=p.GridTemplate(grid)??throw new InvalidDataException("source_npc_option_missing");template.Visible=false;
            var rich=p.SetRichText("$connectLbl",GsText(dialogue.Title),"李丰收",_businessState?.Name??"");Rect2? original=p.PanelClip(grid);Rect2 bounds=original??default;float row=p.GridCell(grid).Y;
            if(rich!=null&&original is Rect2 clip)
            {
                rich.Name="BusinessDialogueText";var owner=(Control)rich.GetParent();var labelRect=SourcePrefabView.BoundsIn(rich,(Control)grid.GetParent());float bottom=grid.Position.Y+clip.End.Y,maximum=Math.Max(30,bottom-labelRect.Position.Y-17-row),shown=Math.Min(rich.Size.Y,maximum);
                var content=new Control{Name="BusinessDialogueTextContent",Position=rich.Position,MouseFilter=MouseFilterEnum.Ignore};owner.AddChild(content);rich.Reparent(content,false);rich.Position=Vector2.Zero;var scroll=p.MakeScroll(owner,new Rect2(content.Position,new Vector2(rich.Size.X,shown)),content,"BusinessNpcTextScroll");scroll.ZIndex=rich.ZIndex;scroll.ZAsRelative=false;float top=labelRect.Position.Y+shown+17-grid.Position.Y;bounds=new Rect2(clip.Position.X,top,clip.Size.X,Math.Max(0,clip.End.Y-top));
            }
            float start=bounds.Position.Y-(original?.Position.Y??0);
            for(int i=0;i<dialogue.Options.Count;i++)
            {
                var option=dialogue.Options[i];var slot=p.CloneSubtree(template,grid);slot.Position=template.Position+new Vector2(0,start+i*row);TextIn(slot,"$nameLbl",option.Text);
                var button=FirstButton(slot)??throw new InvalidDataException("source_npc_button_missing");button.Name="BusinessOption_"+i;button.TooltipText=option.UnavailableReason??option.Text;button.Pressed+=()=>{if(_businessBusy||!option.Available)return;SetBusinessBusy(true);BusinessChoiceRequested?.Invoke(dialogue,option);};_businessChoices.Add(button);
            }
            if(original is not null){var content=new Control{Name="BusinessNpcOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(content);foreach(var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray()){var pos=child.Position;child.Reparent(content,false);child.Position=pos;}p.MakeScroll(grid,bounds,content,"BusinessNpcOptionsScroll");}
            SetBusinessBusy(false);
        }
        finally{_businessRendering=false;}
    }
    private void BusinessModalClosing()
    {
        if(!BusinessUiEnabled||_section!="business-npc")return;_businessDialogue=null;_businessChoices.Clear();if(!_businessRendering)BusinessCloseRequested?.Invoke();
    }
    public void CloseBusinessLocally(){_businessRendering=true;try{CloseModal();_businessDialogue=null;_businessChoices.Clear();}finally{_businessRendering=false;}}
    public void ResetBusinessUi(){CloseBusinessLocally();_businessState=null;_businessBusy=false;_businessMessages.Clear();_businessOpen=null;_businessDetails=null;_businessLog=null;_businessEventScroll=null;_businessPresentationStatus=null;_businessBackdrop.Clear();}
    public void AddBusinessEvent(Jianxia2.Shared.BusinessEvent entry)
    {
        string message=entry.Text.Length>0?SourcePrefabView.PlainSourceText(GsText(entry.Text)):entry.Kind switch{"cash"=>$"银两变化 {entry.Value}","skill-maximum"=>$"技能上限 {entry.Value}","skill-forgotten"=>"已遗忘桑耕与持有配方","skill-learned"=>"已学习桑耕","world-changed"=>$"已抵达GS地图 {entry.Value} ({entry.X},{entry.Y})","fight-state"=>entry.Value switch{0=>"已切换和平状态0",1=>"已切换战斗状态1",_=>$"未知/未支持的战斗标志 {entry.Value}"},"party-left"=>"已执行离队步骤","interaction-cleared"=>"NPC交互已清理",_=>entry.Kind};
        if(entry.Kind=="Say"&&entry.ChoiceCount>0)return;_businessMessages.Enqueue(message);while(_businessMessages.Count>8)_businessMessages.Dequeue();if(_businessLog is not null&&GodotObject.IsInstanceValid(_businessLog)){_businessLog.Text=string.Join("\n",_businessMessages);_businessEventScroll?.SetDeferred(ScrollContainer.PropertyName.ScrollVertical,(int)_businessLog.Size.Y);}
    }
}
