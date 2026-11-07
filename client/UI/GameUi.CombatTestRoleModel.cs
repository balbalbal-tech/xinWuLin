using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourceRolePreview? _combatRolePreview;
    private SourcePrefabView? _combatRolePanel;
    private Label? _combatRoleStatus;
    private Button? _combatRoleRotate;
    private (uint Character,int Generation)? _combatRoleOwner;
    private float _combatRoleHeading=180;
    private bool _combatRoleDragging;
    private Control.GuiInputEventHandler? _combatRoleInput;
    private void ResetCombatTestRoleModel(bool resetHeading=true)
    {
        _combatRoleDragging=false;
        if(_combatRoleRotate is{} oldButton&&GodotObject.IsInstanceValid(oldButton)&&_combatRoleInput is{} oldInput)oldButton.GuiInput-=oldInput;
        _combatRoleInput=null;
        if(_combatRoleStatus is{} oldStatus&&GodotObject.IsInstanceValid(oldStatus))
        {oldStatus.GetParent()?.RemoveChild(oldStatus);oldStatus.QueueFree();}
        if(_combatRolePreview is{} preview&&GodotObject.IsInstanceValid(preview))
        {preview.GetParent()?.RemoveChild(preview);preview.QueueFree();}
        _combatRolePreview=null;_combatRolePanel=null;_combatRoleStatus=null;_combatRoleRotate=null;
        if(resetHeading){_combatRoleOwner=null;_combatRoleHeading=180;}
    }
    private void BindCombatTestRoleModel(SourcePrefabView panel,CombatTestState state,long epoch)
    {
        ResetCombatTestRoleModel(resetHeading:false);
        if(panel.Object("$RoleModel") is not{} anchor||panel.Component<Button>("$RoleModel") is not{} button)return;
        anchor.Rotation=0;anchor.Scale=Vector2.One;anchor.Visible=true;
        button.Disabled=true;button.FocusMode=FocusModeEnum.None;button.Name="CombatTestRoleModelRotate";
        button.MouseFilter=MouseFilterEnum.Stop;
        _combatRolePanel=panel;_combatRoleRotate=button;
        var bounds=new Vector2(260,button.Size.Y);
        var status=new Label{Name="CombatTestRoleModelStatus",Position=new(-130,button.Position.Y),Size=bounds,
            Text="角色预览未同步",HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,
            AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=MouseFilterEnum.Ignore,ZIndex=button.ZIndex,ZAsRelative=false};
        if(panel.Component<Label>("$FittingLabel") is{} originalLabel)status.AddThemeFontOverride("font",originalLabel.GetThemeFont("font"));
        status.AddThemeFontSizeOverride("font_size",22);anchor.AddChild(status);_combatRoleStatus=status;
        if(_roleBagIdentity is not{} hero||hero.CharacterId!=state.CharacterId||hero.CharacterGeneration!=state.Generation)return;
        var owner=(state.CharacterId,state.Generation);
        if(_combatRoleOwner!=owner)_combatRoleHeading=180;
        _combatRoleOwner=owner;
        var preview=new SourceRolePreview{Name="CombatTestRoleEquipmentPreview",Position=status.Position,Size=bounds,ClipContents=true};
        anchor.AddChild(preview);_combatRolePreview=preview;
        bool loaded=preview.LoadOriginal(hero.AppearanceId,hero.Gender);preview.ZIndex=button.ZIndex;
        if(loaded)preview.Rotate(_combatRoleHeading-preview.Heading);
        // Original UICharacter3DModel/PanelWithMouse rotates the model with a
        // drag's horizontal delta. This is a finite Godot canvas-input adapter.
        _combatRoleInput=input=>
        {
            bool current=CombatItemUiCurrent(panel,epoch)&&!_combatItemsBusy&&ReferenceEquals(_combatRolePreview,preview)&&
                ReferenceEquals(_combatRolePanel,panel)&&_roleBagIdentity is{} now&&now.CharacterId==hero.CharacterId&&
                now.CharacterGeneration==hero.CharacterGeneration&&now.AppearanceId==hero.AppearanceId&&now.Gender==hero.Gender&&
                _combatItemsState is{} shown&&shown.CharacterId==hero.CharacterId&&shown.Generation==hero.CharacterGeneration&&
                GodotObject.IsInstanceValid(preview)&&!preview.IsQueuedForDeletion()&&preview.IsPreviewReady&&
                !(_sourceItemTip is{} tip&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion());
            if(!current){_combatRoleDragging=false;return;}
            if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left} press)
            {_combatRoleDragging=press.Pressed;button.AcceptEvent();return;}
            if(input is not InputEventMouseMotion motion)return;
            if((motion.ButtonMask&MouseButtonMask.Left)==0){_combatRoleDragging=false;return;}
            if(!_combatRoleDragging)return;
            float scale=Mathf.Abs(button.GetGlobalTransform().Scale.X),delta=motion.Relative.X;
            if(!float.IsFinite(scale)||scale<=0||!float.IsFinite(delta)){_combatRoleDragging=false;return;}
            preview.Rotate(-Math.Clamp(delta/scale,-60,60));_combatRoleHeading=preview.Heading;button.AcceptEvent();
        };
        button.GuiInput+=_combatRoleInput;
        RefreshCombatTestRoleModel();
    }
    private void RefreshCombatTestRoleModel()
    {
        if(_combatRolePanel is not{} panel||!ReferenceEquals(panel,_combatItemsPanel)||!CombatTestItemsOpen)return;
        bool ready=_combatItemsState is{} state&&_roleBagIdentity is{} hero&&hero.CharacterId==state.CharacterId&&hero.CharacterGeneration==state.Generation&&
            _combatRolePreview is{} preview&&GodotObject.IsInstanceValid(preview)&&!preview.IsQueuedForDeletion()&&preview.ApplyCombatEquipmentAppearance(state,hero);
        string diagnostic=_combatRolePreview?.CombatEquipmentPreviewDiagnostic??"角色身份未同步";
        if(_combatRoleStatus is{} status&&GodotObject.IsInstanceValid(status)){status.Visible=!ready;status.Text="预览不可用\n"+diagnostic;}
        if(_combatRoleRotate is{} button&&GodotObject.IsInstanceValid(button))
        {button.Disabled=!ready||_combatItemsBusy;button.TooltipText=ready?(_combatItemsBusy?"等待服务器确认；保留上次确认外观":diagnostic+"；按住原角色区域左右拖动旋转"):"预览不可用："+diagnostic;}
        if(!ready||_combatItemsBusy)_combatRoleDragging=false;
        if(!ready&&_combatRolePreview is{} old&&GodotObject.IsInstanceValid(old))old.Visible=false;
    }
}
