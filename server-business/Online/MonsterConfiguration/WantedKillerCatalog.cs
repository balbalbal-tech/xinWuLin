using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.MonsterConfiguration;

internal sealed record KillerTemplateSource(int SourceLine,int LevelBucket,int KillerId,string TemplateName);
internal sealed record KillerPositionSource(int SourceLine,int LevelBucket,int PositionId,string MapName,
    int MapId,int RawWorldX,int RawWorldY,int RawMapX,int RawMapY);
internal sealed record KillerTriggerSource(int SourceLine,int MapId,int TriggerId,int CustomId,string Text);
// Raw CreateNpc arguments from killer_head.lua; their engine meanings are deliberately not inferred.
internal sealed record KillerSpawnSource(KillerTemplateSource Template,KillerPositionSource Position,
    KillerTriggerSource Trigger,int RawArgument6,int RawArgument7,int RawArgument8,int RawArgument9);

/// <summary>
/// Pinned ordinary GS configuration, never worlddb. Loads source rows, not actors or effective
/// combat attributes. The original Lua/GS is NOT executed. Coordinates remain original arguments.
/// </summary>
internal sealed class WantedKillerCatalog
{
    internal const string SourceCommit="5988037fa7f800370581c30c23d3b12a37655a9c";
    private static readonly (string Name,string Blob)[] Files=
    [
        ("killer_mode.txt","e75ce797eb2c4661eb28d4399b249fa1185c6a7f"),
        ("killer_pos.txt","9209288c1d3691be6eb1de6fce4ba900ff6f331d"),
        ("pos_trigger_id.txt","30a62d912c5973bedfefac05d428eaa75fc264c2"),
        ("killer_head.lua","73c78e45d109f23fcbf3ab2aefc93d07f7d77e9e")
    ];
    // These are missing evidence categories, never implied zero-valued numeric attributes.
    internal static IReadOnlyList<string> MissingCombatEvidence {get;}=Array.AsReadOnly(new[]
    {
        "effective_hp_and_combat_attributes", "camp_kind_level_and_special_state",
        "attack_admission_and_impact_coordinates", "death_dispatch_ownership_and_lifecycle",
        "source_display_model_binding"
    });
    internal bool CanCreateCombatActor=>false;
    internal ReadOnlyCollection<KillerTemplateSource> Templates {get;}
    internal ReadOnlyCollection<KillerPositionSource> Positions {get;}
    internal ReadOnlyCollection<KillerTriggerSource> Triggers {get;}

    private WantedKillerCatalog(KillerTemplateSource[] templates,KillerPositionSource[] positions,KillerTriggerSource[] triggers)
    {
        Templates=Array.AsReadOnly(templates);Positions=Array.AsReadOnly(positions);Triggers=Array.AsReadOnly(triggers);
    }
    internal static WantedKillerCatalog Load(string sourceDirectory)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var data=new Dictionary<string,string>(StringComparer.Ordinal);
        foreach(var (name,blob) in Files)
        {
            var path=Path.Combine(sourceDirectory,name);
            // Bound the bytes read from one handle, including concurrent growth.
            using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            var buffer=new byte[128*1024+1];
            int length=stream.ReadAtLeast(buffer,buffer.Length,throwOnEndOfStream:false);
            if(length>128*1024)throw new InvalidDataException("killer_source_budget");
            var bytes=buffer.AsSpan(0,length).ToArray();
            using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            hash.AppendData(Encoding.ASCII.GetBytes("blob "+bytes.Length.ToString(CultureInfo.InvariantCulture)+"\0"));
            hash.AppendData(bytes);
            if(!Convert.ToHexString(hash.GetHashAndReset()).Equals(blob,StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("killer_source_identity:"+name);
            data.Add(name,gbk.GetString(bytes));
        }
        return Parse(data["killer_mode.txt"],data["killer_pos.txt"],data["pos_trigger_id.txt"]);
    }
    // Internal for negative parser fixtures only. Runtime consumers must use Load to verify identity.
    internal static WantedKillerCatalog Parse(string modes,string positions,string triggers)
    {
        var m=Rows(modes,"Level\tKillerID\tKillerMode",3).Select(r=>
            new KillerTemplateSource(r.Line,Number(r.Cells[0]),Number(r.Cells[1]),Text(r.Cells[2]))).ToArray();
        var p=Rows(positions,"Level\tPosID\tMapName\tMapID\tWorldX\tWorldY\tMapX\tMapY",8).Select(r=>
            new KillerPositionSource(r.Line,Number(r.Cells[0]),Number(r.Cells[1]),Text(r.Cells[2]),
                Number(r.Cells[3]),Number(r.Cells[4]),Number(r.Cells[5]),Number(r.Cells[6]),Number(r.Cells[7]))).ToArray();
        var t=Rows(triggers,"PosID\tTriggerID\tCustomID\tText",4).Select(r=>
            new KillerTriggerSource(r.Line,Number(r.Cells[0]),Number(r.Cells[1]),Number(r.Cells[2]),Text(r.Cells[3]))).ToArray();
        if(m.Length==0||p.Length==0||t.Length==0||m.Select(x=>x.KillerId).Distinct().Count()!=m.Length||
           p.Select(x=>x.PositionId).Distinct().Count()!=p.Length||t.Select(x=>x.MapId).Distinct().Count()!=t.Length||
           t.Select(x=>x.TriggerId).Distinct().Count()!=t.Length||t.Select(x=>x.CustomId).Distinct().Count()!=t.Length)
            throw new InvalidDataException("killer_source_duplicate_or_empty");
        if(m.Any(x=>x.LevelBucket is <10 or >90||x.LevelBucket%10!=0)||
           p.Any(x=>x.LevelBucket is <20 or >70||x.LevelBucket%10!=0)||
           p.Any(x=>!t.Any(y=>y.MapId==x.MapId)))throw new InvalidDataException("killer_source_reference");
        return new(m,p,t);
    }
    // Source selectLevelArea. This is not task admission (which separately requires level>=70).
    internal static int SelectLevelBucket(int playerLevel)=>playerLevel<10?10:playerLevel>70?70:playerLevel/10*10;
    internal KillerTemplateSource[] EligibleTemplates(int playerLevel)
        =>Templates.Where(x=>x.LevelBucket==SelectLevelBucket(playerLevel)).ToArray();
    internal KillerPositionSource[] EligiblePositions(int playerLevel)
        =>Positions.Where(x=>x.LevelBucket<=SelectLevelBucket(playerLevel)).ToArray();
    // Explicit selection only. Never invent a random draw or pick a first/default template.
    internal KillerSpawnSource ResolveSelection(int playerLevel,int killerId,int positionId)
    {
        var template=EligibleTemplates(playerLevel).SingleOrDefault(x=>x.KillerId==killerId)
            ??throw new InvalidDataException("killer_template_selection");
        var position=EligiblePositions(playerLevel).SingleOrDefault(x=>x.PositionId==positionId)
            ??throw new InvalidDataException("killer_position_selection");
        return new(template,position,Triggers.Single(x=>x.MapId==position.MapId),-1,1,1,450);
    }
    internal void RequireCombatEvidence()=>throw new InvalidOperationException("killer_combat_evidence_incomplete");
    private static int Number(string s)
        =>int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out var n)&&n>0?n:
            throw new InvalidDataException("killer_source_integer");
    private static string Text(string s)=>s.Length is >0 and <=256&&!s.Any(char.IsControl)?s:
        throw new InvalidDataException("killer_source_text");
    private static IEnumerable<(int Line,string[] Cells)> Rows(string text,string header,int columns)
    {
        var lines=text.Replace("\r\n","\n",StringComparison.Ordinal).Split('\n');
        if(lines.Length>10000||lines[0]!=header)throw new InvalidDataException("killer_source_header");
        for(int i=1;i<lines.Length;i++)
        {
            if(lines[i].Length==0)continue;
            var cells=lines[i].Split('\t');
            if(cells.Length!=columns)throw new InvalidDataException("killer_source_columns");
            yield return(i+1,cells);
        }
    }
}
