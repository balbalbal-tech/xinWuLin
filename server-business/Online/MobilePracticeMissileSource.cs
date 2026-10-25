using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

// Independently pinned missile roots. Historical38/39 receipts and RNG remain
// unchanged;41 owns a single stage, explicit amplifier trace and selector.
internal static class MobilePracticeMissileSource
{
    internal static bool IsMissileRoot(int skill) => skill is 38 or 39 or 41;
    internal const string WeituoLedgerPolicy = "new-weituo38-sourceframe-ledger-v1";
    internal static string WeituoProfileSha256 { get; } = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        WeituoMissileSource.CompatibilityProfile + ";enemy=live-practice-exactknown-capability;one-ordinary-chain;order=observed-insertion;terrain=loaded-navigation-origin;no-special-cell;no-reflection;no-special-immunity;no-skill-filter;interval=0;vanish44=0;selection=independent-lcg1664525+1013904223-u32;not-native-libc-rand"))).ToLowerInvariant();
    internal const string DaxumiLedgerPolicy = "new-daxumi41-sourceframe-ledger-v1";
    internal static string DaxumiProfileSha256 { get; } = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        DaxumiMissileSource.CompatibilityProfile + ";externalPercent9e=3;single48;" + MobilePracticeSkillPolicy.DaxumiChainPolicy +
        ";enemy=live-practice-exactknown-capability;one-ordinary-chain;order=observed-insertion;terrain=loaded-navigation-origin;no-special-cell;no-reflection;no-special-immunity;no-skill-filter;interval=0;vanish44=0;selection=independent-lcg1664525+1013904223-u32;not-native-libc-rand"))).ToLowerInvariant();
    internal static int StageCount(int root) => root switch {38 or 39=>2,41=>1,_=>throw new NotSupportedException("missile_root")};
    internal static int MissileCount(int root,int stage) => (root,stage) switch
    {
        (38,0)=>RequireExistingMissileCount(WeituoSource.Row(38,1),38,2),
        (38,1)=>RequireExistingMissileCount(WeituoSource.Row(182,1),182,1),
        (39,0)=>RequireExistingMissileCount(WenshuSource.Row(39,1),39,2),
        (39,1)=>RequireExistingMissileCount(WenshuSource.Row(184,1),184,1),
        (41,0)=>1,_=>throw new NotSupportedException("missile_stage")
    };
    // The existing 2/1 allocation cap is still admission, not configurable
    // topology. Child count1 is the existing row's explicit no-override default.
    private static int RequireExistingMissileCount(LuohanSourceRow row,int skill,int expected)
    {
        if(row.SkillId!=skill||row.Level!=1||row.MissileCount!=expected)
            throw new InvalidDataException("missile_count_source_closed_profile");
        return row.MissileCount;
    }
    private static int RequireExistingWenshuNextWait(LuohanSourceRow row)
    {
        if(row.SkillId!=39||row.Level!=1||row.NextWaitRaw!=6)
            throw new InvalidDataException("wenshu_next_wait_source_closed_profile");
        return row.NextWaitRaw;
    }
    internal static LuohanSubTrace? DispatchSub(int root,int stage,uint bytes) => (root,stage) switch
    {(38 or 39,0)=>null,(38 or 39,1)=>SelectNext(root,bytes),(41,0)=>DaxumiSource.SelectStage(bytes,MobilePracticeSkillPolicy.Profile),_=>throw new NotSupportedException("missile_stage")};
    internal static string LedgerPolicy(int root) => root switch
    { 41 => DaxumiLedgerPolicy, 38 => WeituoLedgerPolicy, 39 => MobilePracticeSkillPolicy.WenshuLedgerPolicy, _ => throw new NotSupportedException("missile_root") };
    internal static int StageSkill(int root, int stage) => (root, stage) switch
    { (41, 0) => 41, (38, 0) => 38, (38, 1) => 182, (39, 0) => 39, (39, 1) => 184, _ => throw new NotSupportedException("missile_stage") };
    internal static int NextWait(int root) => root switch
    { 38 => WeituoSource.Row(38, 1).NextWaitRaw, 39 => RequireExistingWenshuNextWait(WenshuSource.Row(39,1)), _ => throw new NotSupportedException("missile_root") };
    internal static LuohanSubTrace SelectNext(int root, uint bytes) => root switch
    { 38 => WeituoSource.SelectNext(bytes, MobilePracticeSkillPolicy.Profile), 39 => WenshuSource.Select(bytes), _ => throw new NotSupportedException("missile_root") };
    internal static (int Prototype, int Width, int DelayFrames, int LifeFrames) Allocation(int root, int stage, int ordinal)
    {
        if (root == 41) {var d=DaxumiMissileSource.Allocation(stage,ordinal);return(d.Prototype,d.Width,d.DelayFrames,d.LifeFrames);}
        if (root == 39) return MobileWenshuCollision.Allocation(stage, ordinal);
        if (root != 38) throw new NotSupportedException("missile_root");
        var value = WeituoMissileSource.Allocation(stage, ordinal);
        return (value.Prototype, value.Width, value.DelayFrames, value.LifeFrames);
    }
    internal static MobileWenshuCollision.TickAction InspectTick(int root, int stage, int ordinal, long dispatched,
        long frame, long? activated, long? collided)
    {
        if(root==41)return DaxumiMissileSource.InspectTick(stage,ordinal,dispatched,frame,activated,collided) switch
        {
            DaxumiMissileSource.TickAction.Wait=>MobileWenshuCollision.TickAction.Wait,
            DaxumiMissileSource.TickAction.Activate=>MobileWenshuCollision.TickAction.Activate,
            DaxumiMissileSource.TickAction.ProbeCollision=>MobileWenshuCollision.TickAction.ProbeCollision,
            DaxumiMissileSource.TickAction.Retire=>MobileWenshuCollision.TickAction.Retire,
            _=>throw new NotSupportedException("missile_tick")
        };
        if (root == 39) return MobileWenshuCollision.InspectTick(stage, ordinal, dispatched, frame, activated, collided);
        if (root != 38) throw new NotSupportedException("missile_root");
        return WeituoMissileSource.InspectTick(stage, ordinal, dispatched, frame, activated, collided) switch
        {
            WeituoMissileSource.TickAction.Wait => MobileWenshuCollision.TickAction.Wait,
            WeituoMissileSource.TickAction.Activate => MobileWenshuCollision.TickAction.Activate,
            WeituoMissileSource.TickAction.ProbeCollision => MobileWenshuCollision.TickAction.ProbeCollision,
            WeituoMissileSource.TickAction.Retire => MobileWenshuCollision.TickAction.Retire,
            _ => throw new NotSupportedException("missile_tick")
        };
    }
    internal readonly record struct Impact(LuohanImpactTrace Trace,DaxumiImpactTrace? Daxumi);
    internal static Impact Resolve(int root,int stage,int hp,uint probability)
    {
        if(root==41)
        {
            var d=DaxumiSource.Resolve(StageSkill(root,stage),1,MobilePracticeSkillPolicy.Profile,
                MobilePracticeSkillPolicy.DaxumiExternalPercentDefense,hp,probability);
            // Historical generic consumers retain their summary shape; durable
            // receipts also carry and replay the complete independent ID4 trace.
            return new(new(d.SeedBefore,d.SeedAfter,d.HitRate,d.HitDraw,d.FactorProbability,d.FactorDraw,null,d.Damage,d.Outcome),d);
        }
        return new(root switch
        {
            38=>WeituoSource.Resolve(StageSkill(root,stage),1,MobilePracticeSkillPolicy.Profile,hp,probability),
            39=>LuohanSource.Resolve(WenshuSource.Row(StageSkill(root,stage),1),MobilePracticeSkillPolicy.Profile,hp,probability),
            _=>throw new NotSupportedException("missile_root")
        },null);
    }
    internal static uint Selection(StoredMobilePracticeSkill owner, int root) => (root switch
    { 41 => owner.DaxumiSelectionSeed, 38 => owner.WeituoSelectionSeed, 39 => owner.SelectionSeed, _ => throw new NotSupportedException("missile_root") })
        ?? throw new InvalidDataException("missile_selection_owner_missing");
    internal static StoredMobilePracticeSkill WithSelection(StoredMobilePracticeSkill owner, int root, uint value) => root switch
    { 41 => owner with { DaxumiSelectionSeed = value }, 38 => owner with { WeituoSelectionSeed = value }, 39 => owner with { SelectionSeed = value }, _ => throw new NotSupportedException("missile_root") };
}
