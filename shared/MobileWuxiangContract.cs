namespace Jianxia2.Shared;

// Exact source identity, with an intentionally separate NEW execution policy.
// This is not the native state dispatcher and grants no original immunity.
public static class MobileWuxiangContract
{
    public const string PolicyId="NEW-mobile-wuxiang-l1-npc701-pool-v1";
    public const int GsSkillId=53,UnitySpellId=11057,GsWeaponMask=256;
    public const uint WeaponType=1010;
    public const int ManaCost=100,CastMs=500,DurationMs=30000,CooldownMs=120000;
    public const int MaximumCasts=256,MaximumWitnesses=512;
    public const string SourceLuaSha256="4c87d994f78d75e1556ebd41f45b51987bc9720760a743de01e53931634d3510";
    public const string UnityLuaSha256="3ce3b7fc28116fdceab0282d13eb401110934b981ace649d6a6923b1613a504f";
    // Only this already-owned NEW ordinary retaliation domain is admitted.
    public const string CounterDomain="NEW-root105-npc701-retaliation";
    public const string Differences="NEW普通L1试用，仅真实锡杖1010，原L1消耗100MP；按当前NEW根骨10投影为有限吸收池1030，仅抵消泉州测试怪701权威反击，30秒、冷却120秒。施法500ms须停步，中途移动/死亡/切图不退款；原动作采用NEW1.25倍速、仅自身与已协商同场当前已知玩家可见。未恢复原学习、免疫、子招、全部外功来源或盾体特效。";
}
