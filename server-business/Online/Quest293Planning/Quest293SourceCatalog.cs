using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.Quest293Planning;

internal sealed record Quest293SourceFile(string Path, int Bytes, string Sha256, string GitBlob);
internal sealed record Quest293SourceReference(string Path, int FirstLine, int LastLine, string Meaning);

// Finite, byte-bound static catalog. No Lua evaluation, old GS execution,
// WORLDDB authority, source downloads, NPC creation or production registration.
internal sealed class Quest293SourceCatalog
{
    internal const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const int TaskId = 293, PrerequisiteTaskId = 283;
    internal const int CompletionVariable = 3017, CounterVariable = 3360;
    internal const long PrerequisiteMask = 8, CompletionMask = 8192;
    internal const int AcceptPrizeId = 257, FinishPrizeId = 246;
    internal const int RequestedExperience = 20;
    internal const int RequiredFreeCells = 3, RequiredWeight = 50;
    internal const string FromNpc = "玄慈", ToNpc = "玄明";
    internal static readonly ImmutableArray<Quest293SourceFile> Files =
    [
        new("settings/gtask/gtask_main.txt", 98596, "7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926", "e587a098932873da7a7b6b247dd06cf50a1c952c"),
        new("settings/gtask/gtask_condition.txt", 83139, "07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025", "95f0240e72e039491e49ea1ddd7cc66a4c2b286e"),
        new("settings/gtask/gtask_prize.txt", 61985, "2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f", "23bd21384101d72f3188f962513c6c18adbe61be"),
        new("script/task/global_task/gtask_head.lua", 56090, "5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026", "c092a7ea4dfa3eed0f7b7fe5f250aaab392b55ba"),
        new("script/task/global_task/gtask_data.lua", 14637, "5249a533167622ba59b208a504c6c912b99ed759a8c24e1d3c6c8f75b95680c9", "26b64652e64d0e941816643fd98c3a75734ee9b4"),
        new("script/lib/globalfunctions.lua", 123837, "2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae", "ad7881bad03bc7b8a2d4af627899b694ca70f7f6")
    ];
    internal static readonly ImmutableArray<Quest293SourceReference> References =
    [
        new("settings/gtask/gtask_main.txt", 248, 248, "293: 玄慈→玄明, condition305, no finish condition, prizes257/246, 3 cells/50 weight at both phases, no cancel/skip"),
        new("settings/gtask/gtask_condition.txt", 256, 256, "305: completed task283, not task292 or a level requirement"),
        new("settings/gtask/gtask_prize.txt", 177, 177, "246: requested Exp20"),
        new("settings/gtask/gtask_prize.txt", 188, 188, "257: Tv3360 +1, empty third argument means addition"),
        new("script/task/global_task/gtask_head.lua", 20, 40, "31-bit completion variables and ten active slots plus three auxiliary banks"),
        new("script/task/global_task/gtask_head.lua", 1161, 1193, "TaskID condition with value1 tests completion bit"),
        new("script/task/global_task/gtask_head.lua", 1668, 1674, "give_exp forwards value to gf_Modify('Exp',value)"),
        new("script/task/global_task/gtask_head.lua", 1713, 1722, "empty Tv third argument increments rather than replaces"),
        new("script/task/global_task/gtask_data.lua", 37, 43, "empty finish expression is true"),
        new("script/task/global_task/gtask_data.lua", 169, 206, "acceptance clears completion bit; completion clears active and auxiliary slots and sets bit"),
        new("script/task/global_task/gtask_data.lua", 304, 311, "accept task then execute acceptance prize"),
        new("script/task/global_task/gtask_data.lua", 378, 381, "finish task then execute completion prize"),
        new("script/lib/globalfunctions.lua", 300, 308, "reserve compares actual free cells and max minus current weight"),
        new("script/lib/globalfunctions.lua", 333, 342, "Exp20 reaches ModifyExp(20) without Lua multiplier; engine behavior beyond call not asserted")
    ];
    internal string SourceDigest { get; }
    internal int VerifiedFileCount => Files.Length;

    private Quest293SourceCatalog(string digest) => SourceDigest = digest;

    internal static Quest293SourceCatalog Load(string originalRoot)
    {
        var bytes = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var file in Files)
        {
            using var stream = new FileStream(Path.Combine(originalRoot, file.Path), FileMode.Open, FileAccess.Read, FileShare.Read);
            if (stream.Length != file.Bytes) throw new InvalidDataException("quest293_source_length");
            var content = new byte[file.Bytes]; stream.ReadExactly(content);
            if (stream.ReadByte() != -1 || Hash(content) != file.Sha256) throw new InvalidDataException("quest293_source_hash");
            using var git = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            git.AppendData(Encoding.ASCII.GetBytes("blob " + file.Bytes.ToString(CultureInfo.InvariantCulture) + "\0"));
            git.AppendData(content);
            if (Convert.ToHexString(git.GetHashAndReset()).ToLowerInvariant() != file.GitBlob)
                throw new InvalidDataException("quest293_source_git_blob");
            bytes.Add(file.Path, content);
        }
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        CheckRow(bytes[Files[0].Path], 248,
            ("Task_ID", "293"), ("Task_Name", "少林派入门任务"), ("Task_Flag", "0"),
            ("From_NPC", FromNpc), ("To_NPC", ToNpc), ("Ex_Condition", "305"), ("Finish_Condition", ""),
            ("Task_Action", "257"), ("Task_Prize", "246"), ("Action_Room_Weight", "3;50"),
            ("Prize_Room_Weight", "3;50"), ("Cancel_Task", "-1"), ("Skip_Task", "-1"), ("Cancel_Action", ""));
        CheckRow(bytes[Files[1].Path], 256, ("Condition_ID", "305"), ("Type", "TaskID"), ("Value_1", "283"), ("Value_2", "1"));
        CheckRow(bytes[Files[2].Path], 177, ("Prize_ID", "246"), ("Type", "Exp"), ("Value_1", "20"));
        CheckRow(bytes[Files[2].Path], 188, ("Prize_ID", "257"), ("Type", "Tv"), ("Value_1", "3360"), ("Value_2", "1"), ("Value_3", ""));
        string binding = SourceCommit + "\n" + string.Join("\n", Files.Select(f => f.Path + ":" + f.Sha256));
        return new(Hash(Encoding.UTF8.GetBytes(binding)));
    }

    // Literal source predicate only. This does NOT admit a player or prove that
    // their completed283 bit has a valid stored history. Prepare validates that.
    internal static bool SourceCompletionPredicate(long completion3017) =>
        completion3017 is >= 0 and <= int.MaxValue && (completion3017 & PrerequisiteMask) != 0;
    internal static bool SourceReserveSatisfied(int freeCells, long remainingWeight) =>
        freeCells >= RequiredFreeCells && remainingWeight >= RequiredWeight;
    internal static string Hash(byte[] value) => Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();

    private static void CheckRow(byte[] bytes, int line, params (string Column, string Value)[] expected)
    {
        var encoding = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string[] lines = encoding.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        string[] headers = lines[0].Split('\t'), cells = lines[line - 1].Split('\t');
        foreach (var item in expected)
        {
            int index = Array.IndexOf(headers, item.Column);
            if (index < 0 || index >= cells.Length || cells[index] != item.Value)
                throw new InvalidDataException("quest293_source_row_contract");
        }
    }
}
