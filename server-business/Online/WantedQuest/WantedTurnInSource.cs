using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.WantedQuest;

/// <summary>
/// Finite original-source turn-in running in the NEW protected modern Lua host.
/// No original GS execution, Include graph, eager reward plan, or native-equivalence claim.
/// </summary>
public static class WantedTurnInSource
{
    public const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string Entry = "Task_Finish";

    private static readonly (string Path, string Blob)[] Inputs =
    [
        ("script/task/killer/killer_head.lua", "73c78e45d109f23fcbf3ab2aefc93d07f7d77e9e"),
        ("script/中原二区/成都/npc/捕头.lua", "4f2be387a03fe03dbb7bab26d90ea42de40ee4e0"),
        ("script/lib/globalfunctions.lua", "ad7881bad03bc7b8a2d4af627899b694ca70f7f6"),
        ("script/class/clause2.lua", "43d839e2f6562a2a6c8954633c6a4f5bf1632a36"),
        ("script/class/clause3.lua", "5fe39e3c9f22edf328b21359485a59ec722bb522"),
        ("script/server_allaward.lua", "1d2efa4432b4b227cab9c58aeaeeff048a137daa"),
        ("script/lib/playerfunlib.lua", "2a7c365783aeeb7b3eecfc4f1d9abd9402e0a44c"),
        ("script/lib/functionlib.lua", "6ff593d91a14999ba16f40050abb834fac34960d")
    ];

    // Each read/effect is performed only when the original function reaches it.
    // GetTask replies must be binary64 (WantedValue.Num), not Lua 5.5 integers.
    // Verification observation: exactly one Num or explicit Nil; Unknown must throw.
    public static IReadOnlyList<string> RequiredHostApis { get; } = Array.AsReadOnly(new[]
    {
        "GetTask", "SetTask", "Say", "Talk", "GetFreeItemRoom", "GetMaxItemWeight",
        "GetCurItemWeight", "Earn", "ModifyReputation", "random", "AddItem", "GetName",
        "date", "GetItemCount", "DelItem", "GetWantedVerificationBinding"
    });

    /// <summary>
    /// Verifies all eight raw originals before assembling pinned line spans. Raw GBK
    /// bytes and existing line endings are copied, never decoded and re-encoded.
    /// </summary>
    public static byte[] BuildBytes(string sourceRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceRoot);
        byte[][] sources = Inputs.Select(input => ReadVerified(sourceRoot, input.Path, input.Blob)).ToArray();
        using var output = new MemoryStream();
        void New(string text) => output.Write(Encoding.ASCII.GetBytes(text));
        void Span(int source, int first, int last)
        {
            // Line markers are NEW integration comments; selected source bytes are exact.
            New("\n-- verified source[" + source.ToString(CultureInfo.InvariantCulture) + "] lines " +
                first.ToString(CultureInfo.InvariantCulture) + "-" + last.ToString(CultureInfo.InvariantCulture) + "\n");
            output.Write(Lines(sources[source], first, last));
        }

        New("-- NEW finite source assembly; gs@" + Commit + "; official modern Lua only.\n");
        Span(0, 32, 32); // quest state
        Span(0, 42, 42); // daily count
        Span(0, 44, 44); // saved acceptance level
        Span(0, 49, 49); // points
        Span(0, 64, 81); // source coefficient table, including binary64 2.3

        Span(2, 300, 309); // gf_Judge_Room_Weight
        Span(2, 333, 400); // gf_Modify, full original body; Money is the only reachable caller
        Span(2, 402, 444); // gf_AddItemEx, preserving four vs thirteen arguments and nils
        Span(2, 491, 506); // gf_GetMoneyString, evaluated even when message is suppressed
        Span(2, 3739, 3745); // pure gf_CheckYouXiaLing

        Span(3, 26, 26); // CT_CLAUSE
        Span(3, 36, 50); // Clause2 and giveClause
        Span(3, 156, 175); // ClauseRandom and giveClause; no constructor/preprocess needed
        Span(4, 29, 82); // Clause3 = Clause2 and actual giveItem override
        New("\n-- NEW finite table container; source table 17 is unchanged.\ntAllAward = {\n");
        Span(5, 155, 189);
        New("\n}\n");

        Span(6, 10, 14); // PlayerFunLib and GetActivityTask
        Span(6, 20, 22); // SetActivityTask
        Span(6, 110, 118); // GetTaskDaily, including its write on rollover
        Span(6, 145, 154); // AddTaskDaily, including both rollover writes
        Span(7, 3, 3); // lib
        Span(7, 89, 96); // NumberParamTrans: direct caller passes literal numeric 1
        Span(0, 397, 410); // KillerAward, including all three otherwise-unused saved-level reads
        Span(0, 447, 460); // strict >5 bucket and source missing-key failure
        Span(1, 195, 201);
        New("\n\t-- NEW binding observation at the original usage; Unknown is an explicit host error.\n" +
            "\tlocal TASK_KILLER_DONUM_yanzheng = GetWantedVerificationBinding()\n");
        Span(1, 202, 216); // unchanged verification SetTask, daily, point, and warrant suffix
        return output.ToArray();
    }

    private static byte[] ReadVerified(string root, string path, string blob)
    {
        // One bounded handle supplies both the verified identity and all emitted bytes.
        using var stream = new FileStream(Path.Combine(root, path.Replace('/', Path.DirectorySeparatorChar)),
            FileMode.Open, FileAccess.Read, FileShare.Read);
        const int limit = 128 * 1024;
        byte[] buffer = new byte[limit + 1];
        int count = 0;
        while (count < buffer.Length)
        {
            int read = stream.Read(buffer.AsSpan(count));
            if (read == 0) break;
            count += read;
        }
        if (count > limit) throw new InvalidDataException("wanted_turnin_source_budget:" + path);
        byte[] bytes = buffer.AsSpan(0, count).ToArray();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob " + count.ToString(CultureInfo.InvariantCulture) + "\0"));
        hash.AppendData(bytes);
        if (!Convert.ToHexString(hash.GetHashAndReset()).Equals(blob, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("wanted_turnin_source_identity:" + path);
        return bytes;
    }

    private static ReadOnlySpan<byte> Lines(byte[] source, int first, int last)
    {
        int line = 1, start = first == 1 ? 0 : -1;
        for (int i = 0; i < source.Length; i++)
        {
            if (source[i] != (byte)'\n') continue;
            if (line == last && start >= 0) return source.AsSpan(start, i + 1 - start);
            line++;
            if (line == first) start = i + 1;
        }
        if (line == last && start >= 0 && start < source.Length) return source.AsSpan(start);
        throw new InvalidDataException("wanted_turnin_source_span");
    }
}
