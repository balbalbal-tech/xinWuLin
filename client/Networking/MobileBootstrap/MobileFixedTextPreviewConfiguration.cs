using System.Security.Cryptography;
using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Explicit same-version opt-in. Fixed visual negotiation alone is not support.
public sealed class MobileFixedTextPreviewConfiguration
{
    private readonly SourceFixedTextPreviewCapability[] capabilities;
    public SourceFixedTextPreviewIdentity Identity { get; }
    public string ContractSha256 { get; }
    public IReadOnlyList<SourceFixedTextPreviewCapability> Capabilities { get; }
    public MobileFixedTextPreviewConfiguration(byte[] bytes,string expectedSha256,SourceFixedIdentity expectedFixed)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        SourceFixedWire.ValidateIdentity(expectedFixed);
        if(expectedSha256 is not {Length:64}||expectedSha256.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f'))||
            bytes.Length is <1 or >SourceFixedTextPreviewWire.MaximumPayloadBytes)throw new InvalidDataException("fixed_text_preview_contract_pin");
        ContractSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if(ContractSha256!=expectedSha256)throw new InvalidDataException("fixed_text_preview_contract_hash");
        var contract=SourceFixedTextPreviewWire.Decode<SourceFixedTextPreviewPublicContract>(bytes);
        if(contract.Identity.Fixed!=expectedFixed)throw new InvalidDataException("fixed_text_preview_contract_fixed_identity");
        Identity=contract.Identity;capabilities=(SourceFixedTextPreviewCapability[])contract.Capabilities.Clone();
        Capabilities=Array.AsReadOnly(capabilities);
    }
    internal bool BodyMatches(string origin,string body)=>capabilities.Any(c=>c.OriginIdentitySha256==origin&&c.BodySha256==Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(body))).ToLowerInvariant());
    internal bool Matches(SourceFixedTextPreviewCapability[] value)=>value is not null&&value.Select(x=>x.OriginIdentitySha256).Distinct(StringComparer.Ordinal).Count()==value.Length&&value.All(row=>capabilities.Contains(row));
}
