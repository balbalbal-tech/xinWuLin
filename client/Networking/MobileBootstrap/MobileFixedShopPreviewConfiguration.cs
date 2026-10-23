using System.Security.Cryptography;
using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Explicit same-version opt-in. Fixed visual negotiation alone is not support.
public sealed class MobileFixedShopPreviewConfiguration
{
    private readonly SourceFixedShopPreviewCapability[] capabilities;
    public SourceFixedShopPreviewIdentity Identity { get; }
    public string ContractSha256 { get; }
    public IReadOnlyList<SourceFixedShopPreviewCapability> Capabilities { get; }
    public MobileFixedShopPreviewConfiguration(byte[] bytes,string expectedSha256,SourceFixedIdentity expectedFixed)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        SourceFixedWire.ValidateIdentity(expectedFixed);
        if(expectedSha256 is not {Length:64}||expectedSha256.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f'))||
            bytes.Length is <1 or >SourceFixedShopPreviewWire.MaximumPayloadBytes)throw new InvalidDataException("fixed_preview_contract_pin");
        ContractSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if(ContractSha256!=expectedSha256)throw new InvalidDataException("fixed_preview_contract_hash");
        var contract=SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPublicContract>(bytes);
        if(contract.Identity.Fixed!=expectedFixed)throw new InvalidDataException("fixed_preview_contract_fixed_identity");
        Identity=contract.Identity;capabilities=(SourceFixedShopPreviewCapability[])contract.Capabilities.Clone();
        Capabilities=Array.AsReadOnly(capabilities);
    }
    internal bool Matches(SourceFixedShopPreviewCapability[] value)=>value is not null&&value.Select(x=>x.OriginIdentitySha256).Distinct(StringComparer.Ordinal).Count()==value.Length&&value.All(row=>capabilities.Contains(row));
}
