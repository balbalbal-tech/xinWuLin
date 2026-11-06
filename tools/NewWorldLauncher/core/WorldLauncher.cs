using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatProfile;
namespace XinWuLin.NewWorldLauncher;

public sealed record LaunchPaths(string Dotnet,string Godot,string ServiceApplication,string UiProject);
public sealed record LaunchDescriptor(int Version,string Format,string Parent,Guid SessionId,Guid WorldId,uint MapId,long MapEpoch,Guid OwnerId,int OwnerLevel,Guid TargetId,int TargetLevel,uint InitialSeed,string ServiceFingerprint,string UiFingerprint);
public sealed record LaunchSelection(string SessionDirectory,string WorldDirectory,string ClientDirectory,LaunchDescriptor Descriptor,WorldSnapshot Current);
public sealed record GuiExit(int ExitCode,string StandardOutputFile,string StandardErrorFile);

// Explicit trusted-local launcher. Hashes/policy labels do not authenticate accounts or software.
public static class WorldLauncher
{
    public const string Format="NEW-world-launcher-v1",Prefix="new-world-launch-v1-";
    private static readonly string[] ServiceFiles={"App.dll","App.deps.json","App.runtimeconfig.json","NewCombatWorldProcess.dll","NewCombatWorldJournal.dll","NewCombatWorldAggregate.dll","NewCombatProfile.dll","SourceAlignedDamage.dll"};
    private static readonly string[] UiFiles={"project.godot","WorldMain.tscn","WorldRoot.cs","WorldBoard.cs","WorldViewSession.cs",".godot/mono/temp/bin/Debug/NewWorldCombatDemo.dll",".godot/mono/temp/bin/Debug/NewCombatWorldClient.dll",".godot/mono/temp/bin/Debug/NewCombatWorldProcess.dll",".godot/mono/temp/bin/Debug/NewCombatWorldJournal.dll",".godot/mono/temp/bin/Debug/NewCombatWorldAggregate.dll",".godot/mono/temp/bin/Debug/NewCombatProfile.dll",".godot/mono/temp/bin/Debug/SourceAlignedDamage.dll"};
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string Parent(string path)
    {string full=Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));DirectoryShape(full);return full;}
    private static void DirectoryShape(string path)
    {for(DirectoryInfo? d=new(path);d is not null;d=d.Parent){var a=File.GetAttributes(d.FullName);if((a&FileAttributes.Directory)==0||(a&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("launcher_directory_attributes");}}
    private static void FileShape(string path)
    {if((File.GetAttributes(path)&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)throw new InvalidDataException("launcher_file_attributes");}
    private static byte[] Read(string path,int maximum)
    {FileShape(path);using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length<1||f.Length>maximum)throw new InvalidDataException("launcher_file_size");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1||f.Length!=b.Length)throw new IOException("launcher_file_changed");return b;}
    private static string Fingerprint(string root,IEnumerable<string> names)
    {DirectoryShape(root);var s=new StringBuilder();foreach(string name in names){var bytes=Read(Path.Combine(root,name),16*1024*1024);s.Append(name).Append(' ').Append(Hash(bytes)).Append('\n');}return Hash(Encoding.UTF8.GetBytes(s.ToString()));}
    private static (LaunchPaths Paths,string Service,string Ui) ValidatePaths(LaunchPaths p)
    {
        var paths=new LaunchPaths(Path.GetFullPath(p.Dotnet),Path.GetFullPath(p.Godot),Path.GetFullPath(p.ServiceApplication),Parent(p.UiProject));FileShape(paths.Dotnet);FileShape(paths.Godot);FileShape(paths.ServiceApplication);
        if(Path.GetFileName(paths.ServiceApplication)!="App.dll")throw new ArgumentException("explicit_world_service_App_required");
        return(paths,Fingerprint(Path.GetDirectoryName(paths.ServiceApplication)!,ServiceFiles),Fingerprint(paths.UiProject,UiFiles));
    }
    private static void WriteNew(string path,byte[] bytes)
    {using var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.WriteThrough);f.Write(bytes);f.Flush(true);}
    private static void PublishDescriptor(string root,LaunchDescriptor d)
    {
        byte[] b=WorldWire.Encode(d);if(b.Length>16384)throw new InvalidDataException("launcher_descriptor_size");string stage=Path.Combine(root,".pending-session-"+Guid.NewGuid().ToString("N")+".json");WriteNew(stage,b);string final=Path.Combine(root,"session.json");File.Move(stage,final,false);
        if(!Read(final,16384).AsSpan().SequenceEqual(b))throw new IOException("launcher_descriptor_outcome_unknown");
    }
    private static WorldSnapshot Probe(LaunchPaths paths,IEnumerable<string> arguments)
    {
        var info=new ProcessStartInfo(paths.Dotnet){RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};info.ArgumentList.Add(paths.ServiceApplication);foreach(var a in arguments)info.ArgumentList.Add(a);
        using var p=Process.Start(info)??throw new IOException("launcher_service_start_failed");var errors=p.StandardError.ReadToEndAsync();
        try
        {
            string? line=p.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();if(line is null)throw new IOException("launcher_service_no_hello");
            var reply=WorldWire.Decode<WorldReply>(Encoding.UTF8.GetBytes(line),WorldWire.MaximumReplyBytes);
            if(reply.Protocol!=WorldWire.Protocol||reply.RequestId!=Guid.Empty||reply.Kind!=WorldReplyKind.Snapshot||reply.Receipt is not null||reply.Current is not { } s||s.PolicyId!=SyntheticWorld.PolicyId||s.AttributeProfileId!=NewTestProfile.PolicyId||
                s.WorldId==Guid.Empty||s.Owner.Id==Guid.Empty||s.Target.Id==Guid.Empty||s.Owner.Id==s.Target.Id||s.Owner.Level is <1 or >20||s.Target.Level is <1 or >20||reply.Code!="ready:"+WorldJournal.DirectoryPrefix+s.WorldId.ToString("N"))throw new InvalidDataException("launcher_NEW_service_hello");
            p.StandardInput.Close();if(!p.WaitForExit(5000))throw new TimeoutException("launcher_setup_service_exit");
            string error=errors.GetAwaiter().GetResult();if(p.ExitCode!=0||error.Length!=0)throw new IOException("launcher_setup_service_failed");return s;
        }
        finally
        {
            if(!p.HasExited){try{p.StandardInput.Close();}catch(IOException){}if(!p.WaitForExit(1000)){p.Kill(true);p.WaitForExit(1000);}}
        }
    }
    public static LaunchSelection Create(string existingOwnedParent,LaunchPaths inputs,int ownerLevel,int targetLevel,uint seed)
    {
        if(ownerLevel is <1 or >20||targetLevel is <1 or >20)throw new ArgumentOutOfRangeException(nameof(ownerLevel));string parent=Parent(existingOwnedParent);var verified=ValidatePaths(inputs);Guid id=Guid.NewGuid();string root=Path.Combine(parent,Prefix+id.ToString("N"));
        using var claim=new FileStream(Path.Combine(parent,".new-world-launch-create-"+id.ToString("N")+".lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None);
        if(Path.Exists(root))throw new IOException("launcher_session_exists");Directory.CreateDirectory(root);DirectoryShape(root);if(Directory.EnumerateFileSystemEntries(root).Any())throw new IOException("launcher_new_directory_not_empty");
        WriteNew(Path.Combine(root,"creation-attempt.json"),WorldWire.Encode(new{Format,SessionId=id,OwnerLevel=ownerLevel,TargetLevel=targetLevel,InitialSeed=seed,Notice="A failed/uncertain service create is not automatically retried or deleted."}));
        var s=Probe(verified.Paths,new[]{"create",root,ownerLevel.ToString(System.Globalization.CultureInfo.InvariantCulture),targetLevel.ToString(System.Globalization.CultureInfo.InvariantCulture),seed.ToString(System.Globalization.CultureInfo.InvariantCulture)});
        if(s.Revision!=0||s.ReceiptCount!=0||s.ProbabilitySeed!=seed||s.Owner.Level!=ownerLevel||s.Target.Level!=targetLevel||s.Owner.Hp!=s.Owner.MaximumHp||s.Target.Hp!=s.Target.MaximumHp)throw new InvalidDataException("launcher_fresh_creation_mismatch");
        string client=Path.Combine(root,"client");if(Path.Exists(client))throw new IOException("launcher_client_destination_exists");Directory.CreateDirectory(client);
        var d=new LaunchDescriptor(1,Format,parent,id,s.WorldId,s.MapId,s.MapEpoch,s.Owner.Id,s.Owner.Level,s.Target.Id,s.Target.Level,seed,verified.Service,verified.Ui);PublishDescriptor(root,d);
        return new(root,Path.Combine(root,WorldJournal.DirectoryPrefix+s.WorldId.ToString("N")),client,d,s);
    }
    public static LaunchSelection Resume(string existingOwnedParent,Guid sessionId,LaunchPaths inputs)
    {
        if(sessionId==Guid.Empty)throw new ArgumentException("launcher_session_id");string parent=Parent(existingOwnedParent);string root=Path.Combine(parent,Prefix+sessionId.ToString("N"));DirectoryShape(root);var verified=ValidatePaths(inputs);
        var d=WorldWire.Decode<LaunchDescriptor>(Read(Path.Combine(root,"session.json"),16384),16384);
        if(d.Version!=1||d.Format!=Format||d.Parent!=parent||d.SessionId!=sessionId||d.WorldId==Guid.Empty||d.OwnerId==Guid.Empty||d.TargetId==Guid.Empty||d.OwnerId==d.TargetId||d.OwnerLevel is <1 or >20||d.TargetLevel is <1 or >20||d.ServiceFingerprint!=verified.Service||d.UiFingerprint!=verified.Ui)throw new InvalidDataException("launcher_session_binding");
        string world=Path.Combine(root,WorldJournal.DirectoryPrefix+d.WorldId.ToString("N")),client=Path.Combine(root,"client");DirectoryShape(world);DirectoryShape(client);
        var s=Probe(verified.Paths,new[]{"open",world});if(s.WorldId!=d.WorldId||s.MapId!=d.MapId||s.MapEpoch!=d.MapEpoch||s.Owner.Id!=d.OwnerId||s.Target.Id!=d.TargetId||s.Owner.Level!=d.OwnerLevel||s.Target.Level!=d.TargetLevel)throw new InvalidDataException("launcher_live_world_mismatch");
        return new(root,world,client,d,s);
    }
    public static GuiExit OpenGui(LaunchSelection selected,LaunchPaths inputs,int? smokeFrames=null)
    {
        if(smokeFrames is not null&&(smokeFrames<60||smokeFrames>600))throw new ArgumentOutOfRangeException(nameof(smokeFrames));
        // Re-read and verify the durable descriptor/current world immediately before launching.
        var current=Resume(selected.Descriptor.Parent,selected.Descriptor.SessionId,inputs);var verified=ValidatePaths(inputs);string tag=Guid.NewGuid().ToString("N");string stdout=Path.Combine(current.SessionDirectory,"gui-"+tag+".stdout.log"),stderr=Path.Combine(current.SessionDirectory,"gui-"+tag+".stderr.log");
        using var output=new FileStream(stdout,FileMode.CreateNew,FileAccess.Write,FileShare.Read);using var error=new FileStream(stderr,FileMode.CreateNew,FileAccess.Write,FileShare.Read);
        var info=new ProcessStartInfo(verified.Paths.Godot){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        if(smokeFrames is int frames)foreach(string a in new[]{"--headless","--max-fps","60","--quit-after",frames.ToString(System.Globalization.CultureInfo.InvariantCulture)})info.ArgumentList.Add(a);
        foreach(string a in new[]{"--path",verified.Paths.UiProject,"--","--dotnet",verified.Paths.Dotnet,"--service-app",verified.Paths.ServiceApplication,"--world",current.WorldDirectory,"--client-parent",current.ClientDirectory})info.ArgumentList.Add(a);
        using var gui=Process.Start(info)??throw new IOException("launcher_gui_start_failed");var aOut=gui.StandardOutput.BaseStream.CopyToAsync(output);var aErr=gui.StandardError.BaseStream.CopyToAsync(error);gui.WaitForExit();Task.WaitAll(aOut,aErr);output.Flush(true);error.Flush(true);return new(gui.ExitCode,stdout,stderr);
    }
}
