using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

// Exactly two independently pinned roots. Legacy 39 policy/receipts/RNG are
// unchanged; 38 owns a separate optional lesson and cell-selection stream.
internal static class MobilePracticeMissileSource
{
    internal static bool IsMissileRoot(int skill) => skill is 38 or 39;
    internal const string WeituoLedgerPolicy = "new-weituo38-sourceframe-ledger-v1";
    internal static string WeituoProfileSha256 { get; } = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        WeituoMissileSource.CompatibilityProfile + ";enemy=live-practice-exactknown-capability;one-ordinary-chain;order=observed-insertion;terrain=loaded-navigation-origin;no-special-cell;no-reflection;no-special-immunity;no-skill-filter;interval=0;vanish44=0;selection=independent-lcg1664525+1013904223-u32;not-native-libc-rand"))).ToLowerInvariant();
    internal static string LedgerPolicy(int root) => root switch
    { 38 => WeituoLedgerPolicy, 39 => MobilePracticeSkillPolicy.WenshuLedgerPolicy, _ => throw new NotSupportedException("missile_root") };
    internal static int StageSkill(int root, int stage) => (root, stage) switch
    { (38, 0) => 38, (38, 1) => 182, (39, 0) => 39, (39, 1) => 184, _ => throw new NotSupportedException("missile_stage") };
    internal static int NextWait(int root) => root switch
    { 38 => WeituoSource.Row(38, 1).NextWaitRaw, 39 => 6, _ => throw new NotSupportedException("missile_root") };
    internal static LuohanSubTrace SelectNext(int root, uint bytes) => root switch
    { 38 => WeituoSource.SelectNext(bytes, MobilePracticeSkillPolicy.Profile), 39 => WenshuSource.Select(bytes), _ => throw new NotSupportedException("missile_root") };
    internal static (int Prototype, int Width, int DelayFrames, int LifeFrames) Allocation(int root, int stage, int ordinal)
    {
        if (root == 39) return MobileWenshuCollision.Allocation(stage, ordinal);
        if (root != 38) throw new NotSupportedException("missile_root");
        var value = WeituoMissileSource.Allocation(stage, ordinal);
        return (value.Prototype, value.Width, value.DelayFrames, value.LifeFrames);
    }
    internal static MobileWenshuCollision.TickAction InspectTick(int root, int stage, int ordinal, long dispatched,
        long frame, long? activated, long? collided)
    {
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
    internal static LuohanImpactTrace Resolve(int root, int stage, int hp, uint probability) => root switch
    {
        38 => WeituoSource.Resolve(StageSkill(root, stage), 1, MobilePracticeSkillPolicy.Profile, hp, probability),
        39 => LuohanSource.Resolve(WenshuSource.Row(StageSkill(root, stage), 1), MobilePracticeSkillPolicy.Profile, hp, probability),
        _ => throw new NotSupportedException("missile_root")
    };
    internal static uint Selection(StoredMobilePracticeSkill owner, int root) => (root switch
    { 38 => owner.WeituoSelectionSeed, 39 => owner.SelectionSeed, _ => throw new NotSupportedException("missile_root") })
        ?? throw new InvalidDataException("missile_selection_owner_missing");
    internal static StoredMobilePracticeSkill WithSelection(StoredMobilePracticeSkill owner, int root, uint value) => root switch
    { 38 => owner with { WeituoSelectionSeed = value }, 39 => owner with { SelectionSeed = value }, _ => throw new NotSupportedException("missile_root") };
}
