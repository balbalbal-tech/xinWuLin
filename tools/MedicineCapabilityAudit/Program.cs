using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;

if(args.Length!=3||args[0] is not ("--write" or "--check" or "--self-test"))
    throw new ArgumentException("--write|--check|--self-test source-usable.txt report.json");
AuditPaths.RequireDistinct(args[1],args[2]);
var report=MedicineAudit.Build(args[1]);
string rendered=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n";
if(args[0]=="--write")AuditPaths.WriteReport(args[1],args[2],rendered);
else if(!File.Exists(args[2])||File.ReadAllText(args[2])!=rendered)throw new InvalidDataException("medicine_audit_report_stale");
if(args[0]=="--self-test")MedicineAudit.Test(report,args[1]);
Console.WriteLine($"PASS medicine capability audit: rows={report.Rows.Length}; parserReadable={report.ParserReadable}; unsupported={report.Rows.Length-report.ParserReadable}; grantAuthority=false; mode={args[0]}");

internal sealed record AuditAttempt(string Effect,bool Readable,string? Rejection,ImmediateMedicineDefinition? Definition);
internal sealed record AuditRow(int PhysicalLine,string RawRowSha256,string Name,string[] Identity,string[] EffectSymbols,
    string Duration,string Replacement,string PkFlag,string Script,string TradeFlag,string DiscardFlag,string Cooldown,
    string[] OriginalColumns,string[] ReviewReasons,AuditAttempt[] Attempts,bool ParserReadable,string ExecutionAuthority);
internal sealed record AuditReport(int SchemaVersion,string SourceSha256,string SourceEncoding,string[] OriginalHeader,string ParserScope,
    string InventoryPolicy,string CooldownUnits,int ParserReadable,SortedDictionary<string,int> ReviewReasonCounts,AuditRow[] Rows);
internal static class MedicineAudit
{
    internal static AuditReport Build(string path)
    {
        // Real production Load validates the pinned raw bytes, size and strict GBK first.
        var catalog=MobileImmediateMedicineCatalog.Load(path);
        byte[] raw=File.ReadAllBytes(path);
        string digest=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
        if(digest!=MobileMedicineSource.Sha256)throw new InvalidDataException("medicine_audit_source_changed_during_read");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var lines=gbk.GetString(raw).Replace("\r\n","\n",StringComparison.Ordinal).Split('\n');
        var rawLines=new List<byte[]>();int start=0;
        for(int pos=0;pos<=raw.Length;pos++)
        {
            if(pos<raw.Length&&raw[pos]!=10)continue;
            int count=pos-start;
            if(pos<raw.Length&&count>0&&raw[pos-1]==13)count--;
            rawLines.Add(raw.AsSpan(start,count).ToArray());start=pos+1;
        }
        if(rawLines.Count!=lines.Length)throw new InvalidDataException("medicine_audit_line_alignment");
        var rows=new List<AuditRow>();
        for(int index=1;index<lines.Length;index++)
        {
            string line=lines[index];if(line.Length==0&&index==lines.Length-1)continue;
            var c=line.Split('\t');if(c.Length!=30)throw new InvalidDataException("medicine_audit_source_row_shape");
            var reasons=new List<string>();
            if(c[23]!="")reasons.Add("script-required");
            if(c[15]!="")reasons.Add("duration-or-tick-mechanism");
            if(c[9]!=""||c[10]!=""||c[13]!=""||c[14]!="")reasons.Add("additional-effect-slots");
            if(c[7] is not ("imme_life_percent_add" or "imme_mana_percent_add"))reasons.Add("not-supported-primary-percent-effect");
            if(c[7]!=c[11]||c[8]!=c[12])reasons.Add("primary-and-third-effect-mismatch");
            if(c[16]!="1")reasons.Add("replacement-policy-not-current-domain");
            if(c[17]!="-1")reasons.Add("pk-policy-not-current-domain");
            var values=new int[3];bool identity=true;
            for(int j=0;j<3;j++)identity&=int.TryParse(c[j+1],NumberStyles.None,CultureInfo.InvariantCulture,out values[j])&&values[j]>=0&&values[j].ToString(CultureInfo.InvariantCulture)==c[j+1];
            if(!identity)reasons.Add("noncanonical-identity");
            var attempts=new List<AuditAttempt>();
            foreach(var effect in Enum.GetValues<ImmediateMedicineEffect>())
            {
                if(!identity){attempts.Add(new(effect.ToString(),false,"audit-noncanonical-identity",null));continue;}
                try{var d=catalog.Require(values[0],values[1],values[2],effect);attempts.Add(new(effect.ToString(),true,null,d));}
                catch(InvalidDataException e){attempts.Add(new(effect.ToString(),false,e.Message,null));}
            }
            bool readable=attempts.Any(a=>a.Readable);
            if(!readable&&reasons.Count==0)reasons.Add("parser-rejection-see-attempts");
            if(readable&&reasons.Count>0)throw new InvalidDataException("medicine_audit_classifier_disagrees_with_parser");
            rows.Add(new(index+1,Convert.ToHexString(SHA256.HashData(rawLines[index])).ToLowerInvariant(),c[0],c[1..4],
                new[]{c[7],c[9],c[11],c[13]},c[15],c[16],c[17],c[23],c[25],c[26],c[27],c,reasons.ToArray(),attempts.ToArray(),readable,"audit-never-grants-or-authorizes-use"));
        }
        var counts=new SortedDictionary<string,int>(StringComparer.Ordinal);
        foreach(var reason in rows.SelectMany(r=>r.ReviewReasons))counts[reason]=counts.GetValueOrDefault(reason)+1;
        return new(1,digest,"strict-GBK936; physical lines include header; row SHA excludes CR/LF",lines[0].Split('\t'), "Current Require called for both HP/MP on every original tuple; parser readability is not runtime admission",
            "Not evaluated or modified: ownership, once-only NEW supply99, instances, receipts, trade/discard permission", "Raw original cell only; no seconds/frame conversion inferred",
            rows.Count(r=>r.ParserReadable),counts,rows.ToArray());
    }
    internal static void Test(AuditReport r,string path)
    {
        int checks=0;void Check(bool yes,string reason){checks++;if(!yes)throw new Exception(reason);}
        Check(r.Rows.Length==480,"all original rows");Check(r.ParserReadable==3,"three readable definitions only");
        Check(r.Rows.Select(x=>string.Join('/',x.Identity)).Distinct().Count()==480,"unique tuples");
        Check(r.Rows.Select(x=>x.PhysicalLine).SequenceEqual(Enumerable.Range(2,480)),"physical provenance no hidden skipped rows");
        foreach(var row in r.Rows){Check(row.Attempts.Length==2,"both handlers evaluated");Check(row.ExecutionAuthority=="audit-never-grants-or-authorizes-use","no grant");Check(row.RawRowSha256.Length==64,"row digest");Check(row.ParserReadable==row.Attempts.Any(a=>a.Definition is not null),"readable requires actual definition");}
        AuditRow Row(int p)=>r.Rows.Single(x=>x.Identity.SequenceEqual(new[]{"1","0",p.ToString(CultureInfo.InvariantCulture)}));
        Check(Row(42).PhysicalLine==120&&Row(42).Attempts.Single(a=>a.Readable).Definition!.Percent==60,"HP original");
        Check(Row(45).PhysicalLine==123&&Row(45).Attempts.Single(a=>a.Readable).Definition!.Percent==60,"MP original");
        Check(Row(422).PhysicalLine==474&&Row(422).Attempts.Single(a=>a.Readable).Definition!.Percent==66,"Guanyin readable not granted");
        Check(Row(422).TradeFlag=="1"&&Row(422).DiscardFlag=="0"&&Row(422).Cooldown=="18","do not discard non-handler policy cells");
        Check(Row(43).ReviewReasons.Contains("replacement-policy-not-current-domain"),"HP100 blank replacement not silently accepted");
        Check(Row(46).ReviewReasons.Contains("replacement-policy-not-current-domain"),"MP100 blank replacement not silently accepted");
        Check(Row(32).ReviewReasons.Contains("additional-effect-slots"),"dual recovery needs atomic multi-effect mechanism");
        Check(Row(203).ReviewReasons.Contains("script-required"),"battle medicine script not ignored");
        var bad=File.ReadAllBytes(path);bad[^1]^=1;
        try{MobileImmediateMedicineCatalog.ParseVerified(bad,MobileMedicineSource.Sha256);throw new Exception("accepted changed source");}catch(InvalidDataException){checks++;}
        foreach(var d in r.Rows.SelectMany(x=>x.Attempts).Where(x=>x.Readable).Select(x=>x.Definition!))
        {Check(d.Restore(d.Effect==ImmediateMedicineEffect.LifePercent?1:0,100)==(d.Effect==ImmediateMedicineEffect.LifePercent?1:0)+d.Percent,"actual handler arithmetic");Check(d.Restore(99,100)==100,"clamp");}
        Console.WriteLine($"PASS medicine audit self-tests {checks}");
    }
}

internal static class AuditPaths
{
    private static string Canonical(string path,int depth=0)
    {
        if(depth>64)throw new IOException("audit-path-link-depth");
        string full=Path.GetFullPath(path),current=Path.GetPathRoot(full)!;
        foreach(string part in full[current.Length..].Split(Path.DirectorySeparatorChar,StringSplitOptions.RemoveEmptyEntries))
        {
            current=Path.Combine(current,part);
            FileSystemInfo info=Directory.Exists(current)?new DirectoryInfo(current):new FileInfo(current);
            if(info.LinkTarget is not null)
            {
                var target=info.ResolveLinkTarget(true)??throw new IOException("audit-unresolved-link");
                current=Canonical(target.FullName,depth+1);
            }
        }
        return Path.TrimEndingDirectorySeparator(current);
    }
    internal static void RequireDistinct(string source,string report)
    {
        var comparer=OperatingSystem.IsWindows()?StringComparer.OrdinalIgnoreCase:StringComparer.Ordinal;
        if(comparer.Equals(Path.GetFullPath(source),Path.GetFullPath(report))||comparer.Equals(Canonical(source),Canonical(report)))
            throw new ArgumentException("source-and-report-must-differ");
    }
    internal static void WriteReport(string source,string report,string content)
    {
        RequireDistinct(source,report);
        string destination=Path.GetFullPath(report);
        string temporary=Path.Combine(Path.GetDirectoryName(destination)!,".medicine-audit-"+Guid.NewGuid().ToString("N")+".tmp");
        try
        {
            using(var stream=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var writer=new StreamWriter(stream,new UTF8Encoding(false)))writer.Write(content);
            RequireDistinct(source,report);
            // Replace the directory entry rather than truncating an existing hard-linked target.
            File.Move(temporary,destination,true);
        }
        finally{if(File.Exists(temporary))File.Delete(temporary);}
    }
}
