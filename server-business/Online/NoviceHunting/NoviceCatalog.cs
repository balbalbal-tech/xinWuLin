using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost.NoviceHunting;
internal sealed class NoviceCatalog
{
    internal const string Sha256 = "3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3";
    internal IReadOnlyDictionary<int, StarterStoryDefinition> Definitions { get; }
    private NoviceCatalog(Dictionary<int, StarterStoryDefinition> definitions) => Definitions = definitions;
    internal static NoviceCatalog Load(string root)
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(root,"source-contract.json"));
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != Sha256) throw new InvalidDataException("novice_source_hash");
        using var doc = JsonDocument.Parse(bytes); var source = doc.RootElement;
        if (source.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit || source.GetProperty("originalExecuted").GetBoolean()) throw new InvalidDataException("novice_source_identity");
        var result = new Dictionary<int,StarterStoryDefinition>();
        foreach (var row in source.GetProperty("main").EnumerateArray())
        {
            int id = int.Parse(row.GetProperty("Task_ID").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
            if (id is <279 or >282) continue;
            string from = row.GetProperty("From_NPC").GetString()!, to = row.GetProperty("To_NPC").GetString()!;
            string[] Dialogue(string kind) { var d = source.GetProperty("dialogs").EnumerateArray().Single(d => d.GetProperty("Task_ID").GetString() == id.ToString(System.Globalization.CultureInfo.InvariantCulture) && d.GetProperty("dialog_diff").GetString() == kind); return Enumerable.Range(1,20).Select(i=>d.GetProperty("dialog_"+i).GetString()!).TakeWhile(s=>s.Length!=0).ToArray(); }
            result.Add(id,new(id,row.GetProperty("Task_Name").GetString()!,from,to,Key(from),Key(to),Dialogue("get_talk"),Dialogue("finish_talk"),"","",row.GetProperty("line").GetInt32()));
        }
        if(result.Count!=4)throw new InvalidDataException("novice_source_scope");
        return new(result);
    }
    private static string Key(string s)=>s switch {"物品保管人"=>"storage","百晓生"=>"baixiaosheng","野叟"=>"yesou",_=>throw new InvalidDataException("novice_contact")};
}
