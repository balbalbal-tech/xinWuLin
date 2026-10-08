using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _sourceCharacterView;
    private IReadOnlyList<CharacterSummary> _sourceActiveCharacters=[],_sourceArchivedCharacters=[];
    private string _sourceAccountName="",_sourceCreateClass="sword",_sourceCreateGender="male";
    private uint _sourceSelectedCharacter,_sourceCreateAppearance=1011;
    private bool _sourceShowArchived;
    private LineEdit? _sourceCreateName;
    private readonly Dictionary<uint,Control> _sourceCharacterSlots=[];
    private void ShowSourceCharacters(IReadOnlyList<CharacterSummary> active,string account,IReadOnlyList<CharacterSummary>? archived)
    {
        Page="characters";_adventureCreatorOpen=false;CloseModal();HideSourceLoading();_self=null;_snapshot=null;_knownMap=0;ResetCatalogs();_sourceActiveCharacters=active.ToArray();_sourceArchivedCharacters=archived?.ToArray()??[];_sourceAccountName=account;_sourceShowArchived=false;
        if(!BusinessUiEnabled&&active.Count==0&&_sourceArchivedCharacters.Count==0)OpenSourceCharacterCreator();else BuildSourceCharacterSelector();
        if(BusinessUiEnabled)ApplyBusinessCharacterRestrictions();
    }
    private SourcePrefabView OpenSourceCharacterPage(string form)
    {
        _roleBagIdentity=null;CloseModal();if(_sourceNotice!=null&&GodotObject.IsInstanceValid(_sourceNotice))_sourceNotice.Visible=false;Ui.Clear(_page);_sourceHud=null;_sourceLogin=null;_sourceCreateName=null;_sourceRolePreview=null;_sourceCharacterSlots.Clear();
        var view=SourcePrefabView.Create(_page,form);_sourceCharacterView=view;
        view.TreeExiting+=()=>{if(ReferenceEquals(_sourceCharacterView,view)){_sourceRolePreview=null;_sourceCharacterView=null;}};
        view.ShowRoot();_status=new Label{Name="ServerCharacterStatus",Visible=false};_page.AddChild(_status);return view;
    }
    private string SourceCharacterCareer(CharacterSummary character)=>BusinessUiEnabled?(character.Archetype=="adventure"?"未入门派":"业务角色"):UnityRuntimeEnabled?"少林俗家":ClassName(character.Archetype);
    private void BuildSourceCharacterSelector()
    {
        var p=OpenSourceCharacterPage("LegacyRoleSelectorForm");var characters=_sourceShowArchived?_sourceArchivedCharacters:_sourceActiveCharacters;
        if(!characters.Any(c=>c.Id==_sourceSelectedCharacter))_sourceSelectedCharacter=characters.FirstOrDefault()?.Id??0;
        p.SetText("lisu_title",_sourceShowArchived?"封存角色":"选择角色");p.SetVisible("Info",characters.Count>0);p.SetVisible("RolePhoto",false);
        p.SetVisible("$RemoveRole",false);p.SetVisible("RenameBtn",!_sourceShowArchived&&_sourceArchivedCharacters.Count>0);p.SetVisible("DelBtn",!_sourceShowArchived&&characters.Count>0);p.SetVisible("$RecoverRole",_sourceShowArchived);p.SetVisible("$ReturnBtn",!_sourceShowArchived);p.SetVisible("$EnterGameBtn",!_sourceShowArchived);
        SourceCaption(p,"$AddNewRole",_sourceShowArchived?"返回活动角色":"新建人物");SourceCaption(p,"RenameBtn","封存列表");SourceCaption(p,"DelBtn","封存角色");SourceCaption(p,"$RecoverRole","恢复角色");
        if(p.Object("$itemGrid?")is {} grid&&p.GridTemplate(grid)is {} template)
        {
            template.Visible=false;var cell=p.GridCell(grid);int i=0;
            foreach(var character in characters)
            {
                var slot=p.CloneSubtree(template,grid);slot.Position=template.Position+new Vector2(0,i++*cell.Y);_sourceCharacterSlots[character.Id]=slot;
                VisibleIn(slot,"$createRole",false);TextIn(slot,"$roleName",character.Name);TextIn(slot,"$clsName",SourceCharacterCareer(character));TextIn(slot,"$lv",character.Level.ToString());TextIn(slot,"$createTime",_sourceShowArchived?"存档保留":"");TextIn(slot,"$index",i.ToString());
                foreach(var unused in Tree(slot).OfType<Button>())unused.MouseFilter=MouseFilterEnum.Ignore;
                ArrangeCharacterSlot(slot);
                if(FirstButton(slot)is {} button){uint id=character.Id;button.Name="SelectCharacter_"+id;button.TooltipText=character.Name+" · "+SourceCharacterCareer(character)+"\n点击选中，再用原进入/封存按钮操作";button.Pressed+=()=>SelectSourceCharacter(id);}
            }
            var clipRect=p.PanelClip(grid);var content=p.ClipPanel(grid);
            if(clipRect is Rect2 bounds&&content.GetParent()is Control clip)
            {
                Vector2 origin=content.Position;float lastBottom=characters.Count==0?0:template.Position.Y+(characters.Count-1)*cell.Y+cell.Y/2;float maxOffset=Math.Max(0,lastBottom-bounds.End.Y);float offset=0;clip.MouseFilter=MouseFilterEnum.Stop;
                clip.GuiInput+=e=>{if(e is InputEventMouseButton{Pressed:true}m&&m.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp){offset=Math.Clamp(offset+(m.ButtonIndex==MouseButton.WheelDown?cell.Y:-cell.Y),0,maxOffset);content.Position=origin-new Vector2(0,offset);clip.AcceptEvent();}};
            }
        }
        var enter=p.Bind("$EnterGameBtn",()=>{if(_sourceShowArchived||_sourceSelectedCharacter==0)return;Request?.Invoke(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=_sourceSelectedCharacter});},"EnterSelectedCharacter");if(enter!=null)enter.Disabled=characters.Count==0;
        p.Bind("$ReturnBtn",()=>Logout?.Invoke(),"CharacterLogoutButton");
        var create=p.Bind("$AddNewRole",()=>{if(_sourceShowArchived){_sourceShowArchived=false;BuildSourceCharacterSelector();}else OpenSourceCharacterCreator();},"OpenCharacterCreate");if(create!=null)create.Disabled=!_sourceShowArchived&&_sourceActiveCharacters.Count>=4;
        p.Bind("RenameBtn",()=>{_sourceShowArchived=true;BuildSourceCharacterSelector();},"OpenArchivedCharacters");
        p.Bind("DelBtn",()=>{var selected=_sourceActiveCharacters.FirstOrDefault(c=>c.Id==_sourceSelectedCharacter);if(selected!=null)ShowCharacterLifecycle(selected,false);},"ArchiveSelectedCharacter");
        var recover=p.Bind("$RecoverRole",()=>{var selected=_sourceArchivedCharacters.FirstOrDefault(c=>c.Id==_sourceSelectedCharacter);if(selected!=null)ShowCharacterLifecycle(selected,true);},"RestoreSelectedCharacter");if(recover!=null)recover.Disabled=characters.Count==0||_sourceActiveCharacters.Count>=4;
        ArrangeCharacterDetails(p);
        SelectSourceCharacter(_sourceSelectedCharacter);
    }
    private void SelectSourceCharacter(uint id)
    {
        var p=_sourceCharacterView;if(p==null)return;var characters=_sourceShowArchived?_sourceArchivedCharacters:_sourceActiveCharacters;var selected=characters.FirstOrDefault(c=>c.Id==id);if(selected==null)return;_sourceSelectedCharacter=id;
        // In this prefab $select is nested inside $unselect. Keep its original
        // base frame visible and toggle only the selected overlay.
        foreach(var (key,slot)in _sourceCharacterSlots){VisibleIn(slot,"$unselect",true);VisibleIn(slot,"$select",key==id);}
        p.SetText("$RoleName",selected.Name);p.SetText("$RoleCareer",UnityRuntimeEnabled?"俗家":SourceCharacterCareer(selected));p.SetText("$RoleLevel",selected.Level.ToString());p.SetText("$RoleMap",BusinessUiEnabled?BusinessMapName(selected.MapId):MapName(selected.MapId));p.SetText("$ip","—");p.SetText("$time","—");p.SetText("$expLbl",UnityRuntimeEnabled?"待恢复":"待同步");RefreshBusinessCharacterDetails();
        ShowCharacterPreview(p, selected.AppearanceId, selected.Gender, false);
    }
    private void OpenSourceCharacterCreator()
    {
        if(BusinessUiEnabled&&AdventureUiEnabled){OpenAdventureCharacterCreator();return;}
        var p=OpenSourceCharacterPage("LegacyRoleCreatorForm");_sourceCreateAppearance=1011;_sourceCreateGender="male";_sourceCreateClass="sword";
        _sourceCreateName=p.Component<LineEdit>("$inputLbl")!;_sourceCreateName.Name="CharacterName";_sourceCreateName.PlaceholderText="侠客姓名（2–16字）";_sourceCreateName.MaxLength=16;
        p.Bind("$returnBtn",BuildSourceCharacterSelector,"CharacterCreateBack");SourceCaption(p,"$createBtn","创建角色");SourceCaption(p,"$returnBtn","返回");
        foreach(var name in new[]{"$RightRotation","$LeftRotation","$RoleModel","$randNameBtn"})if(p.Component<Button>(name)is {} button){button.Disabled=true;button.TooltipText="原控件保留；角色预览/随机命名回调未恢复";}
        if(p.Object("$itemGrid?")is {} sects)foreach(var slot in sects.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")))if(FirstButton(slot)is {} button){button.Disabled=true;button.TooltipText=UnityRuntimeEnabled?"当前仅接通源角色1011少林俗家，其他原门派未启用":"演示模式不映射为原门派";}
        foreach(var choice in new[]{("bzMan",1011u,"male"),("big_Man",1012u,"male"),("bzWoman",2011u,"female"),("small_Woman",2012u,"female")})
        {
            var current=choice;var button=p.Bind(choice.Item1,()=>{_sourceCreateAppearance=current.Item2;_sourceCreateGender=current.Item3;UpdateSourceCreatorDescription();},"CharacterBody_"+choice.Item2);if(button!=null){button.Disabled=UnityRuntimeEnabled&&choice.Item2!=1011;button.TooltipText=button.Disabled?"该原建角组合尚未接通":"选择此源体型";}
        }
        if(p.Object("$LiuPaiGrid?")is {} grid&&p.GridTemplate(grid)is {} template)
        {
            template.Visible=false;var classes=UnityRuntimeEnabled?new[]{("sword","少林俗家")}:new[]{("sword","剑客 · 演示"),("blade","刀客 · 演示"),("spirit","灵师 · 演示")};var cell=p.GridCell(grid);int i=0;
            foreach(var entry in classes){var row=p.CloneSubtree(template,grid);row.Position=template.Position+new Vector2(i++*cell.X,0);TextIn(row,"$Lab_LiuPai",entry.Item2);if(FirstButton(row)is {} button){string selected=entry.Item1;button.Name="CharacterClass_"+selected;button.Pressed+=()=>{_sourceCreateClass=selected;UpdateSourceCreatorDescription();};}}
        }
        var create=p.Bind("$createBtn",()=>
        {
            if(_sourceCreateName==null)return;string name=_sourceCreateName.Text.Trim();if(name.Length<2){SetStatus("侠客姓名至少2字",true);return;}
            Request?.Invoke(Op.CharacterCreate,new CharacterCreateRequest{Name=name,AppearanceId=UnityRuntimeEnabled?1011:_sourceCreateAppearance,Gender=UnityRuntimeEnabled?"male":_sourceCreateGender,Archetype=UnityRuntimeEnabled?"sword":_sourceCreateClass});
        },"CreateCharacterButton");if(create!=null)create.Disabled=_sourceActiveCharacters.Count>=4;
        UpdateSourceCreatorDescription();_sourceCreateName.GrabFocus();
    }
    private void UpdateSourceCreatorDescription()
    {
        _sourceCharacterView?.SetText("$miaosu",UnityRuntimeEnabled?"少林俗家\n原建角表角色 1011\n男体型 1\n\n出生点、初始物品与外观由原数据决定。\n其他门派与体型未启用。\n\n原角色模型预览尚未接通。":$"{ClassName(_sourceCreateClass)} · 独立演示规则\n体型 {_sourceCreateAppearance} · {(_sourceCreateGender=="male"?"男":"女")}\n\n沿用原界面控件，演示流派不冒充原门派。\n原角色模型预览尚未接通。");
    }
    private void ShowSourceCharacterLifecycle(CharacterSummary character,bool restore)
    {
        if(Page!="characters")return;var p=OpenRetainedPanel("LegacyInputForm","source-character-confirm");p.SetLegacyLayerOffset(2000);p.SetVisible("$countInputObj?",false);p.SetVisible("$textInput",true);
        p.SetText("$msg",restore?"恢复角色，保留原存档\n请输入完整角色名确认":"封存保留存档，可恢复\n请输入完整角色名确认");_lifecycleExpectedName=character.Name;_lifecycleName=p.Component<LineEdit>("$textInput")!;_lifecycleName.Name="CharacterLifecycleName";_lifecycleName.PlaceholderText=character.Name;_lifecycleName.TooltipText="完整角色名："+character.Name;_lifecycleName.MaxLength=32;_lifecycleName.Text="";
        SourceCaption(p,"$confirmBtn",restore?"确认恢复":"确认封存");SourceCaption(p,"$cancelBtn","取消");
        _lifecycleConfirm=p.Bind("$confirmBtn",()=>
        {
            if(_lifecycleName==null||!string.Equals(_lifecycleName.Text,_lifecycleExpectedName,StringComparison.Ordinal))return;if(_lifecycleConfirm!=null)_lifecycleConfirm.Disabled=true;
            Request?.Invoke(restore?Op.CharacterRestore:Op.CharacterArchive,new CharacterLifecycleRequest{CharacterId=character.Id,ConfirmName=_lifecycleName.Text,RequestId=RequestToken()});SetStatus(restore?"正在恢复侠客…":"正在封存侠客…");
        },restore?"ConfirmCharacterRestore":"ConfirmCharacterArchive");_lifecycleConfirm!.Disabled=true;_lifecycleName.TextChanged+=value=>{if(_lifecycleConfirm!=null)_lifecycleConfirm.Disabled=!string.Equals(value,_lifecycleExpectedName,StringComparison.Ordinal);};p.Bind("$cancelBtn",CloseModal,"CancelCharacterLifecycle");_modalStatus=null;_lifecycleName.GrabFocus();
    }
}
