using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public bool UnityRuntimeEnabled {get;set;}
    private SourcePrefabView? _sourceLogin,_sourceHud,_sourceLoading,_sourceNotice;
    private readonly HashSet<string> _sourceBindings=[];
    private bool _sourceAuto,_sourceTarget;
    private void BuildSourceLogin(string message)
    {
        _roleBagIdentity=null;Page="login";CloseModal();HideSourceLoading();if(_sourceNotice!=null&&GodotObject.IsInstanceValid(_sourceNotice))_sourceNotice.Visible=false;
        _self=null;_snapshot=null;_knownMap=0;ResetCatalogs();Ui.Clear(_page);_sourceHud=null;_sourceLogin=SourcePrefabView.Create(_page,"LoginForm");_sourceLogin.ShowRoot();
        foreach(string name in new[]{"$temp2","$RegisterObj","$ChangePassWordObj","$OtherPanel","$Susccess","$LabOBJ","$Tips2"})_sourceLogin.SetVisible(name,false);
        _sourceLogin.SetVisible("$temp1",true);_sourceLogin.SetVisible("$Tips",true);_status=_sourceLogin.Component<Label>("$Tips")!;_status.Text=message;
        _username=_sourceLogin.Component<LineEdit>("$UserNameInput")!;_password=_sourceLogin.Component<LineEdit>("$PassWordInput")!;
        _username.Name="Username";_username.PlaceholderText="账号";_username.MaxLength=24;_password.Name="Password";_password.PlaceholderText="密码";_password.TextSubmitted+=_=>DoAuth(false);
        _sourceLogin.SetText("title","登录");_sourceLogin.SetText("$vsLabel","独立开发服 · 原 Unity 界面");_sourceLogin.SetText("$TogLabel","本地开发账号，请勿复用真实密码");
        SourceCaption(_sourceLogin,"$LoginBtn","登录");SourceCaption(_sourceLogin,"$RegisterBtn","注册");SourceCaption(_sourceLogin,"$ChangePassWordBtn","修改密码");SourceCaption(_sourceLogin,"$QuiteGameBtn","退出");SourceCaption(_sourceLogin,"$RegisterConfirmBtn","确认注册");SourceCaption(_sourceLogin,"$ReturnBtn","返回");
        _sourceLogin.Bind("$LoginBtn",()=>DoAuth(false),"LoginButton");_sourceLogin.Bind("$RegisterBtn",ShowSourceRegistration,"RegisterButton");_sourceLogin.Bind("$RegisterConfirmBtn",()=>DoAuth(true),"RegisterConfirmButton");
        void RegistrationBack(){if(BusinessUiEnabled){BusinessAuthenticationCancelled?.Invoke();ShowBusinessLogin();}else BuildSourceLogin("");}
        _sourceLogin.Bind("$ReturnBtn",RegistrationBack,"RegistrationBackButton");_sourceLogin.Bind("$BackBtn",RegistrationBack);
        _sourceLogin.Bind("$ChangePassWordBtn",()=>SetStatus("开发服务器尚未接通修改密码",true));_sourceLogin.Bind("$QuiteGameBtn",()=>Logout?.Invoke());
        _sourceLogin.Bind("$ShowTipsBtn",()=>SetStatus("此界面连接你自己的开发服务器；原账号协议入口未接通"));_username.GrabFocus();
    }
    private void ShowSourceRegistration()
    {
        if(_sourceLogin==null)return;if(BusinessUiEnabled)BusinessAuthenticationCancelled?.Invoke();string user=_username?.Text??"",password=_password?.Text??"";
        _sourceLogin.SetVisible("$temp1",false);_sourceLogin.SetVisible("$RegisterObj",true);_username=_sourceLogin.Component<LineEdit>("$RegisterUserNameInput")!;_password=_sourceLogin.Component<LineEdit>("$RegisterPasswordInput")!;
        _username.Name="RegistrationUsername";_password.Name="RegistrationPassword";_username.PlaceholderText="账号";_password.PlaceholderText="密码";_username.MaxLength=BusinessUiEnabled?32:24;if(BusinessUiEnabled){_password.Secret=true;_password.MaxLength=128;}_username.Text=user;_password.Text=password;_username.GrabFocus();
    }
    private static void SourceCaption(SourcePrefabView view,string button,string text)
    {if(view.Object(button)is {} root&&SourcePrefabView.Descendants(root).OfType<Label>().FirstOrDefault()is {} label)SourcePrefabView.SetSourceText(label,text);}
    private void BuildSourceWorld()
    {
        Page="world";CloseModal();if(_sourceNotice!=null&&GodotObject.IsInstanceValid(_sourceNotice))_sourceNotice.Visible=false;Ui.Clear(_page);_sourceLogin=null;_chatInput=null;_chatChannel=null;_skills.Clear();_sourceBindings.Clear();
        _sourceHud=SourcePrefabView.Create(_page,"MainWindow");_sourceHud.ShowRoot();
        foreach(string name in new[]{"$heroMsgHint","$mailMsgHint","$cancelInteractiveBtn","$commerceQuestbtn","$btnMenuTweener","$autoOn","$changeTempAcc"})_sourceHud.SetVisible(name,false);
        _sourceHud.SetVisible("$autoOff",true);_sourceAuto=false;_sourceTarget=false;
        _hero=_sourceHud.Component<Label>("$playerName")!;_chatLog=_sourceHud.Component<Label>("$chatLabel")!;_network=_sourceHud.Component<Label>("$timeLabel")!;
        // Existing business methods keep hidden state controls until all retained
        // windows are restored. They do not add visible HUD geometry.
        var state=new Control{Name="ServerUiState",Visible=false};_page.AddChild(state);T State<T>(T control)where T:Control{state.AddChild(control);return control;}
        _hp=State(new ProgressBar());_mp=State(new ProgressBar());_xp=State(new ProgressBar());_stats=State(new Label());_mapTitle=State(new Label());_location=State(new Label());_quest=State(new Label());_target=State(new Label());_questButton=State(new Button());_status=State(new Label());_revive=State(new Button());
        BindSource("$bagBtn",ToggleInventory,"OpenInventory","行囊 I");BindSource("$AttributeBtn",ToggleInventory,null,"角色与装备");BindSource("$skillFormBtn",OpenSkills,"OpenSkills","武学 K");BindSource("$QuestListBtn",OpenJournal,"OpenJournal","任务 J");BindSource("$taskBtn",OpenJournal);BindSource("$WorldMapBtn",OpenTravel,"OpenTravel","地图 M");BindSource("$Friend",OpenSocial,"OpenSocial","侠友 O");
        _mountButton=BindSource("$mountBtn",()=>WorldAction?.Invoke("mount"),"MountButton","骑乘 R")!;BindSource("$InteractiveAction",()=>WorldAction?.Invoke("interact"),"InteractButton","交谈 F");BindSource("$PickUpItemsBtn",()=>WorldAction?.Invoke("pickup"),"PickupButton","拾取 E");BindSource("$AutoBtn",()=>WorldAction?.Invoke("auto"),"AutoButton","自动普攻 4");
        BindSource("$TargetBtn",()=>{_sourceTarget=!_sourceTarget;_sourceHud.SetVisible("$TargetOn",_sourceTarget);_sourceHud.SetVisible("$TargetOff",!_sourceTarget);});BindSource("$moveBtn",()=>ToggleSourcePair("$moveBtn"));BindSource("$sitBtn",()=>ToggleSourcePair("$sitBtn"));
        BindSource("$menuBtn",()=>_sourceHud.SetVisible("$btnMenuTweener",!(_sourceHud.Object("$btnMenuTweener")?.Visible??false)));BindSource("$switchTweenerBtn",()=>_sourceHud.SetVisible("$btnMenuTweener",!(_sourceHud.Object("$btnMenuTweener")?.Visible??false)));
        BindSource("$ActivityShowBtn",()=>_sourceHud.SetVisible("$OtherActivityGrid",!(_sourceHud.Object("$OtherActivityGrid")?.Visible??false)));BindSource("$cancelInteractiveBtn",()=>_sourceHud.SetVisible("$cancelInteractiveBtn",false));
        BindSource("$BootomBtnClose",()=>SetSourceBottomExpanded(false));BindSource("$BootomBtnOpen",()=>SetSourceBottomExpanded(true));
        foreach(var (name,button)in _sourceHud.Buttons())if(!_sourceBindings.Contains(name)){button.TooltipText="原控件已保留；本阶段回调待恢复";button.Pressed+=()=>SetStatus("原界面入口待恢复："+name);}
    }
    private Button? BindSource(string name,Action action,string? qaName=null,string? tooltip=null)
    {_sourceBindings.Add(name);var button=_sourceHud?.Bind(name,action,qaName);if(button!=null&&tooltip!=null)button.TooltipText=tooltip;return button;}
    public void SetAutoState(bool active){_sourceAuto=active;_sourceHud?.SetVisible("$autoOn",active);_sourceHud?.SetVisible("$autoOff",!active);}
    private void ToggleSourcePair(string name)
    {var root=_sourceHud?.Object(name);if(root==null)return;var on=SourcePrefabView.ChildNamed(root,"on");var off=SourcePrefabView.ChildNamed(root,"off");if(on!=null){on.Visible=!on.Visible;if(off!=null)off.Visible=!on.Visible;}}
    private void SetSourceBottomExpanded(bool expanded)
    {var root=_sourceHud?.Object("$BootomBtn");if(root!=null&&SourcePrefabView.ChildNamed(root,"btn")is {} row)row.Visible=expanded;_sourceHud?.SetVisible("$BootomBtnClose",expanded);_sourceHud?.SetVisible("$BootomBtnOpen",!expanded);}
    private void SyncSourceHud()
    {
        if(_sourceHud==null||_self==null)return;_sourceHud.SetText("$playerName",_self.Name);_sourceHud.SetText("$HeroLevel",_self.Level.ToString());_sourceHud.SetText("$hpLbl",$"{_self.Hp}/{_self.MaxHp}");_sourceHud.SetText("$mpLbl",$"{_self.Mp}/{_self.MaxMp}");_sourceHud.SetText("$lblexp",UnityRuntimeEnabled?_self.NativeExperience.ToString():$"{_self.Experience}/{_self.NextLevelExperience}");
        string combatHint=UnityRuntimeEnabled?(_self.CombatStatus=="native_combat_host_unavailable"?"原战斗属性宿主尚未恢复，气血/内力暂不可用":$"战斗宿主：{_snapshot?.NativeCombat?.HostProvenance??_self.CombatStatus}；规则：{_snapshot?.NativeCombat?.Ruleset??_self.CombatStatus}"):"演示战斗属性";
        foreach(string labelName in new[]{"$hpLbl","$mpLbl"})if(_sourceHud.Component<Label>(labelName)is {} narrow){narrow.TooltipText=combatHint;narrow.MouseFilter=MouseFilterEnum.Pass;}
        if(_sourceHud.Component<Label>("$lblexp")is {} exp){exp.TooltipText=UnityRuntimeEnabled?$"经验累计 {_self.NativeExperience}；等级曲线尚未恢复，不代表可升级进度":$"经验 {_self.Experience}/{_self.NextLevelExperience}";exp.MouseFilter=MouseFilterEnum.Pass;}
        _sourceHud.SetFill("$myHpSlider/fg",_self.Hp/(double)Math.Max(1,_self.MaxHp));_sourceHud.SetFill("$myMpSlider/fg",_self.Mp/(double)Math.Max(1,_self.MaxMp));_sourceHud.SetFill("$expSlider/Foreground",UnityRuntimeEnabled?0:_self.Experience/(double)Math.Max(1,_self.NextLevelExperience));
        if(UnityRuntimeEnabled&&_self.CombatStatus=="native_combat_host_unavailable"){_sourceHud.SetText("$hpLbl","—");_sourceHud.SetText("$mpLbl","—");_sourceHud.SetFill("$myHpSlider/fg",0);_sourceHud.SetFill("$myMpSlider/fg",0);}
        _sourceHud.SetText("$JlLbl","—");_sourceHud.SetText("$WorldLevel","—");_sourceHud.SetText("$timeLabel",MapName(_self.MapId));if(_sourceHud.Object("$taskBtn")is {} quest)quest.TooltipText=_quest.Text;if(_sourceHud.Object("$TargetBtn")is {} target)target.TooltipText=_target.Text;
        SyncSourceConfiguration();
        if(_sourceHud.Object("$mountBtn")is {} mount){if(SourcePrefabView.ChildNamed(mount,"on")is {} on)on.Visible=_self.Mounted;if(SourcePrefabView.ChildNamed(mount,"off")is {} off)off.Visible=!_self.Mounted;}
    }
    private void ShowSourceNotice(string text)
    {
        if(_sourceNotice==null||!GodotObject.IsInstanceValid(_sourceNotice)){_sourceNotice=SourcePrefabView.Create(this,"LegacyPromptBubblingBox");_sourceNotice.SetLegacyLayerOffset(3500);}
        _sourceNotice.ShowRoot();_sourceNotice.Visible=true;_sourceNotice.SetText("Label",text);
    }
    public void ShowSourceLoading(float progress=0,string message="正在载入原场景")
    {HideSourceLoading();if(_sourceNotice!=null&&GodotObject.IsInstanceValid(_sourceNotice))_sourceNotice.Visible=false;_sourceLoading=SourcePrefabView.Create(this,"LoadingForm");_sourceLoading.ZIndex=4000;_sourceLoading.ZAsRelative=false;_sourceLoading.ShowRoot();_sourceLoading.MouseFilter=MouseFilterEnum.Stop;UpdateSourceLoading(progress,message);}
    public void UpdateSourceLoading(float progress,string message="正在载入原场景")
    {if(_sourceLoading==null)return;_sourceLoading.SetText("$tip",message);_sourceLoading.SetFill("Progress Bar/Foreground",progress);_sourceLoading.SetFill("$barSprite",progress);}
    public void HideSourceLoading(){if(_sourceLoading!=null&&GodotObject.IsInstanceValid(_sourceLoading))_sourceLoading.QueueFree();_sourceLoading=null;}
}
