using System;
using System.IO;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;

namespace ManagedAssemblyEvidence;

public sealed record DeclaredFile(string Path, long Bytes, string Sha256, string FullName, Guid Mvid);

public sealed class Evidence
{
    public string Status { get; set; } = "LOADED_METADATA_OBSERVED_DISK_UNCHECKED";
    public string LoadedFullName { get; init; } = "";
    public Guid LoadedMvid { get; init; }
    public string LoadedLocation { get; init; } = "";
    public bool LoadedLocationEmpty => LoadedLocation.Length == 0;
    public string DeclaredFilePath { get; init; } = "";
    public long? DeclaredFileBytes { get; set; }
    public string? DeclaredFileSha256 { get; set; }
    public string? DeclaredFileFullName { get; set; }
    public Guid? DeclaredFileMvid { get; set; }
    public bool DiskHashIsLoadedMemoryHash => false;
    public bool MappedBackingPathProven => false;
}

public sealed class IdentityFailure : Exception
{
    public string Code { get; }
    public Evidence Evidence { get; }
    public IdentityFailure(string code, Evidence evidence, Exception? inner = null)
        : base(code, inner) { Code = code; Evidence = evidence; }
}

public static class IdentityInspector
{
    public const int MaximumFileBytes = 2 * 1024 * 1024;
    public static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    // This is a declared-file reader, not an assembly-memory or mapped-file reader.
    public static byte[] ReadBounded(string explicitPath)
    {
        using FileStream file = new(explicitPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (file.Length is < 1 or > MaximumFileBytes) throw new InvalidDataException("disk_size_bound");
        byte[] bytes = new byte[checked((int)file.Length)];
        file.ReadExactly(bytes);
        if (file.ReadByte() != -1) throw new InvalidDataException("disk_changed_length");
        return bytes;
    }

    public static (string FullName, Guid Mvid) ReadRaw(byte[] bytes)
    {
        using MemoryStream stream = new(bytes, writable: false);
        using PEReader pe = new(stream);
        if (!pe.HasMetadata) throw new BadImageFormatException("no_metadata");
        MetadataReader metadata = pe.GetMetadataReader();
        if (!metadata.IsAssembly) throw new BadImageFormatException("not_assembly");
        AssemblyDefinition definition = metadata.GetAssemblyDefinition();
        // The new probe intentionally uses an ordinary unsigned, non-retargetable .NET assembly.
        // No strong-name/signature/WindowsRuntime or general display-name support is claimed.
        if (definition.Flags != 0 || !definition.PublicKey.IsNil)
            throw new BadImageFormatException("unsupported_assembly_flags_or_key");
        string name = metadata.GetString(definition.Name);
        string culture = definition.Culture.IsNil ? "" : metadata.GetString(definition.Culture);
        if (name.Length == 0 || name.IndexOfAny(new[] { ',', '=', '\\', '"' }) >= 0 || culture.Length != 0)
            throw new BadImageFormatException("unsupported_name_or_culture");
        string fullName = name + ", Version=" + definition.Version + ", Culture=neutral, PublicKeyToken=null";
        return (fullName, metadata.GetGuid(metadata.GetModuleDefinition().Mvid));
    }

    public static Evidence Inspect(Assembly loaded, DeclaredFile expected)
    {
        // Preserve real loaded metadata even if every subsequent disk check fails.
        Evidence result = new()
        {
            LoadedFullName = loaded.FullName ?? throw new InvalidDataException("loaded_full_name_missing"),
            LoadedMvid = loaded.ManifestModule.ModuleVersionId,
            LoadedLocation = loaded.Location,
            DeclaredFilePath = expected.Path
        };
        void Need(bool condition, string code)
        {
            if (!condition) throw new IdentityFailure(code, result);
        }
        try
        {
            Need(result.LoadedFullName == expected.FullName, "loaded_full_name_mismatch");
            Need(result.LoadedMvid == expected.Mvid, "loaded_mvid_mismatch");
            Need(System.IO.Path.IsPathFullyQualified(expected.Path), "declared_path_not_absolute");
            Need(System.IO.Path.GetFullPath(expected.Path) == expected.Path, "declared_path_not_canonical");
            if (!result.LoadedLocationEmpty)
            {
                Need(System.IO.Path.IsPathFullyQualified(result.LoadedLocation), "loaded_location_not_absolute");
                Need(System.IO.Path.GetFullPath(result.LoadedLocation) == expected.Path, "loaded_location_differs");
            }
            Need(expected.Bytes is > 0 and <= MaximumFileBytes, "expected_size_bound");
            Need(expected.Sha256.Length == 64 && expected.Sha256 == expected.Sha256.ToLowerInvariant()
                && Array.TrueForAll(expected.Sha256.ToCharArray(), c => c is >= '0' and <= '9' or >= 'a' and <= 'f'),
                "expected_sha_format");
            // Only explicit declared path is used. Empty Location does not choose or skip the file.
            Need((File.GetAttributes(expected.Path) & FileAttributes.ReparsePoint) == 0, "declared_file_reparse");
            byte[] bytes = ReadBounded(expected.Path);
            result.DeclaredFileBytes = bytes.Length;
            result.DeclaredFileSha256 = Sha(bytes);
            Need(bytes.LongLength == expected.Bytes, "disk_size_mismatch");
            Need(result.DeclaredFileSha256 == expected.Sha256, "disk_sha_mismatch");
            var raw = ReadRaw(bytes);
            result.DeclaredFileFullName = raw.FullName;
            result.DeclaredFileMvid = raw.Mvid;
            Need(raw.FullName == expected.FullName, "disk_full_name_mismatch");
            Need(raw.Mvid == expected.Mvid, "disk_mvid_mismatch");
            result.Status = "LOADED_METADATA_AND_DECLARED_FILE_ACCEPTED";
            return result;
        }
        catch (IdentityFailure) { throw; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or BadImageFormatException
            or ArgumentException or InvalidOperationException)
        {
            throw new IdentityFailure("declared_file_unreadable_or_invalid", result, error);
        }
    }
}
