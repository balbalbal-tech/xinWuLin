namespace Jianxia2.Shared;

// A source study slot proves player-facing identity, not learned status, native
// execution, or interchangeable GS/Unity weapon masks. GsSkillId=0 is unresolved.
public sealed record PlayerSkillSource(int ClientSkillId,int GsSkillId,string Name,string Lane,
    bool Passive,bool UnityAttackFlag,int UnityWeaponMask,int? GsWeaponMask,int? GsType,IReadOnlyList<int> CareerIds);
public static partial class PlayerSkillCatalog
{
    public const string OriginalUnityCommit="10997606fbcb870f23762487239e6a5fa9f7db72";
    public static IReadOnlyList<PlayerSkillSource> All {get;}
    private static readonly IReadOnlyDictionary<int,PlayerSkillSource> ByClient;
    private static readonly IReadOnlyDictionary<int,PlayerSkillSource> ByGs;
    static PlayerSkillCatalog()
    { All=Array.AsReadOnly(SourceRows); ByClient=SourceRows.ToDictionary(x=>x.ClientSkillId); ByGs=SourceRows.Where(x=>x.GsSkillId>0).ToDictionary(x=>x.GsSkillId); }
    public static bool TryByClient(int id,out PlayerSkillSource value)=>ByClient.TryGetValue(id,out value!);
    public static bool TryByGs(int id,out PlayerSkillSource value)=>ByGs.TryGetValue(id,out value!);
    public static bool Matches(int gs,int client)=>TryByGs(gs,out var value)&&value.ClientSkillId==client;
}
