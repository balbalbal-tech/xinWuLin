using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.Quest295Transactions;

internal sealed record Quest295SourceFile(string Path, int Bytes, string Sha256, string GitBlob);
internal sealed record Quest295SourceReference(string Path, int FirstLine, int LastLine, string Meaning);

// Finite semantic catalog. Loaded byte hashes are non-blocking audit data. No Lua evaluation, old GS execution,
// WORLDDB authority, source downloads, NPC creation or production registration.
internal sealed class Quest295SourceCatalog
{
    internal const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const int TaskId = 295, PrerequisiteTaskId = 294;
    internal const int CompletionVariable = 3017, CounterVariable = 3360;
    internal const long PrerequisiteMask = 16384, CompletionMask = 32768;
    internal const int AcceptPrizeId = 257, FinishPrizeId = 246;
    internal const int RequestedExperience = 20;
    internal const int RequiredFreeCells = 3, RequiredWeight = 50;
    internal const string FromNpc = "伙工头", ToNpc = "玄明";
    internal static readonly ImmutableArray<Quest295SourceFile> Files =
    [
        new("settings/gtask/gtask_main.txt", 98596, "7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926", "e587a098932873da7a7b6b247dd06cf50a1c952c"),
        new("settings/gtask/gtask_condition.txt", 83139, "07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025", "95f0240e72e039491e49ea1ddd7cc66a4c2b286e"),
        new("settings/gtask/gtask_prize.txt", 61985, "2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f", "23bd21384101d72f3188f962513c6c18adbe61be"),
        new("script/task/global_task/gtask_head.lua", 56090, "5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026", "c092a7ea4dfa3eed0f7b7fe5f250aaab392b55ba"),
        new("script/task/global_task/gtask_data.lua", 14637, "5249a533167622ba59b208a504c6c912b99ed759a8c24e1d3c6c8f75b95680c9", "26b64652e64d0e941816643fd98c3a75734ee9b4"),
        new("script/lib/globalfunctions.lua", 123837, "2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae", "ad7881bad03bc7b8a2d4af627899b694ca70f7f6")
    ];
    internal static readonly ImmutableArray<Quest295SourceReference> References =
    [
        new("settings/gtask/gtask_main.txt",250,250,"295: Huogong to Xuanming, ExTask, no finish condition,257/246,3;50"),
        new("settings/gtask/gtask_condition.txt",3,3,"condition1 dispatches ExTask"),
        new("script/task/global_task/gtask_head.lua",1237,1248,"ExTask invokes completed current task minus one, hence294"),
        new("script/task/global_task/gtask_head.lua",1491,1497,"ExTask dispatch"),
        new("settings/gtask/gtask_prize.txt",177,188,"Exp20 and Tv3360 increment")
    ];
    // Historical catalog-version identity for existing plans, not loaded-byte verification.
    internal string SourceDigest { get; }
    internal IReadOnlyDictionary<string,string> ActualFileDigests { get; private init; } = new Dictionary<string,string>();
    // Legacy property name: counts loaded files; does not assert fixed-digest authenticity.
    internal int VerifiedFileCount => Files.Length;

    private Quest295SourceCatalog(string digest) => SourceDigest = digest;

    internal static Quest295SourceCatalog Load(string originalRoot)
    {
        var bytes = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var file in Files)
        {
            using var stream = new FileStream(Path.Combine(originalRoot, file.Path), FileMode.Open, FileAccess.Read, FileShare.Read);
            var content = ResourceAssetBytes.Read(stream, 2*1024*1024);
            bytes.Add(file.Path, content);
        }
        var actual=bytes.ToDictionary(x=>x.Key,x=>Hash(x.Value));
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        CheckRowById(bytes[Files[0].Path], "Task_ID", "295",
            ("Task_ID", "295"), ("Task_Name", "少林派入门任务"), ("Task_Flag", "0"),
            ("From_NPC", FromNpc), ("To_NPC", ToNpc), ("Ex_Condition", "1"), ("Finish_Condition", ""),
            ("Task_Action", "257"), ("Task_Prize", "246"), ("Action_Room_Weight", "3;50"),
            ("Prize_Room_Weight", "3;50"), ("Cancel_Task", "-1"), ("Skip_Task", "-1"), ("Cancel_Action", ""));
        CheckRowById(bytes[Files[1].Path], "Condition_ID", "1", ("Condition_ID", "1"), ("Type", "ExTask"));
        CheckRowById(bytes[Files[2].Path], "Prize_ID", "246", ("Prize_ID", "246"), ("Type", "Exp"), ("Value_1", "20"));
        CheckRowById(bytes[Files[2].Path], "Prize_ID", "257", ("Prize_ID", "257"), ("Type", "Tv"), ("Value_1", "3360"), ("Value_2", "1"), ("Value_3", ""));
        string binding = SourceCommit + "\n" + string.Join("\n", Files.Select(f => f.Path + ":" + f.Sha256));
        return new(Hash(Encoding.UTF8.GetBytes(binding))) { ActualFileDigests = actual };
    }

    // Literal source predicate only. This does NOT admit a player or prove that
    // their completed294 bit has a valid stored history. Prepare validates that.
    internal static bool SourceCompletionPredicate(long completion3017) =>
        completion3017 is >= 0 and <= int.MaxValue && (completion3017 & PrerequisiteMask) != 0;
    internal static bool SourceReserveSatisfied(int freeCells, long remainingWeight) =>
        freeCells >= RequiredFreeCells && remainingWeight >= RequiredWeight;
    internal static string Hash(byte[] value) => Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();

    private static void CheckRowById(byte[] bytes, string idColumn, string id, params (string Column, string Value)[] expected)
    {
        var encoding = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string[] lines = ResourceAssetBytes.Text(bytes, encoding).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        string[] headers = lines[0].Split('\t');
        int idIndex=Array.IndexOf(headers,idColumn);
        if(idIndex<0||headers.Count(h=>h==idColumn)!=1)throw new InvalidDataException("quest295_source_id_column");
        var matches=lines.Skip(1).Select(line=>line.Split('\t')).Where(row=>row.Length>idIndex&&row[idIndex]==id).ToArray();
        if(matches.Length!=1)throw new InvalidDataException("quest295_source_id_ambiguous");
        string[] cells=matches[0];
        foreach (var item in expected)
        {
            int index = Array.IndexOf(headers, item.Column);
            if (index < 0 || index >= cells.Length || cells[index] != item.Value)
                throw new InvalidDataException("quest295_source_row_contract");
        }
    }
}

