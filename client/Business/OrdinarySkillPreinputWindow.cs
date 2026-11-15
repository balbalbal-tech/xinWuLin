namespace Jianxia2.Client.Business;
// NEW local monotonic lifetime only; not a server cooldown or authority predicate.
internal static class OrdinarySkillPreinputWindow
{
    internal const ulong TtlMs=3000;
    internal static bool Expired(ulong now,ulong created)=>now<created||now-created>=TtlMs;
}
