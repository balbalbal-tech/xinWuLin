using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public static class MobileSourceFixedLaunchOptions
{
    public const string ContractFlag = "--mobile-fixed-contract";
    public const string CatalogFlag = "--mobile-fixed-catalog";
    public const string EvidenceFlag = "--mobile-fixed-evidence";
    public const string EvidencePinFlag = "--mobile-fixed-pin";
    internal static bool IsFlag(string value) => value is ContractFlag or CatalogFlag or EvidenceFlag or EvidencePinFlag;
    public static SourceFixedClientConfiguration? Parse(string[] args, SourceNpcClientConfiguration? dynamicConfiguration)
    {
        var result = ParseIndependent(args);
        if (result is not null && dynamicConfiguration is null)
            throw new InvalidDataException("source_fixed_launch_requires_independent_pins");
        return result;
    }
    // The combined launch parser validates this complete configuration before
    // permitting an explicitly opted-in empty dynamic configuration.
    internal static SourceFixedClientConfiguration? ParseIndependent(string[] args)
    {
        string? Read(string flag)
        {
            var hits = args.Select((value, index) => (value, index)).Where(x => x.value.StartsWith(flag, StringComparison.Ordinal)).ToArray();
            if (hits.Length == 0) return null;
            if (hits.Length != 1 || hits[0].value != flag || hits[0].index + 1 >= args.Length || args[hits[0].index + 1].StartsWith("--", StringComparison.Ordinal))
                throw new InvalidDataException("source_fixed_launch_flag:" + flag);
            return args[hits[0].index + 1];
        }
        var contract = Read(ContractFlag); var catalog = Read(CatalogFlag); var evidence = Read(EvidenceFlag); var pin = Read(EvidencePinFlag);
        if (contract is null && catalog is null && evidence is null && pin is null) return null;
        if (contract is null || catalog is null || evidence is null || pin is null)
            throw new InvalidDataException("source_fixed_launch_requires_independent_pins");
        static byte[] FileBytes(string path, int budget)
        {
            if (!Path.IsPathFullyQualified(path)) throw new InvalidDataException("source_fixed_launch_absolute_path");
            try
            {
                using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                if (file.Length is < 1 || file.Length > budget) throw new InvalidDataException("source_fixed_launch_file_budget");
                var bytes = new byte[checked((int)file.Length)]; file.ReadExactly(bytes); return bytes;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            { throw new InvalidDataException("source_fixed_launch_file_unavailable", error); }
        }
        var publicContract = SourceFixedWire.Decode<SourceFixedPublicContract>(FileBytes(contract, SourceFixedWire.MaximumFramePayloadBytes));
        var visuals = SourceVisualCatalog.LoadForFixedPopulation(FileBytes(catalog, SourceVisualCatalog.MaximumJsonBytes),
            FileBytes(evidence, SourceVisualCatalog.MaximumJsonBytes), pin);
        return new(publicContract, visuals);
    }
}
