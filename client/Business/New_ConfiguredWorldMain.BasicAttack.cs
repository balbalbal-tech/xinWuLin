using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
    private readonly NewConfiguredBasicAttackSelection basicAttackSelection=new();
    private PanelContainer? basicAttackBar;private Button? basicAttackButton;private Label? basicAttackNotice;
    // Modal dialogue owns the foreground and input; disabling a child button alone
    // does not stop its PanelContainer from swallowing pointer/wheel events.
    private bool BasicAttackModalOpen=>default1267State.IsOpen||RecordedQuestJournalOpen||TrainingEquipmentOpen||CharacterOpen||InventoryOpen||GenericTalkOpen||worldMap.IsOpen||npcView.IsOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen;
    private bool BasicAttackTextFocused=>GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit;
    private NewAll31ClientScope? BasicAttackOwner=>all31Scope is{} owner&&position is{} current&&owner.ConnectionGeneration==generation&&owner.MapId==current.ClientMapId&&owner.MapEpoch==current.MapEpoch?owner:null;
    private void CreateBasicAttackBar(CanvasLayer canvas,Theme? theme)
    {
        basicAttackBar=new PanelContainer{Name="ConfiguredBasicAttackBar",Theme=theme,AnchorLeft=.5f,AnchorRight=.5f,AnchorTop=1,AnchorBottom=1,OffsetLeft=-105,OffsetRight=105,OffsetTop=-108,OffsetBottom=-12,GrowHorizontal=Control.GrowDirection.Both,GrowVertical=Control.GrowDirection.Begin,Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};canvas.AddChild(basicAttackBar);
        var box=new VBoxContainer();basicAttackBar.AddChild(box);box.AddChild(new Label{Text="NEW 普通攻击 · 非原版技能栏",HorizontalAlignment=HorizontalAlignment.Center});
        basicAttackButton=new Button{Name="ConfiguredBasicAttackSlot",Text="普通攻击 [1]",CustomMinimumSize=new Vector2(200,34),Disabled=true,TooltipText="NEW普通攻击：T 只选目标；点击怪物接近并攻击。伤害采用已接入的部分来源公式，部分输入仍为NEW。此入口不提供技能学习或装备技能。"};box.AddChild(basicAttackButton);basicAttackButton.Pressed+=AttackSelectedBasicTarget;
        basicAttackNotice=new Label{Name="ConfiguredBasicAttackNotice",Text="T 选择目标，1 普攻；也可点击怪物",HorizontalAlignment=HorizontalAlignment.Center,AutowrapMode=TextServer.AutowrapMode.WordSmart};box.AddChild(basicAttackNotice);
    }
    private void RememberBasicAttackTarget(NewConfiguredAll31Attack issued)
    {if(BasicAttackOwner is{} owner)basicAttackSelection.CaptureIssued(owner,all31Client.InstanceId,issued);RefreshBasicAttackBar();}
    private void ClearBasicAttackSelection(){basicAttackSelection.Clear();RefreshBasicAttackBar();}
    private bool TryResolveBasicAttackTarget(out uint entity)=>basicAttackSelection.TryResolve(BasicAttackOwner,all31Client.InstanceId,all31Client.Published,connection.Connected,!PlayerHealthHeroDead,out entity);
    private bool BasicAttackInputAllowed(uint entity)=>BasicAttackGateSnapshot(entity).Allows;
    private NewConfiguredBasicAttackGate BasicAttackGateSnapshot(uint entity)
    {
        bool world=BasicAttackOwner is not null&&all31MapRegistry is not null&&presentation is not null;
        return new NewConfiguredBasicAttackGate(options?.All31CombatEnabled==true,connection.Connected,ready,PlayerHealthAllowsAction,world,
            all31MapRegistry?.Candidates.ContainsKey(entity)==true,all31Client.Ready,BasicAttackTextFocused,travelSent||commandRevision is not null||queuedMove is not null,
            BasicAttackModalOpen,npcClient.Pending is not null,world&&RuntimeAttackPose(entity,out _));
    }
    private void RefreshBasicAttackBar()
    {
        if(basicAttackBar is null||basicAttackButton is null||basicAttackNotice is null||!GodotObject.IsInstanceValid(basicAttackBar)||!GodotObject.IsInstanceValid(basicAttackButton)||!GodotObject.IsInstanceValid(basicAttackNotice))return;
        basicAttackBar.Visible=options?.All31CombatEnabled==true&&connection.Connected&&ready&&
            BasicAttackOwner is not null&&PlayerHealthAllowsAction&&!BasicAttackModalOpen;
        bool selected=TryResolveBasicAttackTarget(out uint entity);var gate=selected?BasicAttackGateSnapshot(entity):default;bool allowed=selected&&gate.Allows;basicAttackButton.Disabled=!allowed;
        basicAttackButton.TooltipText=selected?NewConfiguredBasicAttackUnavailableText.Describe(gate.Reason)+"；不会排队或自动重试":"T 选择目标，1 普攻；此入口不是原版技能栏";
        bool continuous=clickAttack.Owner is{} intentOwner&&SameTargetCycleTransport(intentOwner,ClickAttackOwner)&&
            ClickAttackAdmitted&&all31Client.Published.TryGetValue(clickAttack.EntityId,out var intentLife)&&
            intentLife.Generation==clickAttack.LifeGeneration&&intentLife.Hp>0;
        string loopStatus=continuous?"连续普攻：已开启\n":"连续普攻：未开启\n";
        basicAttackNotice.Text=loopStatus+(PlayerHealthHeroDead?"角色已倒下；选择已清除":!selected?"T 选择目标，1 普攻；也可点击怪物":gate.Reason==NewConfiguredBasicAttackUnavailableReason.CombatNotReady&&(all31Client.AttackPending||all31Client.WaitingForHealth)?"等待服务器确认；不会连发":allowed?NewConfiguredBasicAttackTargetText.Format(all31Client.Published[entity]):NewConfiguredBasicAttackUnavailableText.Describe(gate.Reason)+"；不会排队");
    }
    private void AttackSelectedBasicTarget()
    {
        if(!TryResolveBasicAttackTarget(out uint entity)){status.Text="NEW普通攻击：没有当前生命的目标，请按 T 选择或重新点击怪物";RefreshBasicAttackBar();return;}
        var gate=BasicAttackGateSnapshot(entity);if(!gate.Allows){status.Text="NEW普通攻击："+NewConfiguredBasicAttackUnavailableText.Describe(gate.Reason)+"；未发送，也不会自动重试";RefreshBasicAttackBar();return;}
        // Keep the existing final gate, current world/target/pose versions, sequence and transport.
        AttackAll31Monster(entity);RefreshBasicAttackBar();
    }
    // NEW explicit selection cancellation only. Already sent requests still reconcile normally.
    private bool HandleCancelBasicAttackShortcut(InputEvent input)
    {
        if(presentation is not{} view)return false;
        if(options?.All31CombatEnabled!=true||input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape} key||
            key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||BasicAttackTextFocused||BasicAttackModalOpen)return false;
        CancelClickAttack();ClearBasicAttackSelection();view.SelectNewCombatTarget(0);
        status.Text="NEW 已取消攻击选择；已发送的攻击和步行仍由服务器处理";
        GetViewport().SetInputAsHandled();return true;
    }
    private bool HandleBasicAttackShortcut(InputEvent input)
    {
        if(!NewConfiguredBasicAttackShortcut.Matches(input,options?.All31CombatEnabled==true,
            GetViewport().GuiGetFocusOwner() is not null,BasicAttackModalOpen||sourceHud?.NavigationMenuOpen==true))return false;
        AttackSelectedBasicTarget();GetViewport().SetInputAsHandled();return true;
    }
}

