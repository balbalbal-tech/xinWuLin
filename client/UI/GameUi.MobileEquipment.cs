using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<MobileEquipmentState,MobileEquipmentItem>? MobileEquipmentRequested;
    private MobileEquipmentState? _mobileEquipment;
    private readonly MobileEquipmentFeedback _mobileEquipmentFeedback = new();
    public void ObserveMobileEquipmentDispatch(MobileEquipmentState state,MobileEquipmentItem item,bool queued)
    {
        if(!MobileEquipmentOpen||!ReferenceEquals(state,_mobileEquipment))return;
        if(_mobileEquipmentFeedback.Dispatched(state,item,queued) is {} notice)SetAdventureNotice(notice,prominent:true);
    }
    private long? _mobileEquipmentCash;
    private long _mobileEquipmentRevision=-1,_mobileEquipmentEpoch;
    private SourcePrefabView? _mobileEquipmentPanel;
    public bool MobileEquipmentOpen=>Page=="adventure"&&_section=="mobile-equipment"&&ModalOpen&&_mobileEquipmentPanel is {} p&&GodotObject.IsInstanceValid(p)&&ReferenceEquals(p,_sourcePanel);
    public void ResetMobileEquipment(){bool close=MobileEquipmentOpen;_mobileEquipmentFeedback.Reset();_mobileEquipmentEpoch++;_mobileEquipment=null;_mobileEquipmentCash=null;ResetMobileGrowth();ResetMobileRoleModel();ResetMobileBagInspection();CloseMobileMedicineTip();CloseMobileRootMedicineTip();_mobileEquipmentPanel=null;_mobileEquipmentRevision=-1;if(close)CloseModal();}
    public void ShowMobileEquipment(MobileEquipmentState state,long? cash=null,MobileBootstrapSnapshot? growth=null,
        bool manualLevelUpEnabled=false,bool canRequestManualLevelUp=false,long? nextLevelExperienceCost=null,bool equipmentInspectionEnabled=false)
    {
        if(Page!="adventure"||!state.Active)return;
        _mobileEquipmentFeedback.Reset(); // A newly opened panel never revives an old presentation intent.
        ResetMobileBagInspection(); _mobileBagInspectionEnabled=equipmentInspectionEnabled;
        _mobileEquipment=state;_mobileEquipmentCash=cash==0?0L:null;
        ObserveMobileGrowth(growth,manualLevelUpEnabled,canRequestManualLevelUp,nextLevelExperienceCost);
        RenderMobileEquipment();
    }
    public void ObserveMobileEquipment(MobileEquipmentState state,long? cash=null,MobileBootstrapSnapshot? growth=null,
        bool manualLevelUpEnabled=false,bool canRequestManualLevelUp=false,long? nextLevelExperienceCost=null,bool equipmentInspectionEnabled=false)
    {
        if(!MobileEquipmentOpen)return;
        if(!ReferenceEquals(state,_mobileEquipment)||!state.Active){ResetMobileEquipment();return;}
        if(_mobileEquipmentFeedback.Observe(state) is {} notice)SetAdventureNotice(notice,prominent:true);
        bool inspectionChanged=_mobileBagInspectionEnabled!=equipmentInspectionEnabled;
        _mobileBagInspectionEnabled=equipmentInspectionEnabled;
        long? knownCash=cash==0?0L:null;bool cashChanged=knownCash!=_mobileEquipmentCash;_mobileEquipmentCash=knownCash;
        ObserveMobileGrowth(growth,manualLevelUpEnabled,canRequestManualLevelUp,nextLevelExperienceCost);
        if(state.Revision!=_mobileEquipmentRevision||cashChanged||inspectionChanged)RenderMobileEquipment();
        else { RefreshMobileGrowth(); RefreshMobileRoleModel(); }
    }
    private void CloseMobileEquipmentFromPanel(MobileEquipmentState state, SourcePrefabView panel, long epoch)
    {
        // The common source-panel close handler runs first. It may have closed
        // this same panel already, so check captured identities, not ModalOpen.
        if (!ReferenceEquals(_mobileEquipment, state) || !ReferenceEquals(_mobileEquipmentPanel, panel) ||
            epoch != _mobileEquipmentEpoch) return;
        ResetMobileEquipment();
    }

    private void RenderMobileEquipment()
    {
        if(_mobileEquipment is not {Active:true} state)return;
        CloseMobileRootMedicineTip();
        CloseMobileBagInspection(); // A rebuilt bag cannot retain numbers from the prior equipment revision.
        long epoch=++_mobileEquipmentEpoch;_mobileEquipmentRevision=state.Revision;
        var panel=OpenRetainedPanel("LegacyRoleBagForm","mobile-equipment",exclusiveTextureLifetime:true);_mobileEquipmentPanel=panel;
        foreach(var (_,b) in panel.Buttons()){b.Disabled=true;b.TooltipText="该入口未接装备预览";}
        foreach(string name in new[]{"$CloseBtn","$closeBtn"})if(panel.Bind(name,()=>CloseMobileEquipmentFromPanel(state,panel,epoch),"MobileEquipmentClose") is {} close)close.Disabled=false;
        foreach(string name in new[]{"$MaIntensify","$ma","$hideFashion?","$sfx","$moneyPageObj?","$moneyPageTgt"})panel.SetVisible(name,false);
        foreach(string name in new[]{"$dollarTxt","$glodTxt","$silverTxt","$copperTxt","$bindGoldTxt","$NeedExpLabel","$PresentExpLabel"})panel.SetText(name,"—");
        if(_mobileEquipmentCash is {} copper)
        {
            // Original copper/silver/gold factors; integer arithmetic avoids U64/float loss.
            panel.SetText("$glodTxt",(copper/10000).ToString(System.Globalization.CultureInfo.InvariantCulture));
            panel.SetText("$silverTxt",(copper/100%100).ToString(System.Globalization.CultureInfo.InvariantCulture));
            panel.SetText("$copperTxt",(copper%100).ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
        panel.SetText("$pageLbl",state.Busy?"同步中":"装备预览");
        BindMobileGrowth(panel,state,epoch);
        BindMobileRoleModel(panel,state,epoch);
        BindMobileBagInspection(panel,state,epoch);
        void Bind(Control slot,MobileEquipmentItem item)
        {
            VisibleIn(slot,"$itemObj",true);
            var icon=CombatTestItemIcons.GetMobile(item.TypeId,out var iconDiagnostic);
            SpriteIn(slot,"$icon",icon);VisibleIn(slot,"$icon",icon is not null);
            TextIn(slot,"$num",icon is null?item.Name:"");VisibleIn(slot,"$num",icon is null);
            foreach(var b in Tree(slot).OfType<Button>())
            {
                b.Disabled=state.Busy;b.MouseFilter=MouseFilterEnum.Stop;b.FocusMode=FocusModeEnum.None;
                b.TooltipText=(item.Storage==1?"装备：":"卸下：")+item.Name+"\n"+iconDiagnostic;b.Name="MobileEquipment_"+item.Storage+"_"+item.Slot;
                b.Pressed+=()=>{if(!MobileEquipmentOpen||!ReferenceEquals(_mobileEquipment,state)||!ReferenceEquals(_mobileEquipmentPanel,panel)||epoch!=_mobileEquipmentEpoch||!state.Active||state.Busy||!state.Items.Contains(item))return;MobileEquipmentRequested?.Invoke(state,item);};
            }
        }
        foreach(var grid in panel.Objects("$bagGrid?"))
        {
            var template=panel.GridTemplate(grid)??throw new InvalidDataException("mobile_equipment_original_grid_missing");template.Visible=false;
            bool secondary=grid.GetParent()?.GetParent()==panel.Object("$SubBagForm?");int offset=secondary?30:0;var cell=panel.GridCell(grid);
            for(int i=0;i<30;i++)
            {
                var slot=panel.CloneSubtree(template,grid);slot.Position=new(i%5*cell.X,i/5*cell.Y);
                foreach(string name in new[]{"$lock","$don","$careerLimitObj","$attLimitObj","$bindObj","$flag","select","$quality","$icon","$itemObj","$num"})VisibleIn(slot,name,false);
                foreach(var b in Tree(slot).OfType<Button>())b.Disabled=true;
                if(state.Items.SingleOrDefault(x=>x.Storage==1&&x.Slot==offset+i) is {} item)Bind(slot,item);
                else if(BindMobileRootMedicineSlot(panel,slot,epoch,(uint)(offset+i))) { }
                else if(offset+i is 6 or 7)BindMobileMedicineSlot(panel,slot,epoch,offset+i==7);
            }
        }
        if(panel.Object("$EquipGrid?") is {} equipment)foreach(var slot in equipment.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")))
        {
            int id=slot.GetMeta("unity_name").AsString() switch{"wuqi"=>10,"kuijia"=>2,_=>-1};
            VisibleIn(slot,"$icon",false);VisibleIn(slot,"$bgCover",false);
            foreach(var b in Tree(slot).OfType<Button>())b.Disabled=true;
            if(id>=0&&state.Items.SingleOrDefault(x=>x.Storage==0&&x.Slot==id) is {} item)Bind(slot,item);
        }
    }
}
