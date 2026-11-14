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
    private int _mobileEquipmentBagPage;
    private long? _mobileEquipmentCash;
    private long _mobileEquipmentRevision=-1,_mobileEquipmentEpoch;
    private SourcePrefabView? _mobileEquipmentPanel;
    public bool MobileEquipmentOpen=>Page=="adventure"&&_section=="mobile-equipment"&&ModalOpen&&_mobileEquipmentPanel is {} p&&GodotObject.IsInstanceValid(p)&&ReferenceEquals(p,_sourcePanel);
    public void ResetMobileEquipment(){bool close=MobileEquipmentOpen;_mobileEquipmentFeedback.Reset();_mobileEquipmentEpoch++;_mobileEquipment=null;_mobileEquipmentCash=null;ResetMobileGrowth();ResetMobileRoleModel();ResetMobileBagInspection();CloseMobileMedicineTip();CloseMobileRootMedicineTip();_mobileEquipmentPanel=null;_mobileEquipmentRevision=-1;_mobileEquipmentBagPage=0;if(close)CloseModal();}
    public void ShowMobileEquipment(MobileEquipmentState state,long? cash=null,MobileBootstrapSnapshot? growth=null,
        bool manualLevelUpEnabled=false,bool canRequestManualLevelUp=false,long? nextLevelExperienceCost=null,bool equipmentInspectionEnabled=false)
    {
        if(Page!="adventure"||!state.Active)return;
        _mobileEquipmentBagPage=0;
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
        // NEW finite preview uses the original sub-bag pager. Main slots stay 0..29;
        // the two sub-bag pages are 30..59 and 60..63, never renumbered item identities.
        _mobileEquipmentBagPage=Math.Clamp(_mobileEquipmentBagPage,0,1);
        panel.SetText("$pageLbl",state.Busy?"同步中":$"{_mobileEquipmentBagPage+1}/2");
        void Page(int delta)
        {
            if(!MobileEquipmentOpen||!ReferenceEquals(_mobileEquipment,state)||
                !ReferenceEquals(_mobileEquipmentPanel,panel)||epoch!=_mobileEquipmentEpoch||!state.Active||state.Busy)return;
            int next=Math.Clamp(_mobileEquipmentBagPage+delta,0,1);
            if(next==_mobileEquipmentBagPage)return;
            _mobileEquipmentBagPage=next;
            RenderMobileEquipment(); // Retire every old panel/medicine/item callback through its existing epoch guard.
        }
        if(panel.Bind("$pagePervious",()=>Page(-1),"MobileEquipmentBagPrevious") is {} previous)
        {previous.Disabled=state.Busy||_mobileEquipmentBagPage==0;previous.MouseFilter=MouseFilterEnum.Stop;previous.FocusMode=FocusModeEnum.None;previous.TooltipText="上一页副袋";}
        if(panel.Bind("$pageNext",()=>Page(1),"MobileEquipmentBagNext") is {} next)
        {next.Disabled=state.Busy||_mobileEquipmentBagPage==1;next.MouseFilter=MouseFilterEnum.Stop;next.FocusMode=FocusModeEnum.None;next.TooltipText="下一页副袋";}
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
                BindMobileEquipmentSlotTooltip(b,panel,state,epoch,MobileEquipmentItemInfo(item,iconDiagnostic));b.Name="MobileEquipment_"+item.Storage+"_"+item.Slot;
                b.Pressed+=()=>{if(!MobileEquipmentOpen||!ReferenceEquals(_mobileEquipment,state)||!ReferenceEquals(_mobileEquipmentPanel,panel)||epoch!=_mobileEquipmentEpoch||!state.Active||state.Busy||!state.Items.Contains(item))return;MobileEquipmentRequested?.Invoke(state,item);};
            }
        }
        foreach(var grid in panel.Objects("$bagGrid?"))
        {
            var template=panel.GridTemplate(grid)??throw new InvalidDataException("mobile_equipment_original_grid_missing");template.Visible=false;
            bool secondary=grid.GetParent()?.GetParent()==panel.Object("$SubBagForm?");int offset=secondary?30+_mobileEquipmentBagPage*30:0;var cell=panel.GridCell(grid);
            for(int i=0;i<30;i++)
            {
                var slot=panel.CloneSubtree(template,grid);slot.Position=new(i%5*cell.X,i/5*cell.Y);
                foreach(string name in new[]{"$lock","$don","$careerLimitObj","$attLimitObj","$bindObj","$flag","select","$quality","$icon","$itemObj","$num"})VisibleIn(slot,name,false);
                foreach(var b in Tree(slot).OfType<Button>())b.Disabled=true;
                if(offset+i>=64){slot.Visible=false;continue;}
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
    // NEW read-only presentation of the admitted finite single-item model.
    // Counts are validated as one by every MobileEquipmentState reader; this is not stack support.
    private static string MobileEquipmentItemInfo(MobileEquipmentItem item,string iconDiagnostic)
    {
        string kind=item.IsWeapon?"武器":"护甲";
        string location=item.Storage==1?$"背包第 {item.Slot+1} 格":$"已装备 · {kind}位";
        return item.Name+"\nNEW 已接纳物品信息\n类别："+kind+"\n位置："+location+
            "\n当前数量：1（单件）\n耐久 / 装备要求：未提供\n"+
            (item.Storage==1?"单击请求装备":"单击请求卸下")+"；以服务器确认结果为准\n"+iconDiagnostic;
    }
    private void BindMobileEquipmentSlotTooltip(Button button,SourcePrefabView panel,
        MobileEquipmentState state,long epoch,string text)
    {
        if(button.HasMeta("mobile_equipment_slot_tooltip_bound"))return;
        button.SetMeta("mobile_equipment_slot_tooltip_bound",true);
        var viewport=button.GetViewport();
        void Refresh()
        {
            float width=Mathf.Max(1,Mathf.Min(480,viewport.GetVisibleRect().Size.X-32));
            var font=button.GetThemeDefaultFont();int size=button.GetThemeDefaultFontSize();
            var output=new System.Text.StringBuilder();string line="";
            var elements=System.Globalization.StringInfo.GetTextElementEnumerator(text);
            while(elements.MoveNext())
            {
                string element=elements.GetTextElement();
                if(element is "\n" or "\r" or "\r\n")
                {output.Append(line).Append(element);line="";continue;}
                string next=line+element;
                if(line.Length>0&&font.GetStringSize(next,HorizontalAlignment.Left,-1,size).X>width)
                {output.Append(line).Append('\n');line=element;}
                else line=next;
            }
            button.TooltipText=output.Append(line).ToString();
        }
        void Resized()
        {
            if(!ReferenceEquals(panel,_mobileEquipmentPanel)||epoch!=_mobileEquipmentEpoch||
                !ReferenceEquals(state,_mobileEquipment)||!GodotObject.IsInstanceValid(button)||!button.IsInsideTree())return;
            bool wasVisible=button.Visible;button.Hide();Refresh();if(wasVisible)button.Show();
        }
        Refresh();viewport.SizeChanged+=Resized;
        button.TreeExiting+=()=>{if(GodotObject.IsInstanceValid(viewport))viewport.SizeChanged-=Resized;};
    }
}

