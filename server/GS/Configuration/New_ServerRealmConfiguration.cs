using System.Security.Cryptography;

namespace Recovered.GS.Configuration;

/// <summary>NEW owned startup snapshot for original GetRealmType (0xe4e575).
/// It exposes the two actual configuration-derived signed I32 fields, not a VM constant.</summary>
public sealed class New_ServerRealmConfiguration
{
    public string SourcePath { get; }
    public bool FileLoaded { get; }
    public string? SourceSha256 { get; }
    public string? FileReadFailure { get; }
    public int RealmTypeReadStatus { get; }
    public int IsMatchRealmReadStatus { get; }
    private readonly int _realmType;
    private readonly int _isMatchRealm;

    private New_ServerRealmConfiguration(string path, byte[] bytes, bool loaded, string? failure)
    {
        SourcePath = path;
        FileLoaded = loaded;
        FileReadFailure = failure;
        SourceSha256 = loaded ? Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() : null;
        var ini = new KIniFile(bytes);
        // 0x4b013a writes RealmType first. 0x4b0143 clears the second field;
        // 0x4b017f then uses the Boolean getter, not the integer getter.
        var realm = ini.Recovered_GetInteger("Server"u8, "RealmType"u8, 0);
        _realmType = realm.Value;
        RealmTypeReadStatus = realm.Status;
        int match = 0;
        IsMatchRealmReadStatus = ini.Recovered_GetBoolean("Server"u8, "IsMatchRealm"u8, ref match);
        _isMatchRealm = match;
    }

    public static New_ServerRealmConfiguration Load(string serverConfigurationPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serverConfigurationPath);
        string path = Path.GetFullPath(serverConfigurationPath);
        byte[] bytes;
        try { bytes = File.ReadAllBytes(path); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // F56B28(path,0,1): open failure creates an empty INI; startup continues.
            // Keep the failure observable, and never label this as loaded source bytes.
            return new(path, [], false, error.GetType().Name);
        }
        // Existing KIniFile safe-subset guards (including atoi overflow) still throw.
        // They are not silently converted into successful original parse behavior.
        return new(path, bytes, true, null);
    }

    // Lua binding must push both numbers in this order and return exactly two values.
    public (int RealmType, int IsMatchRealm) GetRealmType() => (_realmType, _isMatchRealm);
}
