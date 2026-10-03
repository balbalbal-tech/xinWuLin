using System.Security.Cryptography;
using System.Text;

namespace Recovered.GS.ScriptStartup;

public enum Recovered_TableObservationKind { NotSupplied, KnownOpenFailure, Unknown, OpenedVerifiedBytes }

/// <summary>NEW immutable caller observation; no filesystem probing or source-precedence policy.</summary>
public sealed class Recovered_TableObservation
{
    public const int MaxInputBytes = 1024 * 1024; // NEW catalogue budget, not an original limit.
    private readonly byte[] _bytes;
    public Recovered_TableObservationKind Kind { get; }
    public string Profile { get; }
    public string? SourceSha256 { get; }
    public string? CalculatedGitBlobSha1 { get; }
    public int ByteCount => _bytes.Length;

    private Recovered_TableObservation(Recovered_TableObservationKind kind, string profile, byte[]? bytes = null,
        string? sha = null, string? blob = null)
    {
        Kind = kind; Profile = profile; _bytes = bytes ?? [];
        SourceSha256 = sha; CalculatedGitBlobSha1 = blob;
    }

    private static void ValidateProfile(string profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.Length is < 1 or > 128 || profile.Any(char.IsControl))
            throw new ArgumentException("A nonempty bounded source-profile label is required.");
    }
    private static void ValidateDigest(string digest, int length)
    {
        ArgumentNullException.ThrowIfNull(digest);
        if (digest.Length != length || !digest.All(Uri.IsHexDigit))
            throw new ArgumentException("Expected source digest must be hexadecimal with its full length.");
    }

    public static Recovered_TableObservation Recovered_NotSupplied(string profile)
    { ValidateProfile(profile); return new(Recovered_TableObservationKind.NotSupplied, profile); }
    public static Recovered_TableObservation Recovered_KnownOpenFailure(string profile)
    { ValidateProfile(profile); return new(Recovered_TableObservationKind.KnownOpenFailure, profile); }
    public static Recovered_TableObservation Recovered_Unknown(string profile)
    { ValidateProfile(profile); return new(Recovered_TableObservationKind.Unknown, profile); }

    /// <summary>
    /// Snapshot verified against an expected digest supplied from source evidence. A profile label alone is not proof.
    /// CalculatedGitBlobSha1 is a content identity; it does not claim every supplied source is a Git object.
    /// NUL/transformed bytes are permitted here and only checked by the plaintext parser after selector approval.
    /// </summary>
    public static Recovered_TableObservation Recovered_FromVerifiedBytes(byte[] rawBytes, string profile,
        string expectedSha256, string? expectedGitBlobSha1 = null)
    {
        ArgumentNullException.ThrowIfNull(rawBytes); ValidateProfile(profile); ValidateDigest(expectedSha256, 64);
        if (expectedGitBlobSha1 is not null) ValidateDigest(expectedGitBlobSha1, 40);
        if (rawBytes.Length > MaxInputBytes) throw new ArgumentException("NEW catalogue source-byte budget exceeded.");
        var owned = (byte[])rawBytes.Clone();
        var sha = Convert.ToHexString(SHA256.HashData(owned)).ToLowerInvariant();
        if (!string.Equals(sha, expectedSha256, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Source SHA256 mismatch; an altered file is not a missing file.");
        using var git = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        git.AppendData(Encoding.ASCII.GetBytes("blob " + owned.Length.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\0"));
        git.AppendData(owned);
        var blob = Convert.ToHexString(git.GetHashAndReset()).ToLowerInvariant();
        if (expectedGitBlobSha1 is not null && !string.Equals(blob, expectedGitBlobSha1, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Source Git-style blob identity mismatch.");
        return new(Recovered_TableObservationKind.OpenedVerifiedBytes, profile, owned, sha, blob);
    }

    internal byte[] CopyBytes() => (byte[])_bytes.Clone();
}
