using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.WantedCombat.Experience;

public sealed record OrdinaryExperienceRow(
    int TargetLevel, long Threshold, long Potential, long ExperienceColumn,
    long AdditionalBillions, int SourceLine);

/// <summary>
/// The exact ordinary selector-zero table, not a general replacement for the native table loader.
/// The original labels are checked, but the native lookup uses physical row order.
/// </summary>
public sealed class OrdinaryExperienceCatalog
{
    public const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string SourcePath = "settings/uplevel.txt";
    public const string SourceSha256 = "48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511";
    public const string SourceGitBlob = "5bfe179827e1549ff43eb6aa71668dfb56fab64d";
    public const int SourceByteLength = 1383;
    public const int RowCount = 100;
    public const int MaximumActualLevel = 99;

    private readonly ReadOnlyCollection<OrdinaryExperienceRow> rows;
    private OrdinaryExperienceCatalog(OrdinaryExperienceRow[] values) => rows = Array.AsReadOnly(values);

    public string Sha256 => SourceSha256;
    public string GitBlob => SourceGitBlob;
    public long StorageCap => rows[RowCount - 1].Threshold;
    public IReadOnlyList<OrdinaryExperienceRow> Rows => rows;

    public static OrdinaryExperienceCatalog Load(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        // Bound the read and verify the same bytes that will be decoded, using one opened handle.
        using var stream = new FileStream(Path.Combine(root, "settings", "uplevel.txt"),
            FileMode.Open, FileAccess.Read, FileShare.Read);
        byte[] bytes = new byte[SourceByteLength + 1];
        int count = 0;
        while (count < bytes.Length)
        {
            int read = stream.Read(bytes.AsSpan(count));
            if (read == 0) break;
            count += read;
        }
        if (count != SourceByteLength ||
            !Convert.ToHexString(SHA256.HashData(bytes.AsSpan(0, count))).Equals(SourceSha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("ordinary_exp_source_identity");

        using (var gitHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1))
        {
            gitHash.AppendData(Encoding.ASCII.GetBytes("blob " + SourceByteLength.ToString(CultureInfo.InvariantCulture) + "\0"));
            gitHash.AppendData(bytes.AsSpan(0, count));
            if (!Convert.ToHexString(gitHash.GetHashAndReset()).Equals(SourceGitBlob, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("ordinary_exp_source_git_blob");
        }

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Encoding gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string[] lines = gbk.GetString(bytes, 0, count).Split('\n');
        if (lines.Length != RowCount + 2 || lines[^1] != "" ||
            lines[0] != "等级\t人物升级经验\tExpAdd0\t潜能点")
            throw new InvalidDataException("ordinary_exp_source_shape");

        var values = new OrdinaryExperienceRow[RowCount];
        for (int i = 0; i < RowCount; i++)
        {
            string[] fields = lines[i + 1].Split('\t');
            if (fields.Length != 4 || int.Parse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture) != i + 1)
                throw new InvalidDataException("ordinary_exp_source_row_order");
            long experience = long.Parse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture);
            // The pinned table's empty ExpAdd0 cells receive the loader's requested numeric-zero default.
            long additional = fields[2].Length == 0 ? 0 : long.Parse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture);
            long potential = long.Parse(fields[3], NumberStyles.None, CultureInfo.InvariantCulture);
            long threshold = checked(experience + 2_000_000_000L * additional);
            values[i] = new(i + 1, threshold, potential, experience, additional, i + 2);
        }
        return new(values);
    }

    public long Threshold(int targetLevel)
    {
        if (targetLevel is < 1 or > RowCount)
            throw new ArgumentOutOfRangeException(nameof(targetLevel), "ordinary_exp_threshold_level_outside_1_100");
        return rows[targetLevel - 1].Threshold;
    }

    public long Potential(int targetLevel)
    {
        // Row100 is retained as source data and supplies the EXP cap, but the native potential accessor ends at99.
        if (targetLevel is < 1 or > MaximumActualLevel)
            throw new ArgumentOutOfRangeException(nameof(targetLevel), "ordinary_exp_potential_level_outside_1_99");
        return rows[targetLevel - 1].Potential;
    }
}
