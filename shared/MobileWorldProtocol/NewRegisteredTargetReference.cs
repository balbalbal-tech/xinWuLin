namespace Jianxia2.MobileWorldProtocol;
// Syntax-only wire reference. Host resolves the canonical server roster; no data
// in this DTO supplies pointer, source attributes, mana cost or damage authority.
public sealed record NewRegisteredTargetReference(uint Uid,string WorldEpoch,ulong WorldInstance,long CreationGeneration,string PopulationDigest,string HealthDomainId)
{
    public static bool IsValid(NewRegisteredTargetReference r)=>r.Uid>0&&r.WorldInstance>0&&r.CreationGeneration>0&&r.WorldEpoch is{Length:32}&&r.WorldEpoch.All(char.IsAsciiHexDigit)&&r.PopulationDigest is{Length:64}&&r.PopulationDigest.All(char.IsAsciiHexDigit)&&r.HealthDomainId is{Length:64}&&r.HealthDomainId.All(char.IsAsciiHexDigit);
}
