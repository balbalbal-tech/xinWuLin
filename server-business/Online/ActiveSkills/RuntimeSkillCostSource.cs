using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
// Startup proof runs before opening the store. The client never links this reader.
internal static class RuntimeSkillCostSource
{
    internal static void ValidateStartup()
    {
        MobileSkillRuntimeConfiguration.InitializeFromFile(Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath));
        Validate(MobileSkillRuntimeConfiguration.Current,Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources"));
    }
    internal static void Validate(MobileSkillRuntimeConfiguration configuration,string sourceRoot)
    {
        byte[] Pinned(MobileSkillSourcePin pin)=>ReadPinned(sourceRoot,pin);
        var table=Pinned(configuration.Table);var helper=Pinned(configuration.Helper);
        var tableCosts=RuntimeSkillGasTable.Read(table,Pinned(configuration.EffectiveGasTable),configuration.Rows);
        var lines=new List<byte[]>();int start=0;
        for(int i=0;i<=table.Length;i++)if(i==table.Length||table[i]==10){int count=i-start;if(count>0&&table[i-1]==13)count--;lines.Add(table.AsSpan(start,count).ToArray());start=i+1;}
        foreach(var row in configuration.Rows)
        {
            if(row.TableLine<=1||row.TableLine>lines.Count||Convert.ToHexString(SHA256.HashData(lines[row.TableLine-1])).ToLowerInvariant()!=row.TableLineSha256)throw new InvalidDataException("skill_cost_source_table_line");
            var sourceRow=ActiveSkills.SourceSkillConfiguration.Current.Require(row.SourceSkillId);
            if(sourceRow.SourceLine!=row.TableLine||sourceRow.RawRowSha256!=row.TableLineSha256||!sourceRow.MaxLevel.HasValue||row.Level<1||row.Level>sourceRow.MaxLevel.Value||sourceRow.LevelScript!="\\"+row.Source.UpstreamPath.Replace('/','\\'))throw new InvalidDataException("skill_cost_source_level_domain");
            var script=Pinned(row.Source);
            int actual=row.Cost.SourceKind switch
            {
                "lua-level-cost"=>ActiveSkills.SourceSkillLiteralReader.QueryMana(helper,script,row.Level,sourceRow.MaxLevel.Value),
                "server-table-default"=>tableCosts[row.SourceSkillId],
                _=>throw new InvalidDataException("skill_cost_source_mechanism")
            };
            if(actual!=row.Cost.Amount)throw new InvalidDataException("skill_cost_source_amount_mismatch");
        }
    }
    // One immutable, lazy record snapshot per already-configured source/level.
    // All parameter consumers share this read; no source clone or reload surface.
    private sealed record LevelSnapshot(MobileSkillRuntimeConfiguration Configuration,
        IReadOnlyDictionary<(int Source,int Level),Lazy<IReadOnlyList<(string Category,int Index,string Value)>>> Records);
    private static readonly Lazy<LevelSnapshot> Snapshot=new(()=>
    {
        var configuration=MobileSkillRuntimeConfiguration.Current;
        return new(configuration,configuration.Rows.ToDictionary(r=>(r.SourceSkillId,r.Level),
            r=>new Lazy<IReadOnlyList<(string Category,int Index,string Value)>>(()=>ReadConfiguredLevelCore(r.SourceSkillId,r.Level))));
    });
    // Source records only. This does not register a handler or admit a cast.
    internal static IReadOnlyList<(string Category,int Index,string Value)> ReadConfiguredLevel(int sourceSkillId,int level)
    {
        var snapshot=Snapshot.Value;
        if(!ReferenceEquals(snapshot.Configuration,MobileSkillRuntimeConfiguration.Current))
            throw new InvalidDataException("skill_level_source_configuration_replaced");
        if(!snapshot.Records.TryGetValue((sourceSkillId,level),out var records))
            throw new NotSupportedException("skill_level_source_not_configured");
        return records.Value;
    }
    private static IReadOnlyList<(string Category,int Index,string Value)> ReadConfiguredLevelCore(int sourceSkillId,int level)
    {
        var configuration=MobileSkillRuntimeConfiguration.Current;
        var row=configuration.Rows.SingleOrDefault(r=>r.SourceSkillId==sourceSkillId&&r.Level==level)
            ??throw new NotSupportedException("skill_level_source_not_configured");
        return ReadPinnedSourceLevel(row,level);
    }
    // Data query only: same deployed source pin at a source-declared level.
    // ReadConfiguredLevel still rejects levels absent from runtime configuration.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(int Source,int Level),Lazy<IReadOnlyList<(string Category,int Index,string Value)>>> SourceLevels=new();
    internal static IReadOnlyList<(string Category,int Index,string Value)> ReadConfiguredSourceLevel(int sourceSkillId,int level)
    {
        var configuration=MobileSkillRuntimeConfiguration.Current;
        if(configuration.Rows.Any(r=>r.SourceSkillId==sourceSkillId&&r.Level==level))
            return ReadConfiguredLevel(sourceSkillId,level);
        var anchors=configuration.Rows.Where(r=>r.SourceSkillId==sourceSkillId).ToArray();
        if(anchors.Length==0)throw new NotSupportedException("skill_level_source_not_configured");
        if(anchors.Select(r=>(r.TableLine,r.TableLineSha256,r.Source)).Distinct().Count()!=1)
            throw new InvalidDataException("skill_level_source_ambiguous_pin");
        var definition=ActiveSkills.SourceSkillConfiguration.Current.Require(sourceSkillId);
        if(!definition.MaxLevel.HasValue||definition.MaxLevel.Value is <1 or >1000||level<1||level>definition.MaxLevel.Value)
            throw new InvalidDataException("skill_level_source_catalog_identity");
        if(!ReferenceEquals(Snapshot.Value.Configuration,configuration))
            throw new InvalidDataException("skill_level_source_configuration_replaced");
        return SourceLevels.GetOrAdd((sourceSkillId,level),_=>new(()=>ReadPinnedSourceLevel(anchors[0],level))).Value;
    }
    private static IReadOnlyList<(string Category,int Index,string Value)> ReadPinnedSourceLevel(MobileSkillRuntimeRow row,int level)
    {
        var configuration=MobileSkillRuntimeConfiguration.Current;
        int sourceSkillId=row.SourceSkillId;
        var source=ActiveSkills.SourceSkillConfiguration.Current.Require(sourceSkillId);
        if(!source.MaxLevel.HasValue||level<1||level>source.MaxLevel.Value||source.SourceLine!=row.TableLine||source.RawRowSha256!=row.TableLineSha256||
            source.LevelScript!="\\"+row.Source.UpstreamPath.Replace('/','\\'))
            throw new InvalidDataException("skill_level_source_catalog_identity");
        string root=Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources");
        _=ReadPinned(root,configuration.Table);
        byte[] helper=ReadPinned(root,configuration.Helper),script=ReadPinned(root,row.Source);
        return ActiveSkills.SourceSkillLiteralReader.ReadLevel(helper,script,level,source.MaxLevel.Value);
    }
    private static byte[] ReadPinned(string sourceRoot,MobileSkillSourcePin pin)
    {
            var root=Path.GetFullPath(sourceRoot)+Path.DirectorySeparatorChar;
            var path=Path.GetFullPath(Path.Combine(root,pin.LocalPath));
            if(!path.StartsWith(root,StringComparison.Ordinal)||pin.LocalPath.Split('/').Any(p=>p is ".." or ".")||Path.IsPathRooted(pin.LocalPath))throw new InvalidDataException("skill_cost_source_path");
            if(!File.Exists(path)||new FileInfo(path).Length!=pin.Bytes)throw new InvalidDataException("skill_cost_source_missing_or_size");
            // Reject symlink escape, including a symlinked parent directory.
            for(FileSystemInfo? item=new FileInfo(path);item is not null;item=item is FileInfo f?f.Directory:((DirectoryInfo)item).Parent)
                if(item.LinkTarget is not null)throw new InvalidDataException("skill_cost_source_link");
            return OriginalManaBatch.Pinned(sourceRoot,JsonSerializer.SerializeToElement(pin,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase}));
    }
}

