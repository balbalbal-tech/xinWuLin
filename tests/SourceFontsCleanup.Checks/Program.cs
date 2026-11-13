using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using FontOwnershipFixture;
using Godot;
using Jianxia2.Client.UI;

internal static class Program
{
    private const string Root="res://assets/ui/source/";
    private const string Diagnostic="SourceFontInitializationCleanupFailure";
    private static bool candidate;
    private static readonly List<string> checks=new();
    private static readonly string[] Expected=
    {
        "invalid_path","unsafe_path","missing_primary","empty_primary",
        "invalid_font_header","truncated_read","constructor_throws_no_returned_object",
        "data_setter_cleanup","allow_fallback_setter_cleanup","resource_name_setter_cleanup",
        "path_metadata_cleanup","hash_metadata_cleanup","missing_fallback_primary_cleanup",
        "nested_fallback_cleanup","fallback_published_primary_not","success_primary",
        "cache_hit_identity","direct_fallback_and_alias","cleanup_error_preserves_original",
        "diagnostic_storage_error_preserves_original","retry_does_not_return_failed_primary"
    };
    private static void Need(bool value,string message)
    { if(!value) throw new InvalidOperationException("fixture_assert:"+message); }
    private static void Pass(string label)
    {
        Need(checks.Count<Expected.Length && Expected[checks.Count]==label,"ordered_label:"+label);
        checks.Add(label); Console.WriteLine("PASS "+label);
    }
    private static Exception Capture(Action action)
    {
        try {action();}
        catch(Exception error) {return error;}
        throw new InvalidOperationException("fixture_expected_exception");
    }
    private static void Early(string label,string path,string messagePrefix)
    {
        int created=Probe.Created.Count,cache=SourceFonts.CachedFontCount;
        var error=Capture(()=>SourceFonts.Load(path));
        Need(error is InvalidDataException && error.Message.StartsWith(messagePrefix,StringComparison.Ordinal),label+":error");
        Need(Probe.Created.Count==created && SourceFonts.CachedFontCount==cache,label+":no_created_or_cached_font");
        Pass(label);
    }
    private static void Fault(string label,string stage)
    {
        string path=Root+label+".ttf";Probe.Files[path]=Probe.Header();
        int start=Probe.Created.Count,cache=SourceFonts.CachedFontCount,attempts=Probe.ConstructorAttempts;
        var injected=new InvalidOperationException("injected:"+stage);
        Probe.Faults.Add((path,stage,injected));
        var error=Capture(()=>SourceFonts.Load(path));Probe.Faults.Clear();
        Need(ReferenceEquals(error,injected),label+":same_exception");
        Need(SourceFonts.CachedFontCount==cache,label+":not_published");
        Need(Probe.ConstructorAttempts==attempts+1,label+":one_constructor_attempt");
        if(stage=="Constructor")
            Need(Probe.Created.Count==start,label+":no_returned_object_to_dispose");
        else
        {
            Need(Probe.Created.Count==start+1,label+":one_returned_object");
            var font=Probe.Created[start];
            Need(font.DisposeAttempts==(candidate?1:0),label+":dispose_attempt_count");
            Need(font.Disposed==candidate,label+":disposal_state");
        }
        Pass(label);
    }
    private sealed class NonWritableDataException : Exception
    {
        private readonly IDictionary values=new ReadOnlyDictionary<object,object>(new Dictionary<object,object>());
        internal NonWritableDataException():base("injected:readonly_data") {}
        public override IDictionary Data=>values;
    }
    private static void CleanupFault(string label,bool immutableData,FontFile shared)
    {
        string path=Root+label+".ttf";Probe.Files[path]=Probe.Header();
        int start=Probe.Created.Count,cache=SourceFonts.CachedFontCount;
        Exception original=immutableData?new NonWritableDataException():new InvalidOperationException("injected:primary");
        var cleanup=new InvalidOperationException("injected:cleanup");
        Probe.Faults.Add((path,"Data",original));Probe.Faults.Add((path,"Dispose",cleanup));
        var error=Capture(()=>SourceFonts.Load(path));Probe.Faults.Clear();
        Need(ReferenceEquals(error,original),label+":original_error_not_replaced");
        Need(Probe.Created.Count==start+1 && SourceFonts.CachedFontCount==cache,label+":unpublished");
        Need(Probe.Created[start].DisposeAttempts==(candidate?1:0),label+":attempted_once");
        Need(!Probe.Created[start].Disposed,label+":failed_cleanup_not_success");
        Need(shared.DisposeAttempts==0 && !shared.Disposed,label+":shared_fallback_untouched");
        if(candidate && !immutableData) Need(ReferenceEquals(error.Data[Diagnostic],cleanup),label+":cleanup_diagnostic");
        else Need(!error.Data.Contains(Diagnostic),label+":no_false_diagnostic");
        Pass(label);
    }
    private static void Run()
    {
        Need(SourceFonts.CachedFontCount==0,"fresh_process_cache");
        Early("invalid_path","res://elsewhere/font.ttf","Unsupported source font path:");
        Early("unsafe_path",Root+"../font.ttf","Unsafe font path:");
        Early("missing_primary",Root+"missing.ttf","Missing font file:");
        Probe.Files[Root+"empty.ttf"]=System.Array.Empty<byte>();
        Early("empty_primary",Root+"empty.ttf","Font size limit:");
        Probe.Files[Root+"bad.ttf"]=new byte[12];
        Early("invalid_font_header",Root+"bad.ttf","asset_font_format:");
        Probe.Files[Root+"short.ttf"]=Probe.Header();Probe.ShortReads.Add(Root+"short.ttf");
        Early("truncated_read",Root+"short.ttf","Incomplete font read:");Probe.ShortReads.Clear();
        Fault("constructor_throws_no_returned_object","Constructor");
        Fault("data_setter_cleanup","Data");
        Fault("allow_fallback_setter_cleanup","AllowSystemFallback");
        Fault("resource_name_setter_cleanup","ResourceName");
        Fault("path_metadata_cleanup","SetMeta:source_font_path");
        Fault("hash_metadata_cleanup","SetMeta:source_font_sha256");

        string retryPath=Root+"missing_fallback_primary.ttf";
        Probe.Files[retryPath]=Probe.Header();int start=Probe.Created.Count;
        var missing=Capture(()=>SourceFonts.Load(retryPath));
        Need(missing is InvalidDataException && missing.Message=="Missing font file: "+SourceFonts.CjkFallbackPath,"missing_fallback:original_error");
        Need(Probe.Created.Count==start+1 && SourceFonts.CachedFontCount==0,"missing_fallback:not_cached");
        var failedPrimary=Probe.Created[start];
        Need(failedPrimary.DisposeAttempts==(candidate?1:0) && failedPrimary.Disposed==candidate,"missing_fallback:cleanup");
        Pass("missing_fallback_primary_cleanup");

        string nestedPath=Root+"nested.ttf";
        Probe.Files[nestedPath]=Probe.Header();Probe.Files[SourceFonts.CjkFallbackPath]=Probe.Header();
        var nestedError=new InvalidOperationException("injected:recursive_fallback_data");
        Probe.Faults.Add((SourceFonts.CjkFallbackPath,"Data",nestedError));start=Probe.Created.Count;
        var nested=Capture(()=>SourceFonts.Load(nestedPath));Probe.Faults.Clear();
        Need(ReferenceEquals(nested,nestedError),"nested:same_exception");
        Need(Probe.Created.Count==start+2 && SourceFonts.CachedFontCount==0,"nested:two_unpublished");
        Need(Probe.Created.Skip(start).All(f=>f.DisposeAttempts==(candidate?1:0)&&f.Disposed==candidate),"nested:each_cleanup");
        Pass("nested_fallback_cleanup");

        string setterPath=Root+"fallback_setter.ttf";Probe.Files[setterPath]=Probe.Header();
        var setterError=new InvalidOperationException("injected:primary_fallback_setter");
        Probe.Faults.Add((setterPath,"Fallbacks",setterError));start=Probe.Created.Count;
        var setter=Capture(()=>SourceFonts.Load(setterPath));Probe.Faults.Clear();
        Need(ReferenceEquals(setter,setterError),"setter:same_exception");
        Need(Probe.Created.Count==start+2 && SourceFonts.CachedFontCount==1,"setter:only_fallback_published");
        var primary=Probe.Created[start];var shared=Probe.Created[start+1];
        Need(primary.InputPath==setterPath && primary.DisposeAttempts==(candidate?1:0),"setter:primary_cleanup");
        int opens=Probe.Opens;
        Need(ReferenceEquals(SourceFonts.Load(SourceFonts.CjkFallbackPath),shared)&&Probe.Opens==opens,"setter:shared_cache_identity");
        Need(shared.DisposeAttempts==0&&!shared.Disposed,"setter:shared_fallback_alive");
        Pass("fallback_published_primary_not");

        string successPath=Root+"success.ttf";Probe.Files[successPath]=Probe.Header();start=Probe.Created.Count;
        var success=SourceFonts.Load(successPath);
        Need(Probe.Created.Count==start+1 && SourceFonts.CachedFontCount==2,"success:published_once");
        Need(success.Data.SequenceEqual(Probe.Header())&&!success.AllowSystemFallback&&success.ResourceName=="success.ttf","success:properties");
        Need(success.Metadata["source_font_path"]==successPath,"success:path_metadata");
        Need(success.Metadata["source_font_sha256"]==Convert.ToHexString(SHA256.HashData(Probe.Header())).ToLowerInvariant(),"success:hash_metadata");
        Need(success.Fallbacks.Count==1&&ReferenceEquals(success.Fallbacks[0],shared),"success:shared_fallback");
        Need(success.DisposeAttempts==0&&shared.DisposeAttempts==0,"success:no_dispose");
        Pass("success_primary");

        opens=Probe.Opens;start=Probe.Created.Count;
        Need(ReferenceEquals(SourceFonts.Load(successPath),success)&&Probe.Opens==opens&&Probe.Created.Count==start,"cache:exact_identity_no_IO_or_allocation");
        Pass("cache_hit_identity");

        Need(ReferenceEquals(SourceFonts.Load(SourceFonts.CjkFallbackPath),shared)&&shared.Fallbacks.Count==0,"direct_fallback:no_recursion");
        const string alias="res://assets/fonts/simhei.ttf";Probe.Files[alias]=Probe.Header();start=Probe.Created.Count;
        var aliasFont=SourceFonts.Load(alias);
        Need(Probe.Created.Count==start+1&&SourceFonts.CachedFontCount==3&&aliasFont.Fallbacks.Count==0,"alias:original_exclusion");
        Need(aliasFont.DisposeAttempts==0&&shared.DisposeAttempts==0,"alias:borrowed_untouched");
        Pass("direct_fallback_and_alias");

        CleanupFault("cleanup_error_preserves_original",false,shared);
        CleanupFault("diagnostic_storage_error_preserves_original",true,shared);
        start=Probe.Created.Count;var retry=SourceFonts.Load(retryPath);
        Need(Probe.Created.Count==start+1&&SourceFonts.CachedFontCount==4,"retry:new_publication");
        Need(!ReferenceEquals(retry,failedPrimary)&&ReferenceEquals(retry,SourceFonts.Load(retryPath)),"retry:not_failed_object");
        Need(retry.Fallbacks.Count==1&&ReferenceEquals(retry.Fallbacks[0],shared)&&shared.DisposeAttempts==0,"retry:shared_unchanged");
        Need(retry.DisposeAttempts==0,"retry:new_primary_not_disposed");
        Pass("retry_does_not_return_failed_primary");
        Need(checks.SequenceEqual(Expected),"all_21_ordered");
    }
    private static int Main(string[] args)
    {
        if(args.Length!=2 || args[0] is not ("baseline" or "candidate"))
        {Console.Error.WriteLine("usage: fixture baseline|candidate output.json");return 2;}
        candidate=args[0]=="candidate";
        string? error=null;int code=0;
        try {Run();}
        catch(Exception failure) {error=failure.ToString();code=1;Console.Error.WriteLine(error);}
        var result=new
        {
            schema=1,mode=args[0],
            status=code!=0?"FAILED":candidate?"CANDIDATE_MANAGED_CONTRACT_PASSED":"BASELINE_CLEANUP_GAP_OBSERVED",
            check_count=checks.Count,checks,error,
            scope="Entire SourceFonts source and real AssetFile validator with fixture-only managed Godot API doubles; no native font allocation/decoding/refcounts/UI proof.",
            cache_count=SourceFonts.CachedFontCount,constructor_attempts=Probe.ConstructorAttempts,
            file_opens=Probe.Opens,file_disposals=Probe.FileDisposals,
            fonts=Probe.Created.Select((f,i)=>new {ordinal=i,path=f.InputPath,dispose_attempts=f.DisposeAttempts,disposed=f.Disposed,fallback_count=f.Fallbacks.Count}).ToArray(),
            native_executed=false
        };
        File.WriteAllText(args[1],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+result.status+" "+checks.Count);
        return code;
    }
}
