using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

// This observes controlled disk-to-loaded metadata/resource correspondence.
// It does NOT claim AssemblyLoadedPath, executable-memory hashing or API equivalence.
internal static class SuccessorIdentity
{
    public sealed record FilePin(string Path, long Bytes, string Sha256);
    public sealed record ResourcePin(string Name, long Bytes, string Sha256);
    public sealed record ModulePin(string Name, string FullName, string Mvid, FilePin Disk,
        string Mode, ResourcePin[] Resources);
    public sealed record Contract(int Version, string ComponentName, string ReceiptPath,
        ModulePin[] Modules, FilePin[] Assets, string InputIdentityResource,
        string InputIdentitySha256, string CompileReceiptSha256);
    static void Need(bool ok, string reason) { if (!ok) throw new InvalidOperationException(reason); }
    static string Sha(Stream stream) => Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    static void PathGate(string path)
    {
        Need(System.IO.Path.IsPathFullyQualified(path) && System.IO.Path.GetFullPath(path) == path, "canonical absolute path");
        for (string? p = path; p != null; p = System.IO.Path.GetDirectoryName(p))
        {
            Need((File.GetAttributes(p) & FileAttributes.ReparsePoint) == 0, "symlink forbidden");
            if (System.IO.Path.GetDirectoryName(p) == p) break;
        }
    }
    static void FileGate(FilePin pin)
    {
        PathGate(pin.Path);
        using var s = new FileStream(pin.Path, FileMode.Open, System.IO.FileAccess.Read, FileShare.Read);
        Need(s.Length == pin.Bytes && Sha(s) == pin.Sha256 && s.Length == pin.Bytes, "fixed bytes: " + pin.Path);
    }
    static string DiskMvid(string path)
    {
        using var s = File.OpenRead(path); using var pe = new PEReader(s);
        var md = pe.GetMetadataReader(); return md.GetGuid(md.GetModuleDefinition().Mvid).ToString("D");
    }
    static void Resources(Assembly assembly, ResourcePin[] expected)
    {
        var names = assembly.GetManifestResourceNames().OrderBy(x => x).ToArray();
        Need(expected.Select(x => x.Name).Distinct().Count() == expected.Length &&
            names.SequenceEqual(expected.Select(x => x.Name).OrderBy(x => x)), "exact loaded resource set");
        foreach (var p in expected)
        {
            using var s = assembly.GetManifestResourceStream(p.Name);
            Need(s != null && s.CanSeek && s.Length == p.Bytes, "loaded resource length");
            Need(Sha(s!) == p.Sha256 && s!.Length == p.Bytes, "loaded resource SHA256");
        }
    }
    public static void CheckAndRecord(string[] args)
    {
        Need(args.Length == 4 && args[0] == "--identity-contract" && args[2] == "--identity-sha256", "fixed user argv");
        PathGate(args[1]);
        byte[] raw = File.ReadAllBytes(args[1]);
        Need(raw.Length <= 65536 && Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant() == args[3], "externally pinned contract");
        var c = JsonSerializer.Deserialize<Contract>(raw) ?? throw new InvalidOperationException("contract null");
        Need(c.Version == 1 && c.ComponentName == "TrainingReadoutAgreement" &&
            c.CompileReceiptSha256.Length == 64, "successor contract");
        var component = typeof(Bootstrap).Assembly;
        Need(component == typeof(TrainingReadoutAgreementProbe).Assembly && component == typeof(Jianxia2.Client.Business.Inventory.NewConfiguredInventoryReadClientState).Assembly &&
            component == typeof(NewConfiguredSourceInventoryView).Assembly && component == typeof(NewTrainingEquipmentClientState).Assembly &&
            component == typeof(NewTrainingEquipmentAppearanceState).Assembly && component == Assembly.GetExecutingAssembly(), "typed component closure");
        var shared = typeof(NewTrainingEquipmentProtocol).Assembly;
        Need(shared != component && shared.GetName().Name == "Jianxia2.Shared", "typed Shared");
        var alc = AssemblyLoadContext.GetLoadContext(component) ?? throw new InvalidOperationException("ALC absent");
        Need(!alc.IsCollectible && alc.GetType().FullName == "GodotPlugins.PluginLoadContext" &&
            AssemblyLoadContext.GetLoadContext(shared) == alc, "exact component/Shared official ALC");
        var host = alc.GetType().Assembly;
        var required = new[] { component, shared, typeof(Node).Assembly, host, typeof(object).Assembly };
        Need(required.Distinct().Count() == 5 && c.Modules.Length == 5 && c.Modules.Select(x => x.Name).Distinct().Count() == 5, "module set");
        var snapshot = AppDomain.CurrentDomain.GetAssemblies(); Need(snapshot.Length <= 256, "bounded loaded snapshot");
        var rows = required.Select(a =>
        {
            var p = c.Modules.Single(x => x.Name == a.GetName().Name);
            Need(snapshot.Count(x => x.GetName().Name == p.Name) == 1, "ambiguous loaded name");
            Need(a.FullName == p.FullName && a.ManifestModule.ModuleVersionId.ToString("D") == p.Mvid &&
                a.GetModules().Length == 1 && !a.IsDynamic, "loaded module identity");
            FileGate(p.Disk); Need(DiskMvid(p.Disk.Path) == p.Mvid, "disk MVID");
            bool mapped = a == component || a == shared;
            if (mapped)
            {
                Need(p.Mode == "controlled-deployment-map" && a.Location == "", "restricted mapped modules");
                Resources(a, p.Resources);
                Need(a == component ? p.Resources.Length == 1 : p.Resources.Length == 11, "mapped resources count");
            }
            else Need(p.Mode == "actual-location" && a.Location == p.Disk.Path && p.Resources.Length == 0, "actual location");
            if (a == host) Need(p.Disk.Sha256 == "aafc84e9ed7251ff2ec7a1579f714cfc2d4cce59b86718b7542bfa697c34610b" &&
                p.Mvid == "8d262a75-e737-4ea9-8930-5eea8a55fd4a", "official Debug host");
            return new { p.Name, p.Mvid, rawLocation = a.Location, disk = p.Disk, evidence = p.Mode,
                contextType = AssemblyLoadContext.GetLoadContext(a)?.GetType().FullName };
        }).ToArray();
        var cp = c.Modules.Single(x => x.Name == c.ComponentName);
        Need(cp.Resources[0].Name == c.InputIdentityResource && cp.Resources[0].Sha256 == c.InputIdentitySha256, "private InputIdentity binding");
        Need(c.Assets.Length == 16 && c.Assets.Select(x => x.Path).Distinct().Count() == 16, "full assets");
        foreach (var p in c.Assets) FileGate(p);
        // Guard must pin this new directory, contract, all files and exclusive receipt.
        PathGate(System.IO.Path.GetDirectoryName(c.ReceiptPath)!);
        Need(System.IO.Path.GetFullPath(c.ReceiptPath) == c.ReceiptPath, "receipt canonical");
        var result = JsonSerializer.SerializeToUtf8Bytes(new { status = "PRECASE_CONTROLLED_LOADED_IDENTITY",
            contractSha256 = args[3], compileReceiptSha256 = c.CompileReceiptSha256, modules = rows,
            assets = c.Assets, actualBackingPathProvenForMappedModules = false, memoryPeHashProven = false,
            releaseDebugApiEquivalent = false, threeCasesRun = false });
        Need(result.Length <= 65536, "bounded receipt");
        using var output = new FileStream(c.ReceiptPath, FileMode.CreateNew, System.IO.FileAccess.Write, FileShare.None);
        output.Write(result); output.Flush(true);
        // No PASS here. The TrainingReadoutAgreementProbe alone emits case/final markers later.
    }
}
