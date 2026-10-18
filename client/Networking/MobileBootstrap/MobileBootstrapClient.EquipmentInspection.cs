using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private string? _equipmentInspectionRequest;
    private MobileEquipmentState? _equipmentInspectionOwner;
    private MobileHeroPresentation? _equipmentInspectionHero;
    private long _equipmentInspectionRevision,_equipmentInspectionScope;
    private MobileEquipmentInspection? _equipmentInspectionValue;
    private bool EquipmentInspectionOwnerCurrent=>CanUseCombatPractice&&EnableEquipmentCombat&&
        EquipmentState is {Active:true,Busy:false} actual&&ReferenceEquals(actual,_equipmentInspectionOwner)&&
        actual.Revision==_equipmentInspectionRevision&&ScopeEpoch==_equipmentInspectionScope&&
        ReferenceEquals(Presentation.Hero,_equipmentInspectionHero)&&CanMutateLivingHero;
    public MobileEquipmentInspection? EquipmentInspection=>EquipmentInspectionOwnerCurrent?_equipmentInspectionValue:null;
    public bool TryRequestEquipmentInspection()
    {
        if(!EnableEquipmentCombat||!CanUseCombatPractice||!CanMutateLivingHero||_combatPending is not null||EquipmentState is not {Active:true,Busy:false} owner)return false;
        DismissEquipmentInspection();
        _equipmentInspectionOwner=owner;_equipmentInspectionRevision=owner.Revision;
        _equipmentInspectionScope=ScopeEpoch;_equipmentInspectionHero=Presentation.Hero;
        if(!TryRequestCombatPracticeState()){DismissEquipmentInspection();return false;}
        _equipmentInspectionRequest=_combatPending;return true;
    }
    public void DismissEquipmentInspection()
    {
        _equipmentInspectionRequest=null;_equipmentInspectionOwner=null;_equipmentInspectionHero=null;_equipmentInspectionValue=null;
        _equipmentInspectionRevision=_equipmentInspectionScope=0;
    }
    private void ObserveEquipmentInspection(string request,OrdinaryCombatState? state)
    {
        if(request!=_equipmentInspectionRequest)return;
        _equipmentInspectionRequest=null;_equipmentInspectionValue=null;
        if(!EquipmentInspectionOwnerCurrent||state is not {Enabled:true,Saved:true,Code:"",EquipmentInspection:{} view})return;
        var weapon=EquipmentState!.Items.SingleOrDefault(x=>x.Storage==0&&x.IsWeapon);
        // Guid/Serial/Type identify the actual wire10 object; no Appearance lookup or random reconstruction.
        if(view.Weapon is {} w ? weapon is null||weapon.Guid!=w.Guid||weapon.SerialNumber!=w.Serial||weapon.TypeId!=w.Type : weapon is not null)
            throw new InvalidDataException("mobile_equipment_inspection_inventory");
        _equipmentInspectionValue=view;
    }
    private void ValidateEquipmentInspection(OrdinaryCombatState state)
    {
        if(state.EquipmentInspection is not {} view)return; // Unknown is absent, never a fabricated zero range.
        static bool Range(MobileEquipmentAttackRange? r,bool positive)=>r is not null&&r.Minimum>=(positive?1:0)&&r.Maximum>=r.Minimum;
        if(!EnableEquipmentCombat||state.PolicyId!=MobileEquipmentCombatLaunchOptions.Policy||view.CharacterId!=state.CharacterId||
            view.Generation!=state.Generation||view.ActorRevision!=state.ActorRevision||view.PreviewRevision<1||
            !Range(view.Physical,true)||!Range(view.Magic,true)||
            view.Weapon is {} w&&(w.Guid==0||w.Serial==0||w.Type is not(1006 or 1008)||!Range(w.Physical,false)||!Range(w.Magic,false)))
            throw new InvalidDataException("mobile_equipment_inspection_domain");
    }
}

// Formatting only. Every number was received from the server; this code performs no projection or sampling.
public static class MobileEquipmentInspectionText
{
    public static string Format(MobileEquipmentInspection? view)
    {
        const string header="NEW只读测试属性（服务器当前投影）\n五基值各10、修正0；并非原版出生属性。";
        if(view is null)return header+"\n当前属性未就绪或已失效。仅支持2级、空手及有原实例记录的铁枪/竹木弓；请停稳后刷新。";
        string Range(MobileEquipmentAttackRange r)=>r.Minimum+"–"+r.Maximum;
        string text=header+"\n当前物攻："+Range(view.Physical)+"\n当前魔攻："+Range(view.Magic);
        text+=view.Weapon is {} w?"\n当前实例："+(w.Type==1006?"铁枪":"竹木弓")+"（GUID "+w.Guid+"）\n武器实例物攻："+Range(w.Physical)+"\n武器实例魔攻："+Range(w.Magic)+"\n实例耐久："+w.Durability:"\n当前武器：空手";
        return text+"\n装备修订："+view.PreviewRevision+"\n罗汉拳使用原魔攻分支；以上范围不是最终伤害。换装后请重新查询。";
    }
}
