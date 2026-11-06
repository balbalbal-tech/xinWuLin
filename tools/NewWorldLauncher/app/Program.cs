using System.Text.Json;
using XinWuLin.NewWorldLauncher;
using System.Security.Cryptography;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;
internal static class Program
{
    private static void ValidateSmoke(int? value){if(value is not null&&(value<60||value>600))throw new ArgumentOutOfRangeException(nameof(value));}
    private static object[] Loaded()=>new[]{typeof(Program).Assembly,typeof(WorldLauncher).Assembly,typeof(WorldService).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>(object)new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()}).ToArray();
    public static int Main(string[] args)
    {
        try
        {
            if(args.Length is <7 or >10)throw new ArgumentException("create <parent> <dotnet> <godot> <serviceApp> <uiProject> <ownerLevel> <targetLevel> <seed> [smokeFrames] OR resume <parent> <dotnet> <godot> <serviceApp> <uiProject> <sessionGuid> [smokeFrames]");
            var paths=new LaunchPaths(args[2],args[3],args[4],args[5]);LaunchSelection selected;int? frames;
            if(args[0]=="create"&&args.Length is 9 or 10)
            {frames=args.Length==10?int.Parse(args[9]):null;ValidateSmoke(frames);selected=WorldLauncher.Create(args[1],paths,int.Parse(args[6]),int.Parse(args[7]),uint.Parse(args[8]));}
            else if(args[0]=="resume"&&args.Length is 7 or 8)
            {frames=args.Length==8?int.Parse(args[7]):null;ValidateSmoke(frames);selected=WorldLauncher.Resume(args[1],Guid.Parse(args[6]),paths);}
            else throw new ArgumentException("launcher_mode_or_arguments");
            Console.WriteLine(JsonSerializer.Serialize(new{stage="verified_NEW_session",sessionId=selected.Descriptor.SessionId,worldId=selected.Descriptor.WorldId,sessionDirectory=selected.SessionDirectory,revision=selected.Current.Revision,hp=selected.Current.Target.Hp,loaded=frames is null?null:Loaded()}));Console.Out.Flush();
            var exit=WorldLauncher.OpenGui(selected,paths,frames);Console.WriteLine(JsonSerializer.Serialize(new{stage="gui_exit",exit.ExitCode,exit.StandardOutputFile,exit.StandardErrorFile}));Console.Out.Flush();return exit.ExitCode;
        }
        catch(Exception e)when(e is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or TimeoutException or JsonException or System.ComponentModel.Win32Exception or FormatException or OverflowException)
        {Console.Error.WriteLine(e.GetType().Name+":"+e.Message+"; no automatic reset, deletion or retry. A NEW creation may already exist in the selected parent.");return 1;}
    }
}
