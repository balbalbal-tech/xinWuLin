using System.Diagnostics;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;

// Child processes deliberately have their own untouched Lazy state and copied
// output resources. Only newly generated isolated fixture saves are used.
internal static class ColdStoreBoundary
{
    internal static void Verify(string trainingSave,string noCompletionSave,Action<bool,string> check)
    {
        string temp=Path.Combine(Path.GetTempPath(),"training-cold-boundary-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
        try
        {
            foreach(string mode in new[]{"no-completion","missing","tampered","hash-tampered"})
            {
                string area=Path.Combine(temp,mode),binary=Path.Combine(area,"bin"),save=Path.Combine(area,"save");
                Copy(AppContext.BaseDirectory,binary);Directory.CreateDirectory(save);
                File.Copy(Path.Combine(mode=="no-completion"?noCompletionSave:trainingSave,"business-world.json"),Path.Combine(save,"business-world.json"));
                var start=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
                start.ArgumentList.Add(Path.Combine(binary,"Jianxia2.BusinessHost.Tests.dll"));start.ArgumentList.Add("--cold-store-child");start.ArgumentList.Add(mode);start.ArgumentList.Add(save);
                using var child=Process.Start(start)??throw new InvalidOperationException("child_start");
                var stdout=child.StandardOutput.ReadToEndAsync();var stderr=child.StandardError.ReadToEndAsync();
                if(!child.WaitForExit(60_000)){child.Kill(true);throw new TimeoutException("cold_store_child");}
                string text=stdout.GetAwaiter().GetResult(),error=stderr.GetAwaiter().GetResult();
                check(child.ExitCode==0,"cold child "+mode+":"+error);
                check(text.Contains("PASS cold "+mode,StringComparison.Ordinal),"cold child result "+mode);
                Console.Write(text);
                // Each restored resource copy must also succeed in a completely
                // new process, distinguishing cached failure from persistent damage.
                if(mode!="no-completion")
                {
                    start.ArgumentList[2]="restored";
                    using var restored=Process.Start(start)??throw new InvalidOperationException("child_start");
                    var out2=restored.StandardOutput.ReadToEndAsync();var err2=restored.StandardError.ReadToEndAsync();
                    if(!restored.WaitForExit(60_000)){restored.Kill(true);throw new TimeoutException("cold_store_child");}
                    check(restored.ExitCode==0&&out2.GetAwaiter().GetResult().Contains("PASS cold restored",StringComparison.Ordinal),"fresh process restored:"+err2.GetAwaiter().GetResult());
                }
            }
        }
        finally{Directory.Delete(temp,true);}
    }
    internal static void RunChild(string[] args)
    {
        if(args.Length!=3)throw new ArgumentException("cold mode save required");
        string mode=args[1],save=Path.GetFullPath(args[2]),resource=Path.Combine(AppContext.BaseDirectory,"StarterTraining","Resources");
        string file=Path.Combine(save,"business-world.json");byte[] before=File.ReadAllBytes(file);
        void Open(){using var store=new BusinessStore(save,WantedLifecycleWorlds.All);BusinessStore.Validate(store.State);}
        if(mode=="restored"){Open();Console.WriteLine("PASS cold restored");return;}
        if(mode=="no-completion")
        {
            Directory.Move(resource,resource+".held");
            try{Open();if(!before.SequenceEqual(File.ReadAllBytes(file)))throw new InvalidOperationException("no_completion_save_changed");}
            finally{Directory.Move(resource+".held",resource);}
            Console.WriteLine("PASS cold no-completion: missing directory is not required");return;
        }
        byte[]? manifest=null;string path=Path.Combine(resource,"manifest.json");
        if(mode=="missing")Directory.Move(resource,resource+".held");
        else if(mode=="tampered"){manifest=File.ReadAllBytes(path);File.AppendAllText(path," ");}
        else if(mode=="hash-tampered"){manifest=File.ReadAllBytes(path);byte[] changed=(byte[])manifest.Clone();changed[0]^=1;File.WriteAllBytes(path,changed);}
        else throw new ArgumentException("unknown cold mode");
        Exception? first=null;
        try{Open();}catch(Exception e) when(e is IOException or InvalidDataException){first=e;}
        finally{if(mode=="missing")Directory.Move(resource+".held",resource);else File.WriteAllBytes(path,manifest!);}
        if(first is null)throw new InvalidOperationException("bad_resources_accepted");
        if(mode=="missing"&&(first is not DirectoryNotFoundException||!first.Message.Contains(path,StringComparison.Ordinal)))throw new InvalidOperationException("wrong_missing_error",first);
        if(mode=="tampered"&&(first is not InvalidDataException||first.Message!="starter_training_source_length"))throw new InvalidOperationException("wrong_tamper_error",first);
        if(mode=="hash-tampered"&&(first is not InvalidDataException||first.Message!="starter_training_source_hash"))throw new InvalidOperationException("wrong_hash_error",first);
        Exception? second=null;try{Open();}catch(Exception e)when(e is IOException or InvalidDataException){second=e;}
        if(!ReferenceEquals(first,second))throw new InvalidOperationException("lazy_failure_not_cached");
        if(!before.SequenceEqual(File.ReadAllBytes(file)))throw new InvalidOperationException("failed_cold_load_changed_save");
        Console.WriteLine("PASS cold "+mode+": rejected, same exception cached after repair, save unchanged");
    }
    private static void Copy(string source,string target)
    {
        Directory.CreateDirectory(target);int count=0;long bytes=0;
        foreach(string file in Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories))
        {var info=new FileInfo(file);bytes=checked(bytes+info.Length);if(++count>4096||bytes>128L*1024*1024||info.LinkTarget is not null)throw new InvalidDataException("cold_copy_budget_or_link");string destination=Path.Combine(target,Path.GetRelativePath(source,file));Directory.CreateDirectory(Path.GetDirectoryName(destination)!);File.Copy(file,destination);}
    }
}
