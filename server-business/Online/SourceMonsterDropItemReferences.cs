using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;

namespace Jianxia2.BusinessHost;

public readonly record struct SourceDropItemTuple(int Genre,int Detail,int Particular);
public enum SourceDropItemReferenceStatus { TableUnsupported, TupleUnsupported, NoDecodedCanonicalMatch, UniqueDecodedCanonicalMatch, AmbiguousDecodedCanonicalMatches }
public sealed record SourceDropItemCandidate(SourceDropItemTuple Key,string SourcePath,int PhysicalLine,
    string SourceSha256,string GitBlobSha1,string RawRowSha256,IReadOnlyList<string> Columns,JsonElement RawConfiguration);
public sealed record SourceDropItemReference(SourceDropIniRow DropRow,SourceDropItemTuple? Key,
    SourceDropItemReferenceStatus Status,IReadOnlyList<SourceDropItemCandidate> Candidates)
{
    public bool MultipleSourceTables => Candidates.Select(c=>c.SourcePath).Distinct(StringComparer.Ordinal).Skip(1).Any();
    public bool MultipleHeaderLayouts => Candidates.Select(c=>JsonSerializer.Serialize(c.Columns)).Distinct(StringComparer.Ordinal).Skip(1).Any();
    public bool HasDefaultedTupleComponents => DropRow.Genre.Status==SourceDropIniValueStatus.NativeDefault||
        DropRow.Detail.Status==SourceDropIniValueStatus.NativeDefault||DropRow.Particular.Status==SourceDropIniValueStatus.NativeDefault;
    public bool RuntimeEnabled => false;
}
public sealed record SourceDropItemCorpusIdentity(string Repository,string Revision,string ExpandedSha256,
    int DecodedTables,int OpaqueTables,int UnavailableTables,int NumericDescriptorRows);
public sealed class SourceMonsterDropItemReferenceQuery
{
    public SourceMonsterDropIniConfiguration DropTable { get; }
    public SourceDropItemCorpusIdentity ItemCorpus { get; }
    public IReadOnlyList<SourceDropItemReference> Rows { get; }
    public bool RuntimeEnabled => false;
    public string UnsupportedReason => "cross_configuration_reference_only_not_native_item_dispatch_or_creation_authority";
    public string MissingMatchMeaning => "no_exact_tuple_in_decoded_numeric_rows_opaque_and_unavailable_sources_remain_unknown";
    internal SourceMonsterDropItemReferenceQuery(SourceMonsterDropIniConfiguration table,
        SourceDropItemCorpusIdentity corpus,List<SourceDropItemReference> rows)
    {DropTable=table;ItemCorpus=corpus;Rows=rows.AsReadOnly();}
}

public static class SourceMonsterDropItemReferenceReader
{
    public static SourceMonsterDropItemReferenceQuery ReadDropItemReferences(this SourceMonsterReferencedContent references,
        SourceMonsterConfiguration monsters,string sourceRowId)=>references.ReadDropTable(monsters,sourceRowId).ReadItemReferences();

    // Uses the shipping authenticated canonical corpus, never the capability/grant catalog.
    public static SourceMonsterDropItemReferenceQuery ReadItemReferences(this SourceMonsterDropIniConfiguration table)
    {
        ArgumentNullException.ThrowIfNull(table);
        var items=SourceItemConfiguration.Current;var document=items.Document;
        string repository=document.GetProperty("repository").GetString()!,revision=document.GetProperty("commit").GetString()!;
        if(repository!="balbalbal-tech/gs"||revision!=SourceMonsterReferencedContent.EvidenceRevision)
            throw new InvalidDataException("source_drop_item_corpus_revision");
        var coverage=document.GetProperty("coverage");
        var corpus=new SourceDropItemCorpusIdentity(repository,revision,SourceItemConfiguration.TrustedRawSha256,
            coverage.GetProperty("decodedFiles").GetInt32(),coverage.GetProperty("opaqueByteFiles").GetInt32(),
            coverage.GetProperty("unavailableFiles").GetInt32(),items.NumericDescriptorRows);
        var columns=document.GetProperty("tables").EnumerateArray().ToDictionary(t=>t.GetProperty("sourcePath").GetString()!,
            t=>(IReadOnlyList<string>)Array.AsReadOnly(t.GetProperty("columns").EnumerateArray().Select(x=>x.GetString()!).ToArray()),StringComparer.Ordinal);
        // Cache by the complete int tuple: repeated drop references share candidate lists,
        // without dropping any canonical row, source table or layout.
        var cache=new Dictionary<SourceItemKey,IReadOnlyList<SourceDropItemCandidate>>();
        var result=new List<SourceDropItemReference>();
        foreach(var row in table.Rows)
        {
            if(!table.ArithmeticAvailable)
            {result.Add(new(row,null,SourceDropItemReferenceStatus.TableUnsupported,Array.Empty<SourceDropItemCandidate>()));continue;}
            if(row.Genre.Value is not int genre||row.Detail.Value is not int detail||row.Particular.Value is not int particular)
            {result.Add(new(row,null,SourceDropItemReferenceStatus.TupleUnsupported,Array.Empty<SourceDropItemCandidate>()));continue;}
            var key=new SourceItemKey(genre,detail,particular);var viewKey=new SourceDropItemTuple(genre,detail,particular);
            if(!cache.TryGetValue(key,out var candidates))
            {
                candidates=Array.AsReadOnly(items.FindAll(key).Select(c=>new SourceDropItemCandidate(viewKey,c.SourcePath,c.PhysicalLine,
                    c.SourceSha256,c.GitBlob,c.RawRowSha256,columns[c.SourcePath],c.RawConfiguration.Clone())).ToArray());
                cache.Add(key,candidates);
            }
            var status=candidates.Count==0?SourceDropItemReferenceStatus.NoDecodedCanonicalMatch:
                candidates.Count==1?SourceDropItemReferenceStatus.UniqueDecodedCanonicalMatch:SourceDropItemReferenceStatus.AmbiguousDecodedCanonicalMatches;
            result.Add(new(row,viewKey,status,candidates));
        }
        return new(table,corpus,result);
    }
}
