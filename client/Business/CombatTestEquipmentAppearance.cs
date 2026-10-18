using System.Collections.ObjectModel;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Presentation-only, exact GS itemCatalog -> Unity item/model/hand binding.
// Source: server/data/unity_items.json (existing export); never infer a model
// from a weapon class, item name, sprite icon or a similar resource filename.
internal sealed record CombatTestWeaponAppearance(int Genre, int Detail, int Particular,
    string Name, uint UnityItem, uint Model, int HandType, string Resource)
{
    // Only these three exact source rows are added for the verified Body2 actor.
    internal bool RequiresFemaleBody => UnityItem is 1004 or 1012 or 1014;
    internal string Path => "res://assets/characters/" + Resource + ".gltf";
    // Original PlayerController 918..932 assigns the same model to both parts for handType3.
    internal bool HasNoHandheldModel => HandType == 0 && Model == 0 && Resource.Length == 0;
    private static readonly IReadOnlyList<string> NoSockets=Array.Empty<string>();
    private static readonly IReadOnlyList<string> Left=Array.AsReadOnly(new[]{"$zuoshou"});
    private static readonly IReadOnlyList<string> Right=Array.AsReadOnly(new[]{"$youshou"});
    private static readonly IReadOnlyList<string> Both=Array.AsReadOnly(new[]{"$youshou","$zuoshou"});
    internal IReadOnlyList<string> SourceSockets => HandType switch { 0 when HasNoHandheldModel=>NoSockets,1=>Left,2=>Right,3=>Both,_=>throw new InvalidDataException("unverified_weapon_hand") };
    internal string SourceSocket => SourceSockets.Count==1?SourceSockets[0]:throw new InvalidDataException(SourceSockets.Count==0?"weapon_has_no_source_socket":"weapon_has_two_source_sockets");
    internal string Identity => $"gs:{Genre}/{Detail}/{Particular}:unity:{UnityItem}:model:{Model}:hand:{HandType}";
}
internal static class CombatTestEquipmentAppearance
{
    internal const string WeaponSourceSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    internal static readonly CombatTestWeaponAppearance Blade = new(0,3,53,"戒刀",1001,3009,2,"wea_knife_5");
    internal static readonly CombatTestWeaponAppearance Staff = new(0,8,86,"锡杖",1010,4229,2,"wea_spear_10");
    // Explicit NEW display-equivalence bridge: all original GS appearance fields and every
    // matching Unity presentation agree. UnityItem is an evidence witness, not a new item identity.
    internal static readonly CombatTestWeaponAppearance OriginalSword=new(0,2,14219,"无我道人之四象法剑",2249,4496,2,"wea_sword_16");
    internal static readonly CombatTestWeaponAppearance OriginalBlade=new(0,3,2219,"伏魔金刚之战意刀",2171,4629,2,"wea_knife_16");
    internal static readonly CombatTestWeaponAppearance OriginalStaff=new(0,8,3219,"传经法师之禅静杖",2177,4490,2,"wea_rod_3");
    // Exact original GS(0,6,97) -> Unity1006; presentation support only.
    // Issuance/admission remains closed until a separately versioned inventory capability.
    internal static readonly CombatTestWeaponAppearance IronSpear=new(0,6,97,"铁枪",1006,3008,2,"wea_spear_4");
    internal static readonly CombatTestWeaponAppearance BambooBow=new(0,4,108,"竹木弓",1008,4237,1,"wea_bow_3");
    internal static readonly CombatTestWeaponAppearance WaterFireStick=new(0,5,29,"水火棍",1009,4226,2,"wea_stick_4");
    internal static readonly CombatTestWeaponAppearance JudgePen=new(0,9,75,"判官笔",1011,4223,2,"wea_pen_4");
    internal static readonly CombatTestWeaponAppearance WillowDualBlade=new(0,7,1,"柳叶双刀",1002,3011,3,"wea_knife2_3");
    internal static readonly CombatTestWeaponAppearance FlyingFishHand=new(0,0,3,"飞鱼手",1005,0,0,"");
    internal static readonly CombatTestWeaponAppearance WillowDart=new(0,1,42,"柳叶刀",1007,0,0,"");
    internal static readonly CombatTestWeaponAppearance BlackIronClaw=new(0,11,1,"黑铁爪",1013,4218,3,"wea_claw_3");
    internal static readonly CombatTestWeaponAppearance NoviceDagger=new(0,14,10016,"新手匕首",1015,4542,3,"wea_sword_23");
    internal static readonly CombatTestWeaponAppearance JadeMelodyQin=new(0,10,64,"玉韵琴",1012,4233,1,"wea_piano_3");
    internal static readonly CombatTestWeaponAppearance ShortFlute=new(0,12,10013,"短笛",1014,4217,2,"wea_flute_2");
    internal static readonly CombatTestWeaponAppearance WhiteFeather=new(0,13,1,"白羽",1004,3012,2,"wea_shan_2");
    internal static bool Registered(CombatTestWeaponAppearance value)=>value==Blade||value==Staff||value==OriginalSword||value==OriginalBlade||value==OriginalStaff||value==IronSpear||value==BambooBow||value==WaterFireStick||value==JudgePen||value==WillowDualBlade||value==FlyingFishHand||value==WillowDart||value==BlackIronClaw||value==NoviceDagger||value==JadeMelodyQin||value==ShortFlute||value==WhiteFeather;
    internal static CombatTestWeaponAppearance? Find(CombatTestItemSnapshot? item)
    {
        if(item is not { Genre:0, AllowedEquipmentSlot:2, Quantity:1 } || item.SourceCatalogSha256 != WeaponSourceSha256)
            return null;
        var binding = (item.Genre,item.Detail,item.Particular) switch
        { (0,11,1) => BlackIronClaw, (0,14,10016) => NoviceDagger, (0,0,3) => FlyingFishHand, (0,1,42) => WillowDart, (0,3,53) => Blade, (0,8,86) => Staff, (0,6,97) => IronSpear, (0,4,108) => BambooBow, (0,5,29) => WaterFireStick, (0,9,75) => JudgePen, (0,7,1) => WillowDualBlade, (0,2,14219)=>OriginalSword, (0,3,2219)=>OriginalBlade, (0,8,3219)=>OriginalStaff, _ => null };
        return binding is not null && item.Name == binding.Name && item.WeaponType == binding.Detail ? binding : null;
    }
    internal static string DisplayName(CombatTestItemSnapshot item) => Find(item) is { } found && (found==Blade||found==Staff) ? item.Name + " [外观测试]" : item.Name;
    internal static string Description(CombatTestItemSnapshot item)
    {
        if(Find(item) is { HasNoHandheldModel:true })
            return "原配置无手持模型，仍占武器槽；服务器确认装备后清除旧手持模型，空手普通攻击仍需先卸下武器";
        if(Find(item) is { } exact)
            return $"{(exact==Blade||exact==Staff||exact==IronSpear||exact==BambooBow||exact==WaterFireStick||exact==JudgePen||exact==WillowDualBlade||exact==BlackIronClaw||exact==NoviceDagger?"NEW 外观测试武器":"原GS显示字段等价桥")}；原模型 {exact.Resource}，原{(exact.HandType==3?"双":exact.HandType==1?"左":"右")}手挂点\n服务器确认装备后刷新场景角色；卸下恢复。背包角色预览未接入";
        if(CombatTestClothingAppearance.Find(item) is not null)
            return "原蓝鲸皮甲：男体型原衣片 mod_m1_1030_2；服务器确认后刷新，女性保留基础衣片";
        if(item.Genre != 0) return "";
        if(item.AllowedEquipmentSlot == 5) return "该饰品没有已验证的角色模型，保留基础外观";
        return item.AllowedEquipmentSlot == 2
            ? "原武器外观尚未对应；装备时不显示武器，避免沿用上一把模型"
            : "原衣帽部件尚未对应；保留基础衣帽外观，不使用替代部件";
    }
}

internal sealed record CombatTestEquipmentBinding(long Authentication, long View, uint Character,
    int Generation, string Session, string MapEpoch, int GsMap, int ClientMap);
internal sealed record CombatTestEquipmentFrame(CombatTestEquipmentBinding Binding, long Revision,
    long ActorRevision, long PlayerRevision, IReadOnlyList<CombatTestItemSnapshot> Equipped,
    CombatTestWeaponAppearance? Weapon, string Diagnostic)
{ internal CombatTestClothingBinding? UpperBody {get;init;} }

// Holds an immutable admitted equipment projection even while map geometry is
// loading. Requests carry captured context; a late reply cannot bind a new view.
internal sealed class CombatTestEquipmentProjection
{
    private CombatTestEquipmentBinding? _binding;
    internal CombatTestEquipmentFrame? Frame { get; private set; }
    internal string Diagnostic { get; private set; } = "inactive";
    internal static bool ValidBinding(CombatTestEquipmentBinding? b) => b is not null && b.Authentication > 0 && b.View > 0 &&
        b.Character > 0 && b.Generation > 0 && !string.IsNullOrEmpty(b.Session) && !string.IsNullOrEmpty(b.MapEpoch) &&
        (b.GsMap,b.ClientMap) is (100,10025) or (105,10008);
    internal bool Bind(CombatTestEquipmentBinding binding)
    {
        if(!ValidBinding(binding)){Retire();return Reject("invalid_equipment_view_binding");}
        if(_binding == binding)return true;
        Retire();_binding=binding;Diagnostic="awaiting_equipment_snapshot";return true;
    }
    internal void Retire(){_binding=null;Frame=null;Diagnostic="inactive";}
    private bool Reject(string reason){Diagnostic=reason;return false;}
    internal bool TryApply(CombatTestEquipmentBinding captured, CombatTestState? state, bool saved)
    {
        if(!saved)return Reject("unsaved_equipment_snapshot");
        if(_binding is null || captured != _binding)return Reject("retired_or_mismatched_equipment_binding");
        if(state is null || !CombatTestItemGate.ValidInventory(state) || state.CharacterId != _binding.Character ||
            state.Generation != _binding.Generation || state.Map != _binding.GsMap || state.Revision < 0 ||
            state.ActorRevision < 1 || state.PlayerRevision < 1)return Reject("invalid_equipment_snapshot");
        var equipped = state.Items.Where(i=>i.EquipmentSlot>0).OrderBy(i=>i.EquipmentSlot).ToArray();
        var weapon = equipped.SingleOrDefault(i=>i.EquipmentSlot==2);
        if(state.EquippedWeaponType != (weapon?.WeaponType ?? -1) || weapon is not null &&
            (weapon.Genre != 0 || weapon.Detail is <0 or >14 || weapon.WeaponType != weapon.Detail))
            return Reject("equipment_weapon_type_conflict");
        if(Frame is { } old)
        {
            if(state.Revision < old.Revision || state.ActorRevision < old.ActorRevision || state.PlayerRevision < old.PlayerRevision)
                return Reject("equipment_revision_regression");
            if((state.Revision == old.Revision || state.PlayerRevision == old.PlayerRevision) && !equipped.SequenceEqual(old.Equipped))
                return Reject("equipment_same_revision_conflict");
        }
        var exact=CombatTestEquipmentAppearance.Find(weapon);
        string diagnostic=weapon is null?"unarmed":exact is null?"unmapped_weapon:"+$"{weapon.Genre}/{weapon.Detail}/{weapon.Particular}":exact.HasNoHandheldModel?"exact_weapon_without_hand_model:"+exact.UnityItem:"exact_weapon:"+exact.Resource;
        if(equipped.Any(i=>i.EquipmentSlot is 1 or 3 or 4 && CombatTestClothingAppearance.Find(i) is null))diagnostic+=";unmapped_clothing_using_base";
        Frame = new(_binding,state.Revision,state.ActorRevision,state.PlayerRevision,
            new ReadOnlyCollection<CombatTestItemSnapshot>(equipped),exact,diagnostic)
        {UpperBody=CombatTestClothingAppearance.Find(equipped.SingleOrDefault(i=>i.EquipmentSlot==1))};
        Diagnostic=diagnostic;return true;
    }
}
