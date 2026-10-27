using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.Quest283Transactions;

// Finite source interpretation. The original source files are verified by the
// existing source catalog; no old Lua/GS executable is invoked.
internal static class Quest283HostSource
{
    internal static readonly IReadOnlyList<string> AcceptDialogue = Array.AsReadOnly(new[]{
        "<color=green>野叟<color>：决定好了么？",
        "<color=green>PlayerName<color>：恩，我决定加入少林！",
        "<color=green>野叟<color>：好，难得你有此雄心大志。就祝你在江湖一路顺风了！"
    });
    internal static void Verify(string root)
    {
        _=StarterStoryCatalog.Load(root); // Existing full ten-file byte closure.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        string[][] Rows(string name)
        {
            string path=Path.Combine(root,"original/settings/gtask",name);
            using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            if(stream.Length is <1 or >1024*1024)throw new InvalidDataException("quest283_source_budget");
            byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
            return ResourceAssetBytes.Text(bytes, gbk).Replace("\r\n","\n",StringComparison.Ordinal).Split('\n').Select(l=>l.Split('\t')).ToArray();
        }
        var task=Rows("gtask_main.txt").Single(r=>r.Length>1&&r[1]=="283");
        if(!task.SequenceEqual(new[]{"加入门派-少林","283","0","野叟","玄慈","(347|302)&822&805&304","","969&1098","251&783","3;50","3;50","0","-1",""}))
            throw new InvalidDataException("quest283_source_task");
        var conditions=Rows("gtask_condition.txt");
        foreach(string[] expected in new[]{new[]{"347","Lv","10"},new[]{"302","TaskID","282","1"},new[]{"822","CheckPlayerRoute","1"},new[]{"805","Sex","1"},new[]{"304","Tv","3359","20","5"}})
            if(!conditions.Single(r=>r[0]==expected[0]).Take(expected.Length).SequenceEqual(expected))throw new InvalidDataException("quest283_source_condition");
        var prizes=Rows("gtask_prize.txt");
        foreach(string[] expected in new[]{new[]{"969","Stat","MainTask_SL_B","1"},new[]{"1098","Tv","3359","21","1"},new[]{"251","Exp","500"},new[]{"783","Command","SetPlayerFaction(1)"}})
            if(!prizes.Single(r=>r[0]==expected[0]).Take(expected.Length).SequenceEqual(expected))throw new InvalidDataException("quest283_source_prize");
        var dialogue=Rows("gtask_dialog.txt");
        string[] Talk(string kind)=>dialogue.Single(r=>r.Length>1&&r[0]=="283"&&r[1]==kind).Skip(2).Take(20).TakeWhile(x=>x.Length!=0).ToArray();
        if(!Talk("get_talk").SequenceEqual(AcceptDialogue)||Talk("finish_talk").Length!=0)throw new InvalidDataException("quest283_source_dialogue");
    }

    // Canonical v1 intent, fixed field order and JSON integer/string encoding.
    // Inputs are already strictly bounded ASCII/integers. RequestId belongs to
    // the transport and is deliberately excluded; no plaintext menu token is
    // persisted. This digest binds an authorized intent, never grants authority.
    internal static string IntentHash(Quest283CommitRequest q)
    {
        using var stream=new MemoryStream();using(var writer=new Utf8JsonWriter(stream))
        {
            writer.WriteStartArray();writer.WriteStringValue("quest283-host-intent-v1");writer.WriteNumberValue(q.Version);
            writer.WriteStringValue(q.OperationId);writer.WriteStringValue(q.Action);writer.WriteStringValue(q.MenuToken);
            writer.WriteNumberValue(q.Generation);writer.WriteNumberValue(q.ExpectedActorRevision);writer.WriteNumberValue(q.ExpectedPlayerRevision);
            writer.WriteNumberValue(q.ExpectedPositionRevision);writer.WriteStringValue(q.MovementSession);writer.WriteStringValue(q.MapEpoch);writer.WriteEndArray();
        }
        return Convert.ToHexString(SHA256.HashData(stream.ToArray())).ToLowerInvariant();
    }
}
