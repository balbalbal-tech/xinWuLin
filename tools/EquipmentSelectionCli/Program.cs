using System.Globalization;
using System.Text.Json;
using Jianxia2.SourceEvidence;
using Jianxia2.Tools.EquipmentCandidates;
try
{
    LinuxSafeFiles.RequireLinux();
    if(args.Length<1||args.Length%2!=1)throw new ArgumentException("command_and_option_value_pairs_required");
    var options=new Dictionary<string,string>(StringComparer.Ordinal);
    for(int i=1;i<args.Length;i+=2)if(!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("duplicate_option");
    void Shape(params string[] names){if(options.Count!=names.Length||names.Any(n=>!options.ContainsKey(n)))throw new ArgumentException("unexpected_or_missing_option");}
    switch(args[0])
    {
        case "generate":
            Shape("--source-root","--output","--revision","--tuples");
            if(!int.TryParse(options["--revision"],NumberStyles.None,CultureInfo.InvariantCulture,out int revision)||revision<1||revision.ToString(CultureInfo.InvariantCulture)!=options["--revision"])throw new ArgumentException("canonical_positive_revision_required");
            var bytes=CandidateSelection.Generate(options["--source-root"],revision,CandidateSelection.Tuples(options["--tuples"]));
            LinuxSafeFiles.WriteNew(options["--output"],bytes);
            Console.WriteLine(JsonSerializer.Serialize(new{written=true,count=CandidateSelection.Tuples(options["--tuples"]).Length,identity=GsFullItemCatalog.Hash(bytes),revision}));break;
        case "verify":
            Shape("--source-root","--selection");
            Console.WriteLine(JsonSerializer.Serialize(CandidateSelection.Verify(options["--source-root"],LinuxSafeFiles.Read(options["--selection"],1048576))));break;
        case "self-test":
            Shape("--input");SafetyChecks.Run(options["--input"]);break;
        default:throw new ArgumentException("expected_generate_verify_or_self-test");
    }
    return 0;
}
catch(Exception e)when(e is InvalidDataException or IOException or UnauthorizedAccessException or TypeInitializationException or ArgumentException or InvalidOperationException or PlatformNotSupportedException or JsonException or DllNotFoundException or EntryPointNotFoundException)
{
    Console.Error.WriteLine(JsonSerializer.Serialize(new{error=e.Message}));return 1;
}

internal static class SafetyChecks
{
    internal static void Run(string input)
    {
        using(var once=new LengthOnceStream([1,2,3],3))
        {if(!LinuxSafeFiles.ReadBounded(once,3).SequenceEqual(new byte[]{1,2,3})||once.LengthReads!=1)throw new InvalidOperationException("single_length_snapshot_failed");}
        void Reject(byte[] data,long length,int maximum)
        {
            using var stream=new LengthOnceStream(data,length);bool rejected=false;
            try{_ = LinuxSafeFiles.ReadBounded(stream,maximum);}catch(Exception e)when(e is InvalidDataException or IOException){rejected=true;}
            if(!rejected||stream.LengthReads!=1)throw new InvalidOperationException("bounded_read_rejection_failed");
        }
        Reject([1,2,3,4],3,3);Reject([1],3,3);Reject([1],long.MaxValue,3);Reject([],0,3);
        // Warm the same success/failure paths and runtime metadata before measuring growth.
        _ = CandidateSelection.Tuples("0/5/29");
        _ = LinuxSafeFiles.Read(input,4096);
        try{_ = LinuxSafeFiles.Read(input+".missing",4096);}catch(IOException){}
        try{LinuxSafeFiles.WriteNew(input,[1]);}catch(IOException){}
        _ = Directory.GetFileSystemEntries("/proc/self/fd");
        int before=Directory.GetFileSystemEntries("/proc/self/fd").Length;
        for(int i=0;i<256;i++)
        {
            _ = LinuxSafeFiles.Read(input,4096);
            try{_ = LinuxSafeFiles.Read(input+".missing",4096);throw new InvalidOperationException("missing_file_accepted");}catch(IOException){}
        }
        for(int i=0;i<16;i++)
        {
            try{LinuxSafeFiles.WriteNew(input,[1]);throw new InvalidOperationException("overwrite_accepted");}catch(IOException){}
        }
        if(CandidateSelection.Tuples(string.Join(',',Enumerable.Range(1,32).Select(n=>"0/5/"+n))).Length!=32)throw new InvalidOperationException("tuple32_rejected");
        bool overLimit=false;try{_ = CandidateSelection.Tuples(string.Join(',',Enumerable.Range(1,33).Select(n=>"0/5/"+n)));}catch(ArgumentException){overLimit=true;}
        if(!overLimit)throw new InvalidOperationException("tuple33_accepted");
        int after=Directory.GetFileSystemEntries("/proc/self/fd").Length;
        if(after!=before)throw new InvalidOperationException("file_descriptor_leak:"+before+":"+after);
        Console.WriteLine(JsonSerializer.Serialize(new{verified=true,lengthSnapshots=1,tailGrowthRejected=true,shrinkRejected=true,oversizeRejected=true,emptyRejected=true,iterations=256,fileDescriptorsBefore=before,fileDescriptorsAfter=after}));
    }
    private sealed class LengthOnceStream(byte[] bytes,long length):MemoryStream(bytes)
    {
        internal int LengthReads{get;private set;}
        public override long Length{get{if(++LengthReads>1)throw new InvalidOperationException("length_queried_twice");return length;}}
    }
}
