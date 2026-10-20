using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record MobileSelfSupportCast(
    [property:JsonRequired] long Sequence,[property:JsonRequired] uint Serial,
    [property:JsonRequired] string OperationId,[property:JsonRequired] string RequestHash,
    [property:JsonRequired] string Session,[property:JsonRequired] int MapId,
    [property:JsonRequired] long AcceptedMs,[property:JsonRequired] long DeathCount,
    [property:JsonRequired] int MpBefore,[property:JsonRequired] int MpAfter,[property:JsonRequired] int MaxMp,
    [property:JsonRequired] long PlayerRevision,[property:JsonRequired] long ActorRevision,[property:JsonRequired] long MetricRevision,
    [property:JsonRequired] string Status,[property:JsonRequired] long? EndedMs,[property:JsonRequired] string Reason);
internal sealed record StoredMobileSelfSupport(
    [property:JsonRequired] string PolicyId,[property:JsonRequired] string SourceRowSha256,
    [property:JsonRequired] uint CharacterId,[property:JsonRequired] int Generation,
    [property:JsonRequired] IReadOnlyList<MobileSelfSupportCast> Casts);
internal sealed record MobileSelfSupportMitigation(
    [property:JsonRequired] string PolicyId,[property:JsonRequired] long CastSequence,
    [property:JsonRequired] string Session,[property:JsonRequired] int MapId,
    [property:JsonRequired] long DeathCount,[property:JsonRequired] long AppliedMs,
    [property:JsonRequired] int SourceDamage,[property:JsonRequired] int AppliedDamage);
internal static class MobileSelfSupportLedger
{
    internal static bool Token(string value)=>value is{Length:64}&&value.All(char.IsAsciiHexDigit);
    internal static bool Session(string value)=>value is{Length:32}&&value.All(char.IsAsciiHexDigit);
    internal static long ReadyAt(StoredMobileSelfSupport? s)=>s?.Casts.LastOrDefault() is{} c?checked(c.AcceptedMs+MobileSelfSupportContract.CooldownMs):0;
    internal static ulong Instance(uint character,long sequence)=>((ulong)character<<32)|0x80000000u|checked((uint)sequence);
    internal static void Validate(StoredMobileSelfSupport s,uint id,int generation)
    {
        if(s.PolicyId!=MobileSelfSupportContract.PolicyId||s.SourceRowSha256!=MobileSelfSupportContract.SourceRowSha256||s.CharacterId!=id||s.Generation!=generation||
            s.Casts is not{Count:>=1 and <=MobileSelfSupportContract.MaximumCasts})throw new InvalidDataException("support_owner_shape");
        long prior=0;var operations=new HashSet<string>();
        for(int i=0;i<s.Casts.Count;i++)
        {
            var c=s.Casts[i];
            if(c.Sequence!=i+1L||c.Serial==0||!Token(c.OperationId)||!Token(c.RequestHash)||!operations.Add(c.OperationId)||!Session(c.Session)||c.MapId is not(25 or 8)||
                c.AcceptedMs<0||c.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-MobileSelfSupportContract.CooldownMs||i>0&&c.AcceptedMs<prior+MobileSelfSupportContract.CooldownMs||
                c.DeathCount<0||c.MaxMp!=110||c.MpBefore<MobileSelfSupportContract.ManaCost||c.MpBefore>c.MaxMp||c.MpAfter!=c.MpBefore-MobileSelfSupportContract.ManaCost||
                c.PlayerRevision<2||c.ActorRevision<2||c.MetricRevision<2||c.Status is not("pending" or "completed" or "cancelled")||
                (c.Status=="pending"?(i!=s.Casts.Count-1||c.EndedMs is not null||c.Reason!=""):
                    c.EndedMs is null||c.EndedMs<c.AcceptedMs||c.Status=="completed"&&(c.EndedMs<c.AcceptedMs+MobileSelfSupportContract.StopMs||c.Reason!="completed")||
                    c.Status=="cancelled"&&c.Reason is not("scope_retired" or "movement" or "death" or "weapon_changed" or "cold_load")))
                throw new InvalidDataException("support_cast_shape");
            prior=c.AcceptedMs;
        }
    }
    // Millisecond wall time is not an ordering key. Preserve already committed
    // witnesses while forbidding every new benefit after cancellation (Mitigate).
    internal static long CancellationEndedMs(MobileSelfSupportCast c,long now,IEnumerable<MobileSelfSupportMitigation?> witnesses)
    {
        long ended=now;
        foreach(var w in witnesses)
            if(w is not null&&w.CastSequence==c.Sequence)ended=Math.Max(ended,checked(w.AppliedMs+1));
        return ended;
    }
    internal static bool Active(MobileSelfSupportCast c,long now,string session,int map,long deathCount)=>
        c.Session==session&&c.MapId==map&&c.DeathCount==deathCount&&now>=c.AcceptedMs&&now<c.AcceptedMs+MobileSelfSupportContract.DurationMs&&
        (c.Status!="cancelled"||c.EndedMs>now);
    internal static MobileSelfSupportMitigation? Mitigate(StoredMobileSelfSupport? s,long now,string session,int map,long deaths,int damage)
    {
        if(damage<0)throw new InvalidDataException("support_negative_damage");
        var c=s?.Casts.LastOrDefault();
        return c is not null&&c.Status!="cancelled"&&Active(c,now,session,map,deaths)?new(MobileSelfSupportContract.PolicyId,c.Sequence,session,map,deaths,now,damage,MobileSelfSupportContract.Reduce(damage)):null;
    }
    internal static void ValidateMitigation(StoredMobileSelfSupport? s,MobileSelfSupportMitigation w,long now,int damage,int applied)
    {
        var c=s?.Casts.SingleOrDefault(c=>c.Sequence==w.CastSequence);
        if(c is null||w.PolicyId!=MobileSelfSupportContract.PolicyId||w.AppliedMs!=now||w.SourceDamage!=damage||w.AppliedDamage!=applied||
            applied!=MobileSelfSupportContract.Reduce(damage)||!Active(c,now,w.Session,w.MapId,w.DeathCount))
            throw new InvalidDataException("support_mitigation_replay");
    }
}
