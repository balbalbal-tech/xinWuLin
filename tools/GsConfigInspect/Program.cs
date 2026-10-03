using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.GS;
using Jianxia2.Server.GS.Bootstrap;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionArrayLayout;

internal static class Program
{
    private sealed record LayoutOptions(string RootFile, string PrefixFile, Recovered_RegionLayoutBudget Budget);
    private sealed record Binding(SuppliedInputKind Kind, byte[] VirtualPath, string ExplicitHostPath, string SourceId, int InputByteLimit);
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
    public static int Main(string[] args)
    {
        try
        {
            var bindings = Parse(args, out var mapRequest, out var npcRequest, out var scriptRequest, out var pointRequest, out var layoutOptions, out var ownedRequest); // Validate the complete option set before any file read.
            var inputs = new List<SuppliedInput>(); long totalBytes = 0;
            RegionLayoutInspectionRequest? layoutRequest = null;
            if (layoutOptions is not null)
            {
                var root = ReadExplicitNonSecretFile(layoutOptions.RootFile, Recovered_ObservedPath.ManagedMaximumObservedBytes, (long)Recovered_KapkArchive.MaxTotalOutputBytes);
                var prefix = ReadExplicitNonSecretFile(layoutOptions.PrefixFile, Recovered_ObservedPath.ManagedMaximumObservedBytes, (long)Recovered_KapkArchive.MaxTotalOutputBytes - root.Length);
                layoutRequest = new(root, prefix, layoutOptions.Budget); totalBytes = layoutRequest.ObservedInputBytes;
            }
            foreach (var b in bindings)
            {
                byte[] bytes = ReadExplicitNonSecretFile(b, checked((long)Recovered_KapkArchive.MaxTotalOutputBytes - totalBytes));
                totalBytes += bytes.Length;
                inputs.Add(new(b.Kind, b.VirtualPath, bytes, b.SourceId));
            }
            var report = Recovered_ConfigBootstrap.Inspect(inputs.Where(i => i.Kind is SuppliedInputKind.LooseIni or SuppliedInputKind.Package), mapRequest,
                mapRequest is null ? null : inputs.Where(i => i.Kind == SuppliedInputKind.MapLooseBytes), npcRequest,
                npcRequest is null ? null : inputs.Where(i => i.Kind == SuppliedInputKind.NpcLooseBytes), scriptRequest,
                scriptRequest is null ? null : inputs.Where(i => i.Kind == SuppliedInputKind.ScriptLooseBytes), pointRequest, layoutRequest, ownedRequest);
            Console.WriteLine(JsonSerializer.Serialize(new {
                Cli = "GsConfigInspect: NEW read-only catalog adapter",
                ExplicitBindings = bindings.Select(b => new { b.SourceId, b.Kind, VirtualPathHex = Convert.ToHexString(b.VirtualPath), b.ExplicitHostPath }),
                Report = report
            }, Json));
            return report.ConfigurationReadSuccess && (report.MapInspection?.MapInspectionSucceeded ?? true) && (report.NpcDefinitionInspection?.NpcInspectionSucceeded ?? true) && (report.ScriptStartupInspection?.ScriptInspectionSucceeded ?? true) && (report.PointInspection?.PointInspectionSucceeded ?? true) && (report.RegionLayoutInspection?.LayoutInspectionSucceeded ?? true) && (report.OwnedRegionMemberInspection?.OwnedMemberInspectionSucceeded ?? true) ? 0 : 2;
        }
        catch (Exception e) when (e is ArgumentException or FormatException or IOException or UnauthorizedAccessException)
        {
            Console.WriteLine(JsonSerializer.Serialize(new { ServerReady = false, ConfigurationReadSuccess = false,
                ErrorType = e.GetType().Name, Error = e.Message, Usage = "--package-config FILE [--gs-version FILE] [--pak VIRTUAL_PATH_HEX FILE]... [--map-id 100 --server-count N --effective-server-indices I[,I...] [--map-loose VIRTUAL_PATH_HEX FILE]...] [--npc-definitions [--npc-selector-sha256 HEX] [--npc-loose VIRTUAL_PATH_HEX FILE]...] [--script-startup [--script-selector-sha256 HEX] [--script-loose VIRTUAL_PATH_HEX FILE]...] [--gs-point GS_X GS_Y]... [--region-layout --layout-root-observation FILE --layout-prefix-observation FILE [--layout-max-regions N] [--layout-max-accounted-bytes N]] [--owned-region-members --world-field08 SIGNED32 [--member-max-bytes N] [--member-max-steady-bytes N] [--member-max-admission-bytes N] [--member-total-decoded-bytes N]]; no directory scan" }, Json));
            return 64;
        }
    }
    private static List<Binding> Parse(string[] args, out MapInspectionRequest? mapRequest, out NpcDefinitionInspectionRequest? npcRequest, out ScriptStartupInspectionRequest? scriptRequest, out GsPointInspectionRequest? pointRequest, out LayoutOptions? layoutOptions, out OwnedRegionMemberInspectionRequest? ownedRequest)
    {
        var bindings = new List<Binding>();
        bool ownedRequested = false; int? rawWorld08 = null, memberBytes = null, steadyBytes = null, admissionBytes = null, totalBytes = null;
        bool layoutRequested = false; string? layoutRoot = null, layoutPrefix = null;
        int? layoutMaxRegions = null, layoutMaxBytes = null;
        var points = new List<GsInspectionPoint>();
        var seen = new HashSet<string>(StringComparer.Ordinal); int packageCount = 0, mapFileCount = 0, baseFileCount = 0, npcFileCount = 0, scriptFileCount = 0;
        bool npcRequested = false, scriptRequested = false; string? selectorHash = null, scriptSelectorHash = null;
        int? mapId = null, serverCount = null; int[]? effectiveIndices = null;
        for (int i = 0; i < args.Length;)
        {
            string option = args[i++]; byte[] path; SuppliedInputKind kind;
            if (option == "--owned-region-members") { if (ownedRequested) throw new ArgumentException("Duplicate owned member mode"); ownedRequested = true; continue; }
            if (option is "--world-field08" or "--member-max-bytes" or "--member-max-steady-bytes" or "--member-max-admission-bytes" or "--member-total-decoded-bytes")
            {
                if (i >= args.Length) throw new ArgumentException("Missing explicit owned member operand/budget");
                int value = ParseInteger(args[i++]);
                switch (option)
                {
                    case "--world-field08": if(rawWorld08 is not null) throw new ArgumentException("Duplicate raw world+8 operand"); rawWorld08=value; break;
                    case "--member-max-bytes": if(memberBytes is not null) throw new ArgumentException("Duplicate member byte budget"); memberBytes=value; break;
                    case "--member-max-steady-bytes": if(steadyBytes is not null) throw new ArgumentException("Duplicate steady byte budget"); steadyBytes=value; break;
                    case "--member-max-admission-bytes": if(admissionBytes is not null) throw new ArgumentException("Duplicate admission byte budget"); admissionBytes=value; break;
                    default: if(totalBytes is not null) throw new ArgumentException("Duplicate cumulative byte budget"); totalBytes=value; break;
                }
                continue;
            }
            if (option == "--region-layout") { if (layoutRequested) throw new ArgumentException("Duplicate region layout option"); layoutRequested = true; continue; }
            if (option is "--layout-root-observation" or "--layout-prefix-observation" or "--layout-max-regions" or "--layout-max-accounted-bytes")
            {
                if (i >= args.Length) throw new ArgumentException("Missing explicit layout observation/budget value");
                string value = args[i++];
                if (option == "--layout-root-observation") { if (layoutRoot is not null) throw new ArgumentException("Duplicate root observation"); ValidateExplicitHostFilename(value); layoutRoot = value; }
                else if (option == "--layout-prefix-observation") { if (layoutPrefix is not null) throw new ArgumentException("Duplicate prefix observation"); ValidateExplicitHostFilename(value); layoutPrefix = value; }
                else if (option == "--layout-max-regions") { if (layoutMaxRegions is not null) throw new ArgumentException("Duplicate layout region budget"); layoutMaxRegions = ParseInteger(value); }
                else { if (layoutMaxBytes is not null) throw new ArgumentException("Duplicate layout payload budget"); layoutMaxBytes = ParseInteger(value); }
                continue;
            }
            if (option == "--gs-point")
            {
                if (points.Count == GsPointInspectionRequest.MaxPoints || i + 1 >= args.Length) throw new ArgumentException("Supply1..64 explicit GS integer point pairs");
                points.Add(new(ParseInteger(args[i++]), ParseInteger(args[i++]))); continue;
            }
            if (option == "--script-startup") { if (scriptRequested) throw new ArgumentException("Duplicate script inspection option"); scriptRequested = true; continue; }
            if (option == "--script-selector-sha256")
            { if (scriptSelectorHash is not null || i >= args.Length) throw new ArgumentException("Duplicate/missing script selector hash"); scriptSelectorHash = args[i++]; continue; }
            if (option == "--npc-definitions") { if (npcRequested) throw new ArgumentException("Duplicate NPC inspection option"); npcRequested = true; continue; }
            if (option == "--npc-selector-sha256")
            { if (selectorHash is not null || i >= args.Length) throw new ArgumentException("Duplicate/missing expected selector hash"); selectorHash = args[i++]; continue; }
            if (option is "--map-id" or "--server-count" or "--effective-server-indices")
            {
                if (i >= args.Length) throw new ArgumentException("Missing explicit map selection value");
                string value = args[i++];
                if (option == "--effective-server-indices")
                {
                    if (effectiveIndices is not null || value.Length > 256) throw new ArgumentException("Duplicate/oversized effective server index input");
                    effectiveIndices = value.Split(',', 17).Select(ParseInteger).ToArray();
                }
                else if (option == "--map-id") { if (mapId is not null) throw new ArgumentException("Duplicate MapId"); mapId = ParseInteger(value); }
                else { if (serverCount is not null) throw new ArgumentException("Duplicate ServerCount"); serverCount = ParseInteger(value); }
                continue;
            }
            if (option == "--package-config") { path = "\\server_package.ini"u8.ToArray(); kind = SuppliedInputKind.LooseIni; }
            else if (option == "--gs-version") { path = "\\settings\\gs_version.ini"u8.ToArray(); kind = SuppliedInputKind.LooseIni; }
            else if (option == "--script-loose" && i < args.Length) { path = Convert.FromHexString(args[i++]); kind = SuppliedInputKind.ScriptLooseBytes; }
            else if (option == "--npc-loose" && i < args.Length) { path = Convert.FromHexString(args[i++]); kind = SuppliedInputKind.NpcLooseBytes; }
            else if (option == "--map-loose" && i < args.Length) { path = Convert.FromHexString(args[i++]); kind = SuppliedInputKind.MapLooseBytes; }
            else if (option == "--pak" && i < args.Length) { path = Convert.FromHexString(args[i++]); kind = SuppliedInputKind.Package; }
            else throw new ArgumentException("Unknown or incomplete option");
            if (i >= args.Length) throw new ArgumentException("Missing explicit host filename");
            string host = args[i++];
            ValidateExplicitHostFilename(host);
            Recovered_KapkArchive.ValidateAbsolutePath(path);
            // Validate virtual names and duplicates before observing any disk data.
            var validated = new SuppliedInput(kind, path, [], "validate");
            if (!seen.Add((kind == SuppliedInputKind.Package ? "Package:" : "Loose:") + validated.VirtualPathHex)) throw new ArgumentException("Duplicate virtual input binding");
            if (kind == SuppliedInputKind.ScriptLooseBytes) { if (++scriptFileCount > 3) throw new ArgumentException("At most3 audited script loose bindings"); }
            else if (kind == SuppliedInputKind.NpcLooseBytes) { if (++npcFileCount > 5) throw new ArgumentException("At most5 audited NPC loose bindings"); }
            else if (kind == SuppliedInputKind.MapLooseBytes) { if (++mapFileCount > 32) throw new ArgumentException("At most32 map loose bindings"); }
            else if (++baseFileCount > 34) throw new ArgumentException("Too many explicit bootstrap inputs");
            if (kind == SuppliedInputKind.Package && ++packageCount > 32) throw new ArgumentException("At most 32 explicit package bindings");
            bindings.Add(new(kind, path, host, "cli-input-" + bindings.Count, validated.InputByteLimit));
        }
        bool anyMapOption = mapId is not null || serverCount is not null || effectiveIndices is not null || mapFileCount > 0;
        if (anyMapOption && (mapId is null || serverCount is null || effectiveIndices is null))
            throw new ArgumentException("Map inspection requires explicit MapId, ServerCount and effective ServerIndex values together");
        mapRequest = anyMapOption ? new MapInspectionRequest(mapId!.Value, serverCount!.Value, effectiveIndices!) : null;
        if (!npcRequested && (selectorHash is not null || npcFileCount > 0)) throw new ArgumentException("NPC bindings/selector hash require explicit --npc-definitions");
        if (npcRequested && mapRequest is null) throw new ArgumentException("NPC definition inspection requires explicit runtime MapId/ServerCount/effective indices");
        npcRequest = npcRequested ? new NpcDefinitionInspectionRequest(selectorHash ?? NpcDefinitionInspectionRequest.PinnedOriginalSelectorSha256) : null;
        if (!scriptRequested && (scriptSelectorHash is not null || scriptFileCount > 0)) throw new ArgumentException("Script bindings/selector hash require explicit --script-startup");
        scriptRequest = scriptRequested ? new ScriptStartupInspectionRequest(scriptSelectorHash ?? ScriptStartupInspectionRequest.PinnedOriginalSelectorSha256) : null;
        if (points.Count > 0 && mapRequest is null) throw new ArgumentException("GS point inspection requires explicit MapId/ServerCount/effective indices");
        pointRequest = points.Count > 0 ? new GsPointInspectionRequest(points) : null;
        bool anyLayoutOption = layoutRequested || layoutRoot is not null || layoutPrefix is not null || layoutMaxRegions is not null || layoutMaxBytes is not null;
        if (anyLayoutOption && (!layoutRequested || mapRequest is null || layoutRoot is null || layoutPrefix is null))
            throw new ArgumentException("Region layout requires --region-layout, explicit map selection and both observation files; no warm globals are synthesized");
        var budget = new Recovered_RegionLayoutBudget(layoutMaxRegions ?? 1024, layoutMaxBytes ?? 64 * 1024 * 1024);
        RegionLayoutInspectionRequest.ValidateBudget(budget);
        layoutOptions = layoutRequested ? new(layoutRoot!, layoutPrefix!, budget) : null;
        bool anyOwnedOption = ownedRequested || rawWorld08 is not null || memberBytes is not null || steadyBytes is not null || admissionBytes is not null || totalBytes is not null;
        if(anyOwnedOption && (!ownedRequested || rawWorld08 is null || layoutOptions is null))
            throw new ArgumentException("Owned members require --owned-region-members, explicit --world-field08 and the complete --region-layout observation group");
        ownedRequest = ownedRequested ? new(rawWorld08!.Value, memberBytes ?? 8*1024*1024,
            steadyBytes ?? 64L*1024*1024, admissionBytes ?? 72L*1024*1024, totalBytes ?? OwnedRegionMemberInspectionRequest.MaximumTotalDecodedBytes) : null;
        return bindings; // No package-config option is a valid missing-input report, never auto-discovery.
    }
    private static int ParseInteger(string text)
    {
        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
            throw new ArgumentException("Expected an explicit signed decimal integer");
        return value;
    }
    private static void ValidateExplicitHostFilename(string host)
    {
        if (string.IsNullOrWhiteSpace(host) || host.Contains('\0')) throw new ArgumentException("Invalid explicit host filename");
        if (string.Equals(Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(host))), "servercfg.ini", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("servercfg.ini and connection credentials are outside this inspection scope");
    }
    private static byte[] ReadExplicitNonSecretFile(Binding binding, long remainingBytes)
        => ReadExplicitNonSecretFile(binding.ExplicitHostPath, binding.InputByteLimit, remainingBytes);
    private static byte[] ReadExplicitNonSecretFile(string explicitHostPath, int inputByteLimit, long remainingBytes)
    {
        string fullPath = Path.GetFullPath(explicitHostPath);
        // NEW sequential guard: reject observed symlinks/reparse points along the explicit path.
        // This is not an atomic filesystem sandbox; hostile concurrent replacement and
        // special Unix file kinds are unsupported. Callers supply ordinary data files.
        // No config or package member ever reaches this method.
        for (string? current = fullPath; current is not null; current = Path.GetDirectoryName(current))
        {
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new ArgumentException("Symlink/reparse-point input paths are outside the bounded CLI");
            if (current == Path.GetPathRoot(current)) break;
        }
        var attributes = File.GetAttributes(fullPath);
        if ((attributes & (FileAttributes.Directory | FileAttributes.Device)) != 0)
            throw new ArgumentException("Directory/device input is outside the ordinary-file CLI contract");
        using var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        long cap = inputByteLimit; // Validated centrally before any file read.

        if (!stream.CanSeek || stream.Length > cap || stream.Length > remainingBytes) throw new ArgumentException("Input is not bounded seekable data");
        byte[] bytes = new byte[checked((int)stream.Length)]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1) throw new IOException("Explicit input changed length during read");
        return bytes;
    }
}
