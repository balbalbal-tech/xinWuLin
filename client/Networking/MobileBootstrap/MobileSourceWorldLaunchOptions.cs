using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public static class MobileSourceWorldLaunchOptions
{
    public const string ProfileFlag = "--mobile-bootstrap-profile";
    public const string ContractFlag = "--mobile-source-world-contract";
    public const string CatalogFlag = "--mobile-source-visual-catalog";
    public const string EvidenceFlag = "--mobile-source-visual-evidence";
    public const string EvidencePinFlag = "--mobile-source-visual-pin";
    public const string Notice = "原GS地图展示验证，战斗未启用";
    public static SourceNpcClientConfiguration? Parse(string[] args, bool mobileWorld)
    {
        string? Read(string flag)
        {
            var hits = args.Select((value, index) => (value, index)).Where(x => x.value.StartsWith(flag, StringComparison.Ordinal)).ToArray();
            if (hits.Length == 0) return null;
            if (hits.Length != 1 || hits[0].value != flag || hits[0].index + 1 >= args.Length || args[hits[0].index + 1].StartsWith("--", StringComparison.Ordinal))
                throw new InvalidDataException("source_world_launch_flag:" + flag);
            return args[hits[0].index + 1];
        }
        var profile = Read(ProfileFlag); var contract = Read(ContractFlag); var catalog = Read(CatalogFlag); var evidence = Read(EvidenceFlag); var evidencePin = Read(EvidencePinFlag);
        if (profile is null && contract is null && catalog is null && evidence is null && evidencePin is null) return null;
        if (!mobileWorld || profile != SourceWorldWire.Profile || contract is null || catalog is null || evidence is null)
            throw new InvalidDataException("source_world_launch_requires_isolated_profile");
        var allowed = new HashSet<string>(StringComparer.Ordinal) { ProfileFlag, ContractFlag, CatalogFlag, EvidenceFlag, EvidencePinFlag };
        if (args.Any(x => x.StartsWith("--mobile-", StringComparison.Ordinal) && !allowed.Contains(x) && !MobileSourceFixedLaunchOptions.IsFlag(x)))
            throw new InvalidDataException("source_world_launch_mixed_profile");
        static byte[] FileBytes(string path, int budget)
        {
            if (!Path.IsPathFullyQualified(path)) throw new InvalidDataException("source_world_launch_absolute_path");
            try {
                using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                if (file.Length is < 1 || file.Length > budget) throw new InvalidDataException("source_world_launch_file_budget");
                var bytes = new byte[checked((int)file.Length)]; file.ReadExactly(bytes); return bytes;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            { throw new InvalidDataException("source_world_launch_file_unavailable", error); }
        }
        var publicContract = SourceNpcRoster.Decode<SourceWorldPublicContract>(FileBytes(contract, SourceWorldWire.MaximumFramePayloadBytes));
        var catalogBytes = FileBytes(catalog, SourceVisualCatalog.MaximumJsonBytes);
        var evidenceBytes = FileBytes(evidence, SourceVisualCatalog.MaximumJsonBytes);
        var visuals = evidencePin is null ? SourceVisualCatalog.Load(catalogBytes, evidenceBytes) :
            SourceVisualCatalog.Load(catalogBytes, evidenceBytes, evidencePin);
        return new(publicContract, visuals);
    }
}
